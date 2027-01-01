using UnityEngine;

namespace OriHall {
public partial class Bridge {
 int pendingMelee142=-1,aimButton142=-1;
 // SeinChargeJump state 3 owns velocity, not the world clock.
 // Prefab #22151: aiming timeout 152, ground 388, wall 396, damping 404.
 // OnEnterAiming +0xab0 sets ground Y. UpdateAiming +0x153 damps platform speed.
 const float LaunchGroundY142=6f,LaunchWallX142=7f,LaunchWallY142=1f,LaunchDamping142=.15f;
 bool LiveLaunch142{get{return aimMode==Skill.Launch;}}
 Vector2 aimDamp142;
 float aimAge142;
 void OpenLiveAim142(){
   uiSince=Time.unscaledTime;aimAge142=0;aimDamp142=Vector2.zero;
   leap=hero.cState.jumping=glide=grip=ceiling=false;
   wallFace=0;wallGrace=0;turnTime=0;
 }
 void AimMovement142(float dt,ref float x,ref float y,ref bool ground,bool enteredAt490){
   Vector2 v=new Vector2(x-rootSpeed,y);
   if(aimAge142==0){
     if(launchStartedGround)v.y=LaunchGroundY142*Unit;
     else if(launchWall135!=0)v=new Vector2(-launchWall135*LaunchWallX142,LaunchWallY142)*Unit;
   }
   // UpdateState dispatches only one state per tick. Entry via 480
   // can run UpdateAiming now, entry inside 490 waits until next tick.
   if(!enteredAt490){
     aimAge142+=dt;
     v=Vector2.SmoothDamp(v,Vector2.zero,ref aimDamp142,LaunchDamping142,Mathf.Infinity,dt);
   }
   x=v.x+rootSpeed;y=v.y;
   if(ground&&y>0){LeaveFloor();ground=wasGround=false;coyote=0;}
 }
 bool HasMelee142{get{return skill==Skill.Smash||swing!=null;}}
 // ChargeJump.UpdateCharacterState checks 0x200002c000 before UpdateState.
 // CanExecute checks AllowSpell, BlockChargeJump and the available charge.
 // The movement cancel event only controls replacing the active weapon.
 const long BlockChargeState142=0x200002c000L;
 bool CanAim142(){
   if((States135()&BlockChargeState142)!=0)return false;
   return HasMelee142?FlightGate135(Data135.Gate.Movement):MovementAllowed135;
 }
 void LeaveAim142(bool released=false){
   // Cancelling a live aim also withdraws that input from its weapon.
   if(!released&&LiveLaunch142&&cache144==Press144.Launch)cache144=Press144.None;
   bool keep=aimMode==Skill.Launch&&HasMelee142;
   CloseAim();aimButton142=-1;
   if(!keep)StopSkill();
 }
 // Launch supplies velocity while the melee timeline still supplies its pose.
 void FlightPose142(float age){
   if(HasMelee142)return;
   sign=flightDir.x<0?-1:1;SetFace(sign);
   pose=flightType==Skill.Bash?"Bash"+DirectionName(flightDir,false):"ChargeJump"+DirectionName(flightDir,false);
   poseTime=age;poseLoop=false;
 }
 void TickMelee142(float dt,ref float x,ref float y,ref bool ground){
   castTime+=dt;
   HammerTick(dt,ref x,ref y,ref ground);
 }
}
}
