using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // ComboMoveExtensions.GetComboInput +82..195. Capture direction when the
 // input is polled, not when the buffered move finally becomes available.
 enum Press144 { None, Jump, Hammer, Sword, Launch, Arc, Dash, Star, Spike }
 Press144 cache144;
 bool freshSword144;
 int hammerSlot144=-1,waitingHammer144=-1;
 int direction144,face144;
 int registered144,chargeStep144,chargeSlot144=-1;
 bool Collect144(int i){
   Skill s=slots[i];
   if(s==Skill.Smash){hammerSlot144=i;return true;}
   if(s==Skill.Star&&starPlus&&CountSkill(s)>0)return false;
   if(s!=Skill.Arc&&s!=Skill.Launch&&s!=Skill.Spike&&s!=Skill.Star)return false;
   if(s==Skill.Launch){
     if(launchUsed&&!hero.cState.onGround)return true;
     chargeSlot144=i;chargeStep144=0;
   }
   registered144|=1<<(int)s;return true;
 }
 bool Requested144(Skill s){return (registered144&(1<<(int)s))!=0;}
 void IdleCharge144(){
   // ChargeJump.UpdateState idle -> charging -> charged -> EnterMove.
   // Independent 490 dispatch. #22151 ChargingTime is zero, but state
   // transitions still occur on separate updates. Recheck held and available.
   if(chargeSlot144<0)return;
   int i=chargeSlot144;
   if(Aiming||wheel||slots[i]!=Skill.Launch||!Held(i)||launchUsed&&!hero.cState.onGround){
     chargeSlot144=-1;return;
   }
   if(++chargeStep144<3)return;
   chargeSlot144=-1;
   if(CanAim142())UseSlot(i);
 }
 // PlatformMovement.IsOnGround also checks speed. UpdateComboMove +149
 // reads the collision flag alone. Take this sample before LeaveFloor
 // consumes HK's contact, and let the next combo dispatch own the reset.
 bool resetLaunchOnContact166,unboundAim166;
 bool LaunchContact166(){
   Vector2 surface;
   return FloorPoint(Center,0,hull.bounds.extents.y+.1f,out surface);
 }
 void ResumeProvider166(ref float x,ref float y){
   if(!unboundAim166||wheel||Aiming)return;
   int i=System.Array.IndexOf(slots,Skill.Launch);
   if(i<0)return;
   Vector2 previous=uncorrectedAim161;
   StartAim(Skill.Launch,null,i,true);
   if(Held(i))return;
   aim=uncorrectedAim161=previous;
   UpdateAim(false);
   x=rb.velocity.x;y=rb.velocity.y;
 }
 void CommitSlot144(Press144 pick,ref float x,ref float y){
   Skill s=pick==Press144.Launch?Skill.Launch:pick==Press144.Arc?Skill.Arc:
     pick==Press144.Spike?Skill.Spike:pick==Press144.Star?Skill.Star:Skill.None;
   if(s==Skill.None)return;
   int i=System.Array.IndexOf(slots,s);
   if(s==Skill.Launch){
     if(!MovementAllowed135||Aiming||flight>0&&flightType==Skill.Launch)return;
     if(i<0){
       if(!HasMelee142||launchUsed||!CanAim142()||!CanUse81((int)s)||
          Time.time<cool[(int)s]||(States135()&Block135(s))!=0||!CanSpend(SkillCost83(s)))return;
       chargeSlot144=-1;cache144=Press144.None;
       StartAim(s,null,-1,true);
       return;
     }
     chargeSlot144=-1;
   }else if(i<0)return;
   if(s!=Skill.Launch&&(!AttackAllowed135||skill==s))return;
   // The movement controller has already integrated this step. Give the
   // provider the platform velocity, excluding last frame's animation delta.
   rb.velocity=new Vector2(x,y);
   // PerformComboMove replaces its current move. The separate
   // ChargeJump.UpdateState -> EnterMove path above does not.
   UseSlot(i,true);
   if(Aiming||skill==s){
     // The combo queue owns a press edge. If released before a legal
     // transition, EnterMove and release both run this step. Only the
     // independent charge state requires a continuous hold.
     if(LiveLaunch142&&!Held(i))UpdateAim(false);
     x=rb.velocity.x;y=rb.velocity.y;cache144=Press144.None;
   }
 }

 static int Sector144(float x,float y,bool left){
   if(x*x+y*y<=.5f)return 0;
   // Relative angle [-45,45), [45,135), [-135,-45), and the back sector.
   float u=left?-x:x;
   if(u>0&&y>=-u&&y<u)return 1;
   if(y>0&&y>=u&&y>-u)return 3;
   if(y<0&&y< -u&&y<=u)return 4;
   return 2;
 }
 Vector2 Axes144(){
   if(PadMode93){var d=Gamepad93();if(d!=null)return MappedStick130(d);}
   return new Vector2(Horizontal,Vertical);
 }
 void ReadDirection144(Press144 pick){
   Vector2 a=Axes144();
   bool left=swing!=null?swordFace<0:skill==Skill.Smash?sign<0:!hero.cState.facingRight;
   // Down is sampled with the logical action (including pad hysteresis).
   // Keep the intent on buffered presses even when the stick is released.
   bool downFirst=pick==Press144.Hammer||(!Native137&&pick==Press144.Sword);
   direction144=downFirst&&Vertical<0?4:Sector144(a.x,a.y,left);
   face144=(left?-1:1)*(direction144==2?-1:1);
 }
 // A wheel pauses the current weapon. Its queued provider request is
 // distinct from new button edges and from idle charge polling.
 void SuspendCombo166(){
   bool keep=HasMelee142&&cache144==Press144.Launch;
   ResetCombo144();
   if(keep)cache144=Press144.Launch;
 }
 void ResetCombo144(){
   cache144=Press144.None;
   freshSword144=false;
   registered144=0;chargeSlot144=hammerSlot144=waitingHammer144=-1;
   queued=hammerQueued=false;jumpBuf=dashBuf=0;
 }
 // Only one entry can occupy the native m_nextInput. A fresh press supersedes it.
 // #19513 orders hammer before sword. Jump is registered in SetReference;
 // a dash acquired after Start is appended to this list.
 Press144 Poll144(bool openingAim=false){
   bool newJump=jumpBuf>0;
   bool newDash=dashBuf>0;
   bool newSword=freshSword144||queued;
   var pick=newJump?Press144.Jump:hammerSlot144>=0?Press144.Hammer:
       newSword?Press144.Sword:Requested144(Skill.Launch)?Press144.Launch:
       Requested144(Skill.Arc)?Press144.Arc:newDash?Press144.Dash:
       Requested144(Skill.Star)?Press144.Star:Requested144(Skill.Spike)?Press144.Spike:Press144.None;
   registered144=0;
   bool cancel=(openingAim&&newJump)||MovementAllowed135||AttackAllowed135||CanQueue135()||
       (swing!=null&&(SwordGate135(Data135.Gate.Analog)||SwordGate135(Data135.Gate.Opposite)));
   if(wheel||Aiming){
     if(wheel||LiveLaunch142)SuspendCombo166();else ResetCombo144();
     return Press144.None;
   }
   if(!cancel){
     freshSword144=false;hammerSlot144=-1;jumpBuf=dashBuf=0;
     return cache144=Press144.None;
   }
   if(pick!=Press144.None){
     cache144=pick;waitingHammer144=hammerSlot144;
     if(pick==Press144.Sword||pick==Press144.Hammer)ReadDirection144(pick);
   }
   hammerSlot144=-1;freshSword144=false;
   jumpBuf=dashBuf=0;queued=false;
   return cache144;
 }
 int Vertical144{get{return direction144==3?1:direction144==4?-1:0;}}
 void ResolveWeapon144(Press144 pick,bool ground){
   if(pick==Press144.Sword&&LinkReady&&AttackAllowed135&&clamber<=0&&
       (States135()&Block135(Skill.Edge))==0&&System.Array.IndexOf(slots,Skill.Edge)>=0){
     queuedDir=Vertical144;queuedX=face144;
     int step,id=NextSword135(ground,out step);
     if(!OnCooldown135(id)){StartSword(ground);cache144=Press144.None;}
   }else if(pick==Press144.Hammer&&waitingHammer144>=0&&waitingHammer144<slots.Length&&
       slots[waitingHammer144]==Skill.Smash&&CanUse81((int)Skill.Smash)&&
       (States135()&Block135(Skill.Smash))==0&&AttackAllowed135&&Time.time>=cool[(int)Skill.Smash]){
     int v=Vertical144;
     bool air=!ground;
     int step=HammerNext144(ref air,ref v);
     if(!OnCooldown135(HammerId135(air,v,step))){
       if(skill!=Skill.Smash){
         StopSkill();ClearCombat();InterruptDash135();flight=0;tailTime=landing=turnTime=0;
         skill=Skill.Smash;skillSlot=waitingHammer144;
       }
       sign=wallFace!=0?-wallFace:face144;
       StartHammer(step,v,air);cache144=Press144.None;
     }
   }
 }
 int HammerNext144(ref bool air,ref int v){
   // Serialized unconditional links on the ground B finisher and uppercuts.
   if(skill==Skill.Smash&&hammerUp&&v<0&&!OnCooldown135(19347)){air=true;return 0;}
   if(skill==Skill.Smash&&!hammerUp&&!hammerDown&&!castAir&&hammerStep==1&&
      direction144==2&&!OnCooldown135(19344)){air=false;return 2;}
   if(skill!=Skill.Smash||hammerStep<0||hammerUp||hammerDown||v!=0||air!=castAir||hammerStep>=2)return 0;
   // After the last published delta the remaining pose is a visual tail.
   if(HorizontalHammer133&&airMotionEnd160)return 0;
   int next=hammerStep+1;
   if(direction144==2&&(air||next!=2))return 0;
   return OnCooldown135(HammerId135(air,0,next))?0:next;
 }
 bool AnalogExit144(){
   var a=Axes144();
   return SwordGate135(Data135.Gate.Analog)?a.sqrMagnitude>.5f:
        (a.x*swordFace<-.5f&&SwordGate135(Data135.Gate.Opposite));
 }
}
}
