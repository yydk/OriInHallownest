using UnityEngine;
namespace OriHall {
public partial class Bridge {
 Renderer double101;
 PlayMakerFSM performance101,rescue101,altar101,egg104;
 string shot101;
 float startShot101;
 void BindFilm101(GameObject root,string room){
   Transform t=null;
   if(room=="Deepnest_Spider_Town"&&root.name=="RestBench Spider")BindSpider102(root);
   if(room=="Deepnest_East_12"&&root.name=="Hornet Blizzard Return Scene"){
     rescue101=FSMUtility.LocateFSM(root,"Control");
   }else if(room=="Abyss_10"&&root.name=="higher_being"){
     var pool=root.transform.Find("Dish Plat");
     if(pool)performance101=FSMUtility.LocateFSM(pool.gameObject,"Get Shadow Dash");
     t=root.transform.Find("Dish Plat/Knight Dummy");
   }else if(room=="Room_Fungus_Shaman"&&root.name=="Scream Control"){
     t=root.transform.Find("Knight Get Scream/Knight Cutscene Animator");
   }else if(room=="Abyss_12"&&root.name=="Scream 2 Get"){
     altar101=FSMUtility.LocateFSM(root,"Scream Get");
     t=root.transform.Find("Cutscene Knight");
   }else if(room=="Abyss_15"&&root.name=="Dream Enter Abyss"){
     egg104=FSMUtility.LocateFSM(root,"Control");
     t=root.transform.Find("Knight Dummy");
   }else if(room=="Dream_Nailcollection"&&root.name=="Witch Control"){
     t=root.transform.Find("Dream Nail Get/Knight Dummy");
   }else if(room=="RestingGrounds_07"&&root.name=="Dream Moth"){
     t=root.transform.Find("Knight Dummy");
   }
   if(t)double101=t.GetComponent<Renderer>();
 }
 void ClearFilm101(){
   ClearSpider102();rescue101=altar101=egg104=null;
   Mask84(double101,false);double101=null;performance101=null;shot101=null;
 }
 // Normal HK casting is disabled. Commit a real Ori Blaze, then use only
 // the native final hand-off between Spell Control and the Abyss shrine.
 // The room still decides when to award the upgrade and release the hero.
 void Shrine101(){
   if(!altar101||!altar101.isActiveAndEnabled||altar101.ActiveStateName!="In"||
      !double101||PlayerData.instance.screamLevel!=1||hero.controlReqlinquished)return;
   var spell=hero.spellControl;
   if(!spell||!spell.isActiveAndEnabled||spell.ActiveStateName!="Inactive")return;
   var zone=spell.FsmVariables.FindFsmBool("Scream 2 Zone");
   if(zone==null||!zone.Value)return;
   hero.RelinquishControl();hero.StopAnimationControl();hero.AffectedByGravity(false);
   rb.velocity=Vector2.zero;
   spell.SetState("Send Event");
   if(altar101&&altar101.ActiveStateName=="In")spell.SetState("Spell End");
 }
 void DrawFilm101(Vector3 foot,Renderer source,string key,bool loop,float clock,bool face,float tilt,float stand,float opacity=1,float yaw=0){
   rig.Draw(key,1,loop,Time.deltaTime,stage3D.ModelOrigin(foot),Scale,face,source,false,null,clock,
     stand>0?"Idle":null,stand,yaw,tilt);
   native.forceRenderingOff=true;
   liveLeaf=0;featherRig.Hide();blade.Hide();
   lumina.Draw(foot,native,Time.deltaTime,false);
   stage3D.Show(foot,source,false,Vector3.zero,lumina.BodyTexture,opacity);
 }
 // The shrine owns the climb, floor contact and award. Sample Ori's
 // acquisition clip against each native cue so a pause can't detach them.
 static float ShrineTime104(string state,float seconds){
   switch(state){
     case "Get Pause":return Mathf.Min(1,seconds);
     case "Move To":return 1+Mathf.Min(.45f,seconds);
     case "Moved Pause":return 1.45f+Mathf.Min(.5f,seconds);
     case "Spill":return 1.95f+Mathf.Min(4.25f,seconds);
     case "End Spill":return 6.2f+Mathf.Min(1,seconds);
     case "Orb Spawn":return 7.2f+Mathf.Min(3,seconds);
     case "Getting":return 10.2f+Mathf.Min(2.25f,seconds);
     case "Get":return 12.45f+Mathf.Min(.72f,seconds);
     default:return -1;
   }
 }
 bool Film101(HeroController h){
   if(seat102&&Spider102(h))return true;
   // Anim 1-3 are drawings of Hornet AND the Knight on the same sprite.
   // Preserve those frames. Do not also show Ori at the future landing spot.
   // Anim 4 is Hornet alone, with the hero's own Prostrate clip underneath.
   if(rescue101&&rescue101.isActiveAndEnabled){
     string shot=rescue101.ActiveStateName;
     if(shot=="Fade Pause"||shot=="Fade In"||shot=="Burst"||shot=="Land"||shot=="Leave Antic"){
       native.forceRenderingOff=true;Hide();return true;
     }
   }
   if(!double101)return false;
   // Retain the collision body, animation events, sounds and the room's
   // movement. Hide the stand-in even when the ritual owns the visible rig.
   bool live=double101.enabled&&double101.gameObject.activeInHierarchy;
   Mask84(double101,live);
   if(!live||h.cState.dead||Acquiring81||native.enabled&&Usable(h)){shot101=null;return false;}
   var actor=double101.transform;
   var foot=actor.position-Vector3.up*1.41f;
   var anim=actor.GetComponent<tk2dSpriteAnimator>();
   string state=performance101?performance101.ActiveStateName:
     altar101?altar101.ActiveStateName:
     anim&&anim.CurrentClip!=null?anim.CurrentClip.name:"";
   if(state!=shot101){startShot101=Time.time;shot101=state;}
   float age=Time.time-startShot101;
   string key="Crouch";float tilt=0,stand=0,t=-1;
   bool loop=true;
   if(egg104&&egg104.isActiveAndEnabled){
     // At the egg a foreground mound hides a sleeping body centred on the
     // Knight's feet. Lie back on the clear side, without moving the hero.
     float side=foot.x<egg104.transform.position.x?-1:1;
     foot.x+=side*.95f;foot.y+=.56f;
     DrawFilm101(foot,native,"OriSleepLoop",true,-1,h.cState.facingRight,0,0);
     return true;
   }else if(altar101&&ShrineTime104(state,age)>=0){
     float cue=ShrineTime104(state,age);
     float frame=cue<1.45f?Mathf.Lerp(0,68,cue/1.45f):
       cue<10.2f?Mathf.Lerp(68,274,(cue-1.45f)/8.75f):
       Mathf.Lerp(274,350,(cue-10.2f)/2.97f);
     // Five full turns about the 3D model's vertical axis while suspended.
     // End at the original heading before the room releases the player.
     float turn=Mathf.Clamp01((cue-1.0f)/12.17f);
     float angle=1800f*(turn-Mathf.Sin(2*Mathf.PI*turn)*.09f);
     DrawFilm101(foot,double101,"GetAbilityBStart",false,frame/60f,h.cState.facingRight,0,0,1,angle);
     return true;
   }else if(performance101){
     bool shake=state=="Shake 1"||state=="Shake 2"||state=="Shaking";
     if(state=="Fall"){
       key="FallToCrouch";loop=false;t=Mathf.Min(.46f,age);
     }else if(shake){
       float wave=Mathf.Sin(age*(state=="Shaking"?25f:12.8f));
       tilt=wave*(state=="Shaking"?17f:12f);
       foot.x+=wave*.065f;t=rig.Duration(key)*(.28f+.12f*wave);
     }else if(state=="Emerge 1"||state=="Emerge 2"){
       float k=state=="Emerge 1"?Mathf.Clamp01(age/.88f):1+Mathf.Clamp01(age/.63f);
       key="GetAbilityBLoop";foot.y+=.56f*Mathf.Sin(Mathf.PI*k*.5f);
     }else if(state=="Get Up")stand=Mathf.SmoothStep(0,1,age/.4f);
   }else{
     if(state=="Airborne"||state=="Fall")key="FallLongLoop";
     else if(state=="Collect Normal 3"||state=="Rise")stand=Mathf.SmoothStep(0,1,age/.42f);
     else if(state=="Prostrate")key="OriSleepLoop";
     else if(state!="Dreamer Land"&&state!="Collect Normal 2"){
       key="GetAbilityBLoop";foot.y+=.14f;
     }
   }
   DrawFilm101(foot,double101,key,loop,t,h.cState.facingRight,tilt,stand);
   return true;
 }
}
}
