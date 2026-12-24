using UnityEngine;
using A99=HutongGames.PlayMaker.Actions;
using H99=On.HutongGames.PlayMaker.Actions;

namespace OriHall {
public partial class Bridge {
 // Both halves of each long shaft use the cabin's Hero Check. Use the
 // centre of Ori's real collider, rather than a foot/ear brushing a door.
 bool InsideLift99(Transform lever){
   if(!lever||!hero||!hull||!hero.gameObject.activeInHierarchy||hero.cState.dead||hero.cState.transitioning)return false;
   var zone=lever.Find("Hero Check");
   var sensor=zone?zone.GetComponent<Collider2D>():null;
   var floor=lever.parent?lever.parent.GetComponent<BoxCollider2D>():null;
   if(!sensor||!sensor.enabled||!floor)return false;
   var c=hull.bounds;var b=sensor.bounds;
   return Mathf.Abs(c.center.x-b.center.x)<b.extents.x&&c.min.y>=floor.bounds.max.y-.24f&&c.center.y<=b.max.y;
 }
 static bool Cabin99(Transform t){
   return t&&t.parent&&t.parent.name=="elev_main"&&t.name=="Lift Call Lever";
 }
 // The big lever's Trigger2dEvent emits HIT but its transition expects
 // TAKE DAMAGE. Keep the actual sender for Get Direction and let the
 // original state machine handle sound, shake, animation and travel.
 void StrikeLift99(Collider2D c,GameObject attack){
   if(!Cabin99(c.transform))return;
   var f=FSMUtility.LocateFSM(c.gameObject,"Call Lever");
   if(!f||!f.isActiveAndEnabled||f.ActiveStateName!="Idle")return;
   var collider=f.FsmVariables.FindFsmGameObject("Collider");
   if(collider!=null)collider.Value=attack;
   f.SendEvent("TAKE DAMAGE");
 }
 // Hitting the hanging switch from below may also touch the call post
 // at the landing. Filter that one CALL only when riding its own platform.
 bool OnLift99(GameObject car){
   if(!car||!hull||!hero||hero.cState.dead||hero.cState.transitioning)return false;
   var floor=car.GetComponent<BoxCollider2D>();
   if(!floor||!floor.enabled)return false;
   var b=floor.bounds;var ori=hull.bounds;
   float height=ori.min.y-b.max.y;
   return height>=-.24f&&height<5.4f&&Mathf.Abs(ori.center.x-b.center.x)<b.extents.x-.18f;
 }
 void LiftCall99(H99.SendEventByName.orig_OnEnter orig,A99.SendEventByName a){
   if(enabledOri&&ready&&a.Fsm!=null&&a.Fsm.Name=="Call Lever"&&a.State.Name=="Send Msg"&&
      a.sendEvent!=null&&a.sendEvent.Value=="CALL"){
     var v=a.Fsm.Variables.FindFsmGameObject("Lift");
     if(v!=null&&OnLift99(v.Value)){
       a.Finish();return;
     }
   }
   orig(a);
 }
 void LiftGuard99(H99.BoolTest.orig_OnEnter orig,A99.BoolTest a){
   if(enabledOri&&ready&&a.Fsm!=null&&a.Fsm.Name=="Control Lever"&&a.State.Name=="Check Direction"&&
      a.Owner.transform.parent&&!OnLift99(a.Owner.transform.parent.gameObject)){
     // Hit Effect already played. Outside the floor, return without UP/DOWN.
     a.Finish();a.Fsm.FsmComponent.SetState("Idle");return;
   }
   if(!enabledOri||!ready||a.Fsm==null||a.Fsm.Name!="Call Lever"||a.State.Name!="Send Msg"||
      a.boolVariable.Name!="Hero Check"||!Cabin99(a.Owner.transform)){orig(a);return;}
   // The original false branch skips MOVE only. It still plays the full hit.
   bool old=a.boolVariable.Value;
   a.boolVariable.Value=InsideLift99(a.Owner.transform);
   try{orig(a);}finally{a.boolVariable.Value=old;}
 }
}
}
