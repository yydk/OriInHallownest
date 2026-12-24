using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Start and end timelines are distinct moves. A transition out of the dash
 // discards its end timeline, not the airborne-use restriction or shade timer.
 bool MeleeWindow100{get{
   return dashTime<=0||dashAge+.00001f>=Source62.DashCancel*(dashInAir?13:12)/60f;
 }}
 void LeaveDash100(){
   if(dashBump||dashTime<=0&&dashAge>=0&&dashExit<=0)return;
   if(dashTime>0)dashAge=-1;
   dashTime=dashExit=dashCD=0;
   if(shadeActive82)StopShade82();
 }
 // The three release states listen to the puppet's root velocity before
 // their release trigger. Sword root translation is a separate displacement.
 static bool Release100(Skill s){return s==Skill.Sentry||s==Skill.Flash||s==Skill.Blaze;}
 bool Casting100{get{return Release100(skill)&&castReleased&&!skillFired&&releaseAt>0;}}
 bool coast100,launchCarry100;
 float driveY100;
 bool sharedMotion100;
 void Root100(string clip,float before,float after,ref float y,ref bool ground,float dt){
   if(!Casting100||after<=before)return;
   float velocity=(rig.RootAt(clip,after).y-rig.RootAt(clip,before).y)*Unit/(after-before);
   if(Mathf.Abs(velocity)<.0001f||ground&&velocity<0)return;
   if(ground)LeaveFloor();
   ground=wasGround=leap=hero.cState.jumping=false;
   coyote=0;
   y=GuardDrive86(new Vector2(0,velocity),Vector2.zero,dt).y;
 }
 void SwordCast100(float dt,ref float x,ref float y,ref bool ground){
   // Keep both timelines advancing while the melee animation owns the rig.
   // Do not feed the additive displacement back into the next fixed step.
   float sx=x,sy=y;bool floor=ground;
   KitMotion(dt,ref sx,ref sy,ref floor);
   if(Casting100)sharedMotion100=true;
   if(swing!=null)AttackStep(dt,ref x,ref y,ref ground);
 }
 // SpiritGrenade.OnRecieveDamage tests Deflector, redirects along the
 // normalized kickback, and calls SeinLogicCycle.ResetMovementAbilities.
 // Our projectiles are simulated directly and have no HK Collider2D.
 readonly HashSet<Shot> cutShots100=new HashSet<Shot>();
 void CutShots100(Vector2 hand,Vector2 line,float radius){
   float length2=line.sqrMagnitude;
   for(int i=0;i<shots.Count;i++){
     var a=shots[i];
     if(!a.alive||a.kind!=Skill.Burst||cutShots100.Contains(a))continue;
     var near=hand+(length2>.000001f?Mathf.Clamp01(Vector2.Dot(a.p-hand,line)/length2):0)*line;
     var edge=radius+a.radius;
     if((a.p-near).sqrMagnitude>edge*edge||!ClearLine(Center,a.p))continue;
     var dir=KickDirection(a.p,false);
     if(dir.sqrMagnitude<.0001f)continue;
     cutShots100.Add(a);
     float speed=Mathf.Max(15f*Unit,a.v.magnitude*Val(44));
     a.v=dir*speed;
     if(a.path!=null)a.path.Clear();
     a.travel=0;
     Refresh71("SpiritGrenade");
     RangeBurst(2565,a.p,JumpUnit85,.75f,1,Angle44(dir));
     AtSound("oriSwordHit.oriHitSurface",a.p,.26f,.08f);
   }
 }
 void ResetMovement100(){
   doubleSpent=dashSpent=launchUsed=false;dashCD=0;cool[(int)Skill.Launch]=0;
 }
}
}
