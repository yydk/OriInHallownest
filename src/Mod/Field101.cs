using UnityEngine;
using System.Collections;
using Play101=On.HutongGames.PlayMaker.Actions.Tk2dPlayAnimationWithEvents;
namespace OriHall {
public partial class Bridge {
 // The native catcher accelerates to 25 units/s, below Ori's actual plunge
 // speed. Use measured downward speed also for natural falls, exits from
 // gliding, wall release and downward launches. Preserve native clamps.
 void FollowSlam101(On.CameraTarget.orig_Update orig,CameraTarget target){
   var h=target.hero_ctrl;
   if(!enabledOri||!ready||!h||h!=hero||!rb||rb.velocity.y>=-5||Time.deltaTime<=0||
      h.cState.onGround||h.cState.transitioning||h.cState.dead||h.cState.hazardDeath||h.cState.hazardRespawning||
      h.controlReqlinquished||h.cState.isPaused||h.cState.swimming||GameManager.instance.isPaused||target.mode!=CameraTarget.TargetMode.FOLLOW_HERO&&target.mode!=CameraTarget.TargetMode.LOCK_ZONE){
     orig(target);return;
   }
   bool falling=h.cState.falling;
   float old=target.fallCatcher;
   h.cState.falling=true;
   float speed=-rb.velocity.y;
   // Multiple physics steps may have elapsed before this rendered frame.
   // Catch the actual distance as well. The original target still owns
   // fallStick, camera lock boundaries, and the minimum camera height.
   var cameras=GameCameras.instance;
   if(speed>16&&cameras&&cameras.cameraController){
     float behind=cameras.cameraController.transform.position.y-h.transform.position.y;
     if(behind>1.2f)speed=Mathf.Max(speed,(behind-.08f)/Time.deltaTime);
   }
   target.fallCatcher=Mathf.Max(old,speed*1.12f);
   try{orig(target);
   }
   finally{
     h.cState.falling=falling;
     if(target.fallCatcher>25)target.fallCatcher=Mathf.Min(25,old+80*Time.deltaTime);
   }
 }
 // The top's only exit from its invulnerable spawn is a completion event
 // on Top Fall. A lost callback must not leave a pooled top stuck in Fall.
 void TopAnimation101(Play101.orig_OnEnter orig,HutongGames.PlayMaker.Actions.Tk2dPlayAnimationWithEvents a){
   orig(a);
   if(!enabledOri||!a.Owner||a.Fsm==null||a.Fsm.Name!="Flukeman Top"||a.State.Name!="Fall")return;
   var f=FSMUtility.LocateFSM(a.Owner,"Flukeman Top");
   var anim=a.Owner.GetComponent<tk2dSpriteAnimator>();
   var clip=anim?anim.CurrentClip:null;
   if(f)StartCoroutine(FinishFall101(f,clip!=null&&clip.fps>0?clip.frames.Length/clip.fps:1f));
 }
 IEnumerator FinishFall101(PlayMakerFSM f,float length){
   float end=Time.time+length+.12f;
   while(enabledOri&&f&&f.isActiveAndEnabled&&f.ActiveStateName=="Fall"){
     if(Time.time>=end){
       var hp=f.GetComponent<HealthManager>();
       if(hp&&CombatActive80(hp))f.SendEvent("FINISHED");
       yield break;
     }
     yield return null;
   }
 }
 static void FlyingHalf101(HealthManager hp){
   if(!hp.IsInvincible||!hp.name.StartsWith("Flukeman Top")||!CombatActive80(hp))return;
   var f=FSMUtility.LocateFSM(hp.gameObject,"Flukeman Top");
   // Enter Startle before the first actual strike. Startle owns gravity,
   // damage, and breaking invincibility. Never clear a global invuln flag.
   if(f&&f.isActiveAndEnabled&&f.ActiveStateName=="Fall")f.SendEvent("FINISHED");
 }
 static void Inflate101(HealthManager hp,int before){
   if(!hp||hp.hp>=before||!CombatActive80(hp))return;
   var f=FSMUtility.LocateFSM(hp.gameObject,"Inflater");
   if(f&&f.isActiveAndEnabled&&(f.ActiveStateName=="Idle"||f.ActiveStateName=="Alert"))f.SendEvent("INFLATE");
 }
}
}
