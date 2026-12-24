using UnityEngine;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
namespace OriHall {
public partial class Bridge {
 Renderer seat102,cocoon102;
 PlayMakerFSM trap102,web102;
 ListenForLeft left102;
 ListenForRight right102;
 FsmEvent wiggleL102,wiggleR102;
 int webDir102=1;
 float webAge102;
 string webState102;
 void BindSpider102(GameObject root){
   trap102=FSMUtility.LocateFSM(root,"Bench Control Spider");
   web102=FSMUtility.LocateFSM(root,"Fade");
   var a=root.transform.Find("Knight Anim");var b=root.transform.Find("Webbed Knight");
   if(!a||!b||!trap102||!web102)return;
   seat102=a.GetComponent<Renderer>();cocoon102=b.GetComponent<Renderer>();
   // Each horizontal press pulls on a strand. Keep the original counter,
   // break, drop, landing and capture flag in the village's own FSM.
   foreach(var state in web102.FsmStates)if(state.Name=="Stuck"){
     FsmEvent pull=null;
     foreach(var act in state.Actions){
       if(act is ListenForAttack)pull=((ListenForAttack)act).wasPressed;
       if(act is ListenForLeft)left102=(ListenForLeft)act;
       if(act is ListenForRight)right102=(ListenForRight)act;
     }
     if(pull==null||pull.Name!="STRUGGLE")pull=FsmEvent.GetFsmEvent("STRUGGLE");
     if(left102!=null&&left102.wasPressed!=null&&left102.wasPressed.Name=="WIGGLE"){
       wiggleL102=left102.wasPressed;left102.wasPressed=pull;
     }
     if(right102!=null&&right102.wasPressed!=null&&right102.wasPressed.Name=="WIGGLE"){
       wiggleR102=right102.wasPressed;right102.wasPressed=pull;
     }
   }
 }
 void ClearSpider102(){
   Mask84(seat102,false);Mask84(cocoon102,false);
   if(left102!=null&&wiggleL102!=null)left102.wasPressed=wiggleL102;
   if(right102!=null&&wiggleR102!=null)right102.wasPressed=wiggleR102;
   left102=null;right102=null;wiggleL102=wiggleR102=null;
   seat102=cocoon102=null;trap102=web102=null;webState102=null;
 }
 bool Spider102(HeroController h){
   if(!web102||!trap102||!cocoon102||h.cState.dead)return false;
   bool held=cocoon102.enabled&&cocoon102.gameObject.activeInHierarchy;
   bool stuck=seat102.enabled&&seat102.gameObject.activeInHierarchy;
   Mask84(seat102,stuck);Mask84(cocoon102,held);
   string fade=web102.ActiveStateName;
   bool fall=fade=="Fall"||fade=="Land";
   if(!held&&!stuck&&!fall)return false;
   string state=held||fall?fade:trap102.ActiveStateName;
   if(webState102!=state){
     webState102=state;webAge102=Time.time;
     if(state.Contains("Left"))webDir102=-1;
     else if(state.Contains("Right"))webDir102=1;
     else if(Horizontal!=0)webDir102=Horizontal;
   }
   float age=Time.time-webAge102;
   var r=held?cocoon102:seat102;
   if(fall){
     var p=h.transform.position-Vector3.up*1.41f;
     DrawFilm101(p,native,state=="Fall"?"FallLongLoop":"FallToCrouch",state=="Fall",age,webDir102>0,0,0);
     return true;
   }
   var foot=r.transform.position;
   if(held){
     float tug=state=="Wiggle"||state=="Struggle"?Mathf.Sin(Mathf.Clamp01(age/.32f)*Mathf.PI):0;
     float wave=Mathf.Sin(Time.time*2.8f);
     float amount=state=="Break"?Mathf.Clamp01(age/.23f):0;
     foot.y-=1.15f-.026f*wave-.11f*tug;foot.x+=.1f*tug*webDir102;
     DrawFilm101(foot,r,amount>0?"PinRavage":"KuSaveGame",false,
       amount>0?.84f+.58f*amount:(96+3*wave-4*tug)/30f,true,
       3*wave-20*tug*webDir102,0,.79f+.2f*amount);
   }else{
     bool strain=state=="Struggle";
     float lean=state.StartsWith("Start ")?Mathf.SmoothStep(0,1,age/.24f):
       state.StartsWith("Return ")?Mathf.SmoothStep(1,0,age/.31f):state=="Left"||state=="Right"?1:0;
     float cycle=Mathf.Sin(Time.time*3.6f),kick=strain?Mathf.Sin(age*23):0;
     float sample=strain?76+Mathf.Min(28,age*77):state=="Sit Start"?31+Mathf.Min(31,age*79):62+cycle*5-lean*28;
     foot.x+=webDir102*lean*.19f;foot.y-=1.055f-.05f*lean;
     DrawFilm101(foot,r,"ElevatorScare",false,sample/60f,webDir102>0,-webDir102*(13*lean+8*kick),0);
   }
   return true;
 }
}
}
