using UnityEngine;
using ShakeAction = HutongGames.PlayMaker.Actions.ShakePositionV2;
using ShakeHook = On.HutongGames.PlayMaker.Actions.ShakePositionV2;
namespace OriHall {
public partial class Bridge {
 // CameraParent is also used by bosses, rooms and cutscenes. Identify only
 // the instance entered during our own synchronous event or DAMAGE callback.
 int requestingShake,ownedProfile;
 ShakeAction ownedShake;
 void InstallShakes(){
   ShakeHook.OnEnter+=ShakeEntered;
   ShakeHook.UpdateShaking+=ShakeStep;
   ShakeHook.OnExit+=ShakeExited;
 }
 void ReleaseShakes(){
   ShakeHook.OnEnter-=ShakeEntered;
   ShakeHook.UpdateShaking-=ShakeStep;
   ShakeHook.OnExit-=ShakeExited;
   ownedShake=null;
 }
 void ShakeEntered(ShakeHook.orig_OnEnter orig,ShakeAction a){
   if(enabledOri&&requestingShake!=0&&GameCameras.instance!=null&&
      GameCameras.instance.cameraShakeFSM!=null&&a.Fsm==GameCameras.instance.cameraShakeFSM.Fsm&&
      !a.IsLooping.Value){
     ownedShake=a;ownedProfile=requestingShake;
   }
   orig(a);
 }
 void ShakeExited(ShakeHook.orig_OnExit orig,ShakeAction a){
   if(a==ownedShake)ownedShake=null;
   orig(a);
 }
 void ShakeStep(ShakeHook.orig_UpdateShaking orig,ShakeAction a){
   if(a!=ownedShake||!enabledOri){orig(a);return;}
   float length=a.Duration.Value;
   Vector3 extent=a.Extents.Value;
   int profile=ownedProfile;
   // Change neither the saved FSM nor the user's CameraShakeMultiplier.
   // Let the native action decay, emit its own StopEvent and restore the rig.
   try{
     a.Duration.Value=Mathf.Min(length,profile<0?.28f:profile==1?.13f:profile==2?.25f:.37f);
     a.Extents.Value=extent*(profile<0?.47f:profile==3?.86f:1f);
     orig(a);
   }finally{
     a.Duration.Value=length;a.Extents.Value=extent;
   }
 }
}
}
