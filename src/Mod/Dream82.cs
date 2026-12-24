using System;
using MonoMod.Cil;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 PlayMakerFSM dream82,dreamReturn83;
 tk2dSpriteAnimator dreamAnim82;
 float riseSince83,riseTime83,riseWait83,risePart83;
 string lastGateState83;
 float WaitGate83(string name){
   foreach(var st in dream82.FsmStates)if(st.Name==name)foreach(var action in st.Actions){
     var wait=action as HutongGames.PlayMaker.Actions.Wait;
     if(wait!=null&&wait.Enabled&&wait.time!=null)return Mathf.Max(.01f,wait.time.Value);
   }
   return 0;
 }
 bool OriDream82{get{
   return enabledOri&&ready&&kitReady&&hero!=null;
 }}
 // Dream Wielder is equipped normally again. HK owns its fast charge,
 // SOUL amount and Essence rolls. Only mirror the actual gain for Ori.
 void InstallDream82(){IL.EnemyDreamnailReaction.RecieveDreamImpact+=ReadDream82;}
 void ReleaseDream82(){IL.EnemyDreamnailReaction.RecieveDreamImpact-=ReadDream82;}
 void ReadDream82(ILContext il){
   // Only the native Ready AND !noSoul branch reaches this call. Mirror its
   // 33/66 SOUL in Ori units, even if the knight's hidden meter is full.
   var c=new ILCursor(il);
   if(!c.TryGotoNext(MoveType.Before,i=>i.MatchCallOrCallvirt<HeroController>("AddMPCharge"))){
     Note("dream82 native SOUL gain unavailable");return;
   }
   c.EmitDelegate<Func<int,int>>(amount=>{
     if(OriDream82&&amount>0){
       GainEnergy(Value84(Charm83(30)?Hit81.DreamBoost:Hit81.DreamGain));energyFlash=Time.time+.28f;
     }
     return amount;
   });
 }
 // Follow the real DN animation clock. The Knight's sprite is hidden, but
 // its animator still drives the hitbox, dream reactions and all gate logic.
 // Ori's SwordCharge track is one take: frames 0–8 draw the sword back,
 // 9–13 extend it in front, and the remainder settles into the final pose.
 // No ordinary attack or combat collider is started here.
 bool DreamPose82(HeroController h,ref string key,ref float clock,ref string weapon,ref float bladeFrame,ref bool live){
   if(!OriDream82||!h.controlReqlinquished&&!h.cState.transitioning)return false;
   if(dream82==null||dream82.gameObject!=h.gameObject){
     dream82=FSMUtility.LocateFSM(h.gameObject,"Dream Nail");
     dreamReturn83=FSMUtility.LocateFSM(h.gameObject,"Dream Return");
     dreamAnim82=h.GetComponent<tk2dSpriteAnimator>();
     lastGateState83=null;
   }
   if(dream82==null||dreamAnim82==null||dreamAnim82.CurrentClip==null)return false;
   var clip=dreamAnim82.CurrentClip;
   float t=Mathf.Clamp01(dreamAnim82.ClipTimeSeconds/Mathf.Max(.001f,clip.Duration));
   // Arrival is owned by the separate Dream Return FSM.
   if(clip.name=="DG Warp In"){
     key="Teleport";clock=t*rig.Duration(key);return true;
   }
   if(dreamReturn83!=null&&(dreamReturn83.ActiveStateName=="Land"||dreamReturn83.ActiveStateName=="Ready 2")){
     key="Crouch";clock=-1;return true;
   }
   string state=dream82.ActiveStateName;
   if(state!=lastGateState83){
     lastGateState83=state;
     if(state=="Warp Charge Start"){
       riseSince83=Time.time;risePart83=0;
       riseWait83=WaitGate83("Warp Charge Start")+WaitGate83("Warp Charge");
       if(riseWait83<=0)riseWait83=rig.Duration("TeleportStart");
     }
     if(state=="Warp Effect")riseTime83=Time.time;
   }
   switch(state){
    case "Set Charge Start":case "Set Charge":case "Set Antic":case "Can Set?":
    case "Set":case "Spawn Gate":case "Set Recover":case "Set Fail":
      key="Crouch";clock=-1;return true;
    case "Warp Charge Start":case "Warp Charge":
      key="TeleportStart";
      risePart83=Mathf.Clamp01((Time.time-riseSince83)/Mathf.Max(.01f,riseWait83));
      clock=risePart83*rig.Duration(key);return true;
    case "Warp Effect":case "Flower?":case "Warp End":
      key="TeleportLoop";clock=Mathf.Repeat(Time.time-riseTime83,rig.Duration(key));return true;
    case "Warp Cancel":case "Warp Fail":
      if(risePart83>.8f){key="Teleport";clock=Mathf.Lerp(.45f,rig.Duration(key),t);}
      else{key="TeleportStart";clock=rig.Duration(key)*risePart83*(1-t);}
      return true;
    case "Start":bladeFrame=4*t;break;
    case "Entry Cancel Check":bladeFrame=4;break;
    case "Charge":bladeFrame=Mathf.Lerp(4,8,Mathf.Min(1,t*1.6f));break;
    case "Dream Gate?":bladeFrame=8;break;
    case "Slash Antic":
      // Dream Wielder skips Charge. Use the anticipation clip to complete
      // the same draw instead of jumping straight from frame 4 to frame 8.
      bladeFrame=Charm83(30)?Mathf.SmoothStep(4,9,t):8+t;break;
    case "Slash":case "Cancelable":case "Cancelable Dash":case "Queuing":
      if(clip.name!="DN Slash")return false;
      const float cutEnd=(26-9)/60f;
      if(dreamAnim82.ClipTimeSeconds>=cutEnd){
        // sword.bin ends at frame 26. Finish the body only, keeping the
        // original cancel window and the native return of control.
        key="SwordChargeResolve";
        clock=rig.Duration(key)*Mathf.InverseLerp(cutEnd,clip.Duration,dreamAnim82.ClipTimeSeconds);
        return true;
      }
      bladeFrame=9+dreamAnim82.ClipTimeSeconds*60;
      live=bladeFrame<16;break;
    case "Charge Cancel":bladeFrame=8*(1-t);break;
    default:return false;
   }
   key=weapon="SwordCharge";clock=bladeFrame/60f;
   return true;
 }
}
}
