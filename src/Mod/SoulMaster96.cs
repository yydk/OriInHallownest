using UnityEngine;
using System.Linq;
using H96=On.HutongGames.PlayMaker.Actions;
using A96=HutongGames.PlayMaker.Actions;
namespace OriHall {
public partial class Bridge {
 // Both spell pickups have an Idle trigger. Leave superdash checks, respawn
 // markers and the roof events intact. Replace only their final Get actions.
 PlayMakerFSM ambush96;
 int taking96; // 1 = decoy, 2 = actual spell
 bool learned96;
 Vector2 soulAnchor96;
 bool HoldSoul96(HeroController h){
   if(taking96==0||!Acquiring81||h!=hero||!rb||h.cState.dead||h.cState.transitioning||h.cState.hazardDeath||
      roomGift81!=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle)return false;
   h.AffectedByGravity(false);rb.velocity=Vector2.zero;rb.position=soulAnchor96;
   return true;
 }
 void ArmSoul96(H96.Trigger2dEvent.orig_OnEnter orig,A96.Trigger2dEvent a){
   if(a.Fsm!=null)TrackPickup97(a.Owner,a.Fsm.Name);
   if(journey70&&!palace84&&a.Fsm!=null&&a.Owner&&a.State.Name=="Idle"&&
      (a.Fsm.Name=="Quake Fake"&&a.Owner.name=="Quake Fake"||a.Fsm.Name=="Quake"&&a.Owner.name=="Quake Item")&&
      (a.Owner.scene.name??"").StartsWith("Ruins1_24")){
     var f=a.Fsm.FsmComponent;
     var get=f.Fsm.GetState("Get");
     if(get!=null&&!controls95.Exists(c=>c.f==f)){
       var slim=get.Actions.Where(x=>x is A96.AudioStop||x is A96.SendEventByName).ToArray();
       var fake=a.Fsm.Name=="Quake Fake";
       var actor=fake?a.Owner.transform.parent.Find("Knight Get Quake Fake"):null;
       if(fake&&actor)ambush96=FSMUtility.LocateFSM(actor.gameObject,"Get Quake");
       if((!fake||ambush96)&&slim.Any(x=>x is A96.AudioStop)){
         var c=new CoreControl95{f=f,state=get,all=get.Actions,only=slim};
         controls95.Add(c);c.Swap(CoreRoute95);
       }
     }
   }
   orig(a);
 }
 bool SoulPickup96(A96.AudioStop a){
   if(a.Fsm==null||a.State.Name!="Get"||!CoreRoute95||!a.Owner||
      (a.Fsm.Name!="Quake Fake"&&a.Fsm.Name!="Quake"))return false;
   var f=a.Fsm.FsmComponent;
   if(!controls95.Exists(c=>c.f==f&&c.active))return false;
   if(taking96!=0)return true;
   bool fake=a.Fsm.Name=="Quake Fake";
   soulAnchor96=rb.position;lastLift96=0;taking96=fake?1:2;learned96=false;
   var p=PlayerData.instance;
   p.disablePause=true;
   ClearWorld();ResetMotor();rb.velocity=Vector2.zero;
   hero.AffectedByGravity(false);
   if(fake){
     p.mageLordEncountered_2=true;
     BeginGift81("quakeLevel",null,null,true);
     shown81.Remove("quakeLevel");
   }else StartExtraGift81("quakeLevel");
   a.Owner.SetActive(false);
   return true;
 }
 void LiftOff96(){
   // Use the last drawn foot position, not the transform left at the pickup.
   var at=hero.transform.position;at.y+=lastLift96;
   hero.transform.position=at;rb.position=at;LeaveFloor();
   rb.velocity=Vector2.zero;hero.AffectedByGravity(true);Physics2D.SyncTransforms();
 }
 float lastLift96;
 void CutShort96(){
   var f=ambush96;var pos=hero.transform.position;
   LiftOff96();EndGift81(true);
   if(!f)return;
   // The original mage sprite, its tweens, glass, camera zones, voice and
   // PHASE 2 belong to this actor. Exclude its duplicate Knight and orb rig.
   f.Fsm.InitData();
   foreach(Transform child in f.transform)if(child.name!="Mage Lord"&&child.name!="Arrive Particles")child.gameObject.SetActive(false);
   var start=f.Fsm.GetState("Start");
   start.Actions=start.Actions.Where(x=>x is A96.GetOwner||x is A96.SetGameObject||x is A96.FindChild||x is A96.FindGameObject||x is A96.Wait).ToArray();
   var rumble=f.Fsm.GetState("Rumble");
   rumble.Actions=rumble.Actions.Where(x=>x is A96.Wait).ToArray();
   foreach(var w in start.Actions.Concat(rumble.Actions).OfType<A96.Wait>())w.time.Value=.025f;
   var state=f.Fsm.GetState("Get");
   state.Actions=state.Actions.Where(x=>x is A96.AudioPlayerOneShot||x is A96.AudioPlayerOneShotSingle||
     x is A96.SendEventByName&&((A96.SendEventByName)x).sendEvent.Value=="BigShake").ToArray();
   f.transform.position=new Vector3(pos.x,pos.y-.5f,hero.transform.position.z);
   hero.RelinquishControl();hero.AffectedByGravity(true);PlayerData.instance.disablePause=true;
   f.gameObject.SetActive(true);
   // Populate the shared Knight, camera and audio spawn point variables first.
   f.SetState("Start");
   // Start and Rumble finish normally before the native Reappear tween.
 }
 void Award96(){
   if(taking96!=2||learned96)return;
   learned96=true;
   var p=PlayerData.instance;
   p.SetBool("hasSpell",true);p.SetBool("corn_cityLeft",true);
   p.SetInt("quakeLevel",Mathf.Max(1,p.quakeLevel));
   p.SetInt("brettaState",p.GetInt("brettaState")+1);
   hammerPlus=true;
 }
 void LeaveSoul96(){
   if(taking96==0)return;
   if(hero&&hero.cState!=null&&!hero.cState.dead&&!hero.cState.transitioning&&
      roomGift81==UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle){
     hero.AffectedByGravity(true);PlayerData.instance.disablePause=false;
     if(taking96==2&&learned96){
       PlayMakerFSM.BroadcastEvent("BG OPEN");PlayMakerFSM.BroadcastEvent("B2 OFF");
       GameManager.instance.TimePasses();
     }
   }
   taking96=0;
 }
}
}
