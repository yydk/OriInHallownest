using System;
using System.Reflection;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Use HK's supported mixer so the game's mute, controller selection, and
 // other vibration channels continue to work alongside this mod.
 readonly GamepadVibration[] pads=new GamepadVibration[6];
 bool noPad;
 float nextRumble,lastRumble;
 VibrationEmission aimingMotor;
 static AnimationCurve MotorCurve(float[] keys,float gain){
   var pts=new Keyframe[keys.Length/4];
   for(int i=0;i<pts.Length;i++)pts[i]=new Keyframe(keys[i*4],keys[i*4+1]*gain,keys[i*4+2]*gain,keys[i*4+3]*gain);
   return new AnimationCurve(pts);
 }
 GamepadVibration Vibe(int id){
   if(pads[id]!=null)return pads[id];
   float[] k=id==0?FeedbackCurves.Tap:id==3?FeedbackCurves.Launch:id==4?FeedbackCurves.Light:id==5?FeedbackCurves.Aim:FeedbackCurves.Pad;
   var asset=ScriptableObject.CreateInstance<GamepadVibration>();asset.name="Ori rumble "+id;
   // The current API exposes read-only accessors for these serialized fields.
   var t=typeof(GamepadVibration);const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
   float a=id==0?.32f:id==1?.48f:id==2?.95f:id==3?.69f:id==4?.71f:.17f;
   t.GetField("smallMotor",flags).SetValue(asset,MotorCurve(k,a*(id==0?1:.64f)));
   t.GetField("largeMotor",flags).SetValue(asset,MotorCurve(k,a*(id==0?.32f:1)));
   t.GetField("playbackRate",flags).SetValue(asset,1f);
   pads[id]=asset;return asset;
 }
 VibrationEmission Rumble(int id){
   if(noPad||VibrationManager.VibrationSetting==VibrationManager.VibrationSettings.Off)return null;
   try{
     var clip=Vibe(id);
     var e=VibrationManager.PlayVibrationClipOneShot(VibrationData.Create(gamepadVibration:clip),null,false,"OriHall");
     return e;
   }catch(Exception e){noPad=true;Note("rumble unavailable "+e.Message);return null;}
 }
 void EndAimPad(){if(aimingMotor!=null)aimingMotor.Stop();aimingMotor=null;}
 void StartAimPad(){EndAimPad();aimingMotor=Rumble(5);}
 void Pad(int id){
   float force=id==2?1:id==0?.25f:.55f;
   if(Time.unscaledTime<nextRumble&&lastRumble>=force)return;
   nextRumble=Time.unscaledTime+(id==0?.076f:.125f);lastRumble=force;
   Rumble(id);
 }
 void StopRumble(){
   EndAimPad();if(lastRumble>0)VibrationManager.StopAllVibrationsWithTag("OriHall");
   nextRumble=lastRumble=0;
 }
 void ReleaseRumble(){foreach(var a in pads)if(a!=null)Destroy(a);}
 float pauseEnd,nextPause,nextShake;
 public bool LocalHitPause{get{return pauseEnd>0&&!ownsClock;}}
 int shakeLevel;
 // HK multiplies separate factors for menus, loss of focus and the native
 // damage freeze. Never restore one of those factors from a player attack.
 void HitPause(float seconds){
   var gm=GameManager.instance;
   float t=Time.unscaledTime;
   if(pauseEnd>0||t<nextPause||ownsClock||gm==null||gm.isPaused||gm.TimeSlowed||Mathf.Abs(Time.timeScale-1)>.0001f||TimeController.SlowMotionTimeScale!=1)return;
   pauseEnd=t+seconds;nextPause=pauseEnd+.105f;
   TimeController.SlowMotionTimeScale=0;
 }
 void TickHitPause(){if(pauseEnd>0&&Time.unscaledTime>=pauseEnd)EndHitPause();}
 void EndHitPause(){
   if(pauseEnd<=0)return;
   pauseEnd=0;
   if(TimeController.SlowMotionTimeScale==0)TimeController.SlowMotionTimeScale=1;
 }
 // Native CameraParent runs on real time even when gameplay is stopped.
 // Filter repeated contacts in one sweep, but never suppress a heavier event.
 void ActionShake(int level){
   if(level<=0||GameManager.instance.isPaused||ownsClock||hero.cState.recoilFrozen)return;
   if(Time.unscaledTime<nextShake&&level<=shakeLevel)return;
   var cams=GameCameras.instance;if(cams==null)return;
   var fsm=cams.cameraShakeFSM;
   if(fsm==null||!fsm.isActiveAndEnabled||fsm.ActiveStateName=="CancelAllShake")return;
   string evt=level>=3?"BigShake":level>=2?"AverageShake":"SmallShake";
   requestingShake=level;
   try{fsm.SendEvent(evt);}finally{requestingShake=0;}
   shakeLevel=level;nextShake=Time.unscaledTime+(level>=3?.28f:level==2?.21f:.155f);
 }
 // Keep the native camera event and the authored projection curves. The
 // Moon surface stays fixed during takeoff, impact and melee hit pauses.
 void KickAt(Vector2 p,float strength,float speed=1,float minPower=0){
   float near=Mathf.Clamp(1.22f-Vector2.Distance(p,Center)*.054f,.11f,1);
   float power=Mathf.Max(minPower,strength*near);
   ActionShake(power>=2.32f?3:power>=1.25f?2:power>=.54f?1:0);
   var fx=Lens();if(fx==null)return;
   fx.Drive(.22f*power,speed,.014f*power,0);
 }
 void LaunchImpact(Vector2 p){KickAt(p,2.45f);HitPause(.070f);Pad(3);}
 void HurtKick(bool heavy){
   EndHitPause();
   // Do not add a second camera kick on top of the native damage event.
   if(pulseFX!=null)pulseFX.ResetLens();
   if(heavy)Pad(0);
 }
 float nextSmashFx;
 void HitFeedback(Vector2 p,Skill s){
   if(s==Skill.Smash&&Time.time>=nextSmashFx){
     nextSmashFx=Time.time+.095f;
     bool wave=skill!=Skill.Smash||hammerDown&&castAir&&castReleased;
     if(!wave){
       bool heavy=hammerDown||hammerStep==2;
       KickAt(p,heavy?2.42f:1.75f,1.35f);Pad(heavy?2:1);
       HitPause(heavy?.105f:.071f);
     }
     if(!lumina.MoonOn)lumina.Impact(p,true);
   }else if(s==Skill.Star){
     var fx=Lens();if(fx!=null)fx.Drive(.05f,1.6f,.005f,2);Pad(0);
   }else if(s==Skill.Arc){Shake(.08f,.13f);Pad(0);ActionShake(1);}
   else if(s==Skill.Sentry)Shake(.037f,.09f);
 }
 void ShotFeedback(Shot a){
   switch(a.kind){
    case Skill.Spike:
      bool contact=a.hits>0||a.age<a.life-.0001f;
      KickAt(a.p,a.explosive?3:1.5f,1,contact?(a.explosive?1.6f:1.26f):0);
      if(contact||(a.p-Center).sqrMagnitude<225){
        Pad(a.explosive?2:1);
        HitPause(a.explosive?.102f:.060f);
      }
      break;
    case Skill.Burst:
      bool full=a.charged||a.redirected;
      KickAt(a.p,full?2.06f:1.5f);Pad(1);
      if(full&&(a.p-Center).sqrMagnitude<144)HitPause(.055f);break;
    case Skill.Sentry:
      if(!a.bolt){KickAt(a.p,1.05f);Pad(0);}break;
   }
 }
}
}
