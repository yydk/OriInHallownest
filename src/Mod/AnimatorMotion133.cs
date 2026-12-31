using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // MoonAnimator.OnAnimatorMove reads Animator.velocity. Our rig is sampled
 // from the source motion tracks, so recover velocity from consecutive roots.
 // Weapon displacement and PlatformMovement.LocalSpeedY are different data.
 // A subscriber observes the unscaled animator delta, even for a move whose
 // own root multiplier is zero. Only the additive displacement is removed
 // from the next rigidbody sample.
 struct MotionSample133 {
   public float deltaY,translation;
   public bool valid;
 }
 MotionSample133 motion133;
 void ClearMotionSample133(){motion133=new MotionSample133();}
 void SampleMotion133(Vector3 delta,float verticalScale){
   motion133.valid=true;
   motion133.deltaY=delta.y*Unit;
   motion133.translation=motion133.deltaY*verticalScale;
 }
 void DispatchMotion133(float dt,ref float x,ref float y,ref bool ground,bool castingAtJump=false){
   if(!motion133.valid||dt<=0)return;
   float vy=motion133.deltaY/dt;
   if(spell133!=null&&spell133.WritesVelocity(vy,hero.cState.swimming)&&(!ground||vy>0)){
     // The three OnRootMotion callbacks call the same virtual Y setter.
     y=GuardDrive86(Vector2.up*vy,Vector2.zero,dt).y;
   }
   float extra=motion133.translation/dt;
   if(!Mathf.Approximately(extra,0)&&(!ground||extra>0)){
     driveY100=GuardDrive86(Vector2.up*extra,new Vector2(x,y),dt).y;
     y+=driveY100;
   }
   if(ground&&y>.0001f){
     LeaveFloor();ground=wasGround=leap=hero.cState.jumping=false;
     if(!castingAtJump)coyote=0;
   }
 }
}
}
