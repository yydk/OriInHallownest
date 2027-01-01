using System;
using UnityEngine;
using Gate135=OriHall.Data135.Gate;
namespace OriHall {
public partial class Bridge {
 // One running dash, two MoonTimeline instances. PerformEndDash switches the
 // active timeline without clearing m_isDashing. Only StopDash clears it.
 bool endingDash135;
 internal static float InstantStop135(float speed,float intent,bool onGround,bool active,bool locked,bool ignored){
   if(!active||locked||!onGround)return speed;
   return Math.Sign(speed)==Math.Sign(ignored?0:intent)?speed:0;
 }
 internal static bool Through135(float age,float vertical){return age<Data135.LaunchThroughTime&&vertical>=0;}
 internal static Vector2 LaunchBounce135(float speedX){
   return new Vector2(speedX<0?Data135.LaunchBounceX:-Data135.LaunchBounceX,Data135.LaunchBounceY)*Unit;
 }
 internal static Vector2 LaunchAim135(Vector2 direction,bool ground,int wall,float slope,float elapsed){
   if(elapsed>=Data135.LaunchCorrectAngle||!ground&&wall==0)return direction;
   float min=Data135.LaunchMinUp;
   if(ground)direction.y=Mathf.Max(direction.y,min+Mathf.Max(0,direction.x>0?slope:-slope));
   if(wall>0)direction.x=Mathf.Min(direction.x,-min);
   if(wall<0)direction.x=Mathf.Max(direction.x,min);
   return direction.normalized;
 }
 float DashStart135 { get { return dashInAir?Data135.forwardAirStart:Data135.forwardGroundStart; } }
 float DashEnd135 { get { return dashInAir?Data135.forwardAirEnd:Data135.forwardGroundEnd; } }
 bool CanDash135(bool floor){
   return DashRequest135(dashTime>0,dashCD,!dashSpent||floor||wallFace!=0,States135())
       &&MovementAllowed135;
 }
 internal static bool Edge135(bool previous,bool current,bool consumed){return current&&!previous&&!consumed;}
 internal static bool DashRequest135(bool running,float cooldown,bool available,long flags){
   return available&&!running&&(flags&Data135.BlockDash)==0&&cooldown<=0;
 }
 // SeinDashNew.CanBeInterruptedBy rejects the two analog pseudo-moves.
 // Calling this does not authorize another dash. Its own CanExecute runs first.
 internal static bool DashInterrupt135(Gate135 next){
   return next!=Gate135.Analog&&next!=Gate135.Opposite;
 }
 void InterruptDash135(){
   if(dashTime<=0)return;
   // Compatibility recovery belongs to the uninterrupted dash. A
   // completed dash still waits. Interruption ends both of its timelines.
   dashCD=0;dashTime=dashExit=0;dashAge=-1;endingDash135=dashBump=false;
   if(shadeActive82)StopShade82();
 }
 long States135(){
   long r=0;
   if(dashTime>0)r|=Data135.IsDashing|Data135.IsPerformingCombo;
   if(wallFace!=0&&grip)r|=Data135.IsGrabbingWall;
   if(openedGlide134)r|=Data135.IsGliding;
   if(crouch)r|=Data135.IsCrouching;
   if(flight>0&&flightType==Skill.Launch||LiveLaunch142)r|=Data135.IsChargeJumping;
   if(Aiming&&aimMode==Skill.Bash)r|=Data135.IsBashing;
   if(skill==Skill.Flap||flapActive144)r|=Data135.IsFeatherFlapping;
   if(skill==Skill.Smash&&hammerDown&&castAir&&!castReleased)r|=Data135.IsStomping;
   if(skill==Skill.Arc)r|=Data135.IsBowAttacking;
   if(skill==Skill.Smash||swing!=null)r|=Data135.IsPerformingCombo|Data135.IsAttacking;
   if(skill==Skill.Burst&&castReleased)r|=Data135.IsThrowing;
   return r;
 }
 static long Block135(Skill kind){
   switch(kind){
     case Skill.Edge:return Data135.BlockMelee;
     case Skill.Smash:return Data135.BlockHammer|Data135.BlockMelee;
     case Skill.Arc:return Data135.BlockBow;
     case Skill.Star:return Data135.BlockSpell|Data135.BlockChakramSpell;
     case Skill.Launch:return Data135.BlockSpell|Data135.BlockChargeJump;
     case Skill.Bash:return Data135.BlockBash;
     case Skill.Burst:return Data135.BlockSpell|Data135.BlockGrenadeSpell;
     case Skill.Sentry:return Data135.BlockSpell|Data135.BlockTurretSpell;
     case Skill.Heal:return Data135.BlockSpell|Data135.BlockMeditateSpell;
     case Skill.Flap:return Data135.BlockFeatherFlap;
     case Skill.Spike:case Skill.Blaze:return Data135.BlockSpell;
     default:return 0;
   }
 }
 static readonly int[] groundTimelines135={20230,19967,20115,19842,19995};
 static readonly int[] airTimelines135={20207,20556,20572,20559,20453};
 static readonly int[] groundComponents135={19650,19667,19954,20043,20158};
 static readonly int[] airComponents135={19187,19409,19431,19186,19280};
 int SwordData135(bool timeline){
   if(swing==upper)return timeline?19800:19297;
   if(swing==airUp)return timeline?20484:19191;
   if(swing==low)return timeline?20296:19906;
   if(swing==poke)return timeline?20834:22314;
   if(swing==juggle)return timeline?20531:19435;
   bool ground=swing==groundChain[chain];
   return timeline?(ground?groundTimelines135:airTimelines135)[chain]:(ground?groundComponents135:airComponents135)[chain];
 }
 static bool Window144(int id,Gate135 g,float time){
   return Data135.Open(id,g,time,true);
 }
 // The combo handler sees the movement window from the last timeline
 // sample. EnterMove starts at time zero, before the first interval elapses.
 float meleeStep160;
 float MovementSample160(float elapsed){return Mathf.Max(0,elapsed-meleeStep160);}
 bool WeaponWindow160(int id,Gate135 gate,float elapsed){
   return Window144(id,gate,gate==Gate135.Movement?MovementSample160(elapsed):elapsed);
 }
 bool SwordGate135(Gate135 gate){
   return swing==null||frame>=swing.end||WeaponWindow160(SwordData135(true),gate,swordSeconds144);
 }
 internal static int HammerTimeline135(bool air,int index,bool up){
   if(up)return air?20334:19654;
   return air?(index==0?19996:index==1?19749:20214):(index==0?19925:index==1?19834:19723);
 }
 bool HammerGate135(Gate135 gate){
   if(hammer==null||hammerStep<0)return false;
   if(hammerDown&&castAir)return castReleased&&Window144(shortDrop?19901:19812,gate,castTime);
   float t=castTime-prep;
   if(t<0){
     if(!castAir)return Window144(20071,gate,castTime);
     return hammerStep!=0&&Window144(hammerStep==1?19933:19634,gate,castTime);
   }
   // Use the same sample at clip exit. Otherwise stepping across the
   // queue end and clip end at once can release an expired queued press.
   // A separate wind-up has already consumed the entry update.
   // The attack timeline starts at zero on that transition.
   float window=prep>0&&castReleased?t:MovementSample160(t);
   if(GroundSlam166){
     // Queue and replacement must observe the same timeline sample.
     if(!Data135.Reached144(window,hammer.length,true))return Window144(20013,gate,window);
     return hammerHitFloor166&&Window144(19717,gate,Mathf.Max(0,window-hammer.length));
   }
   if(window>=hammer.length)return true;
   return Window144(HammerTimeline135(castAir,hammerStep,hammerUp),gate,gate==Gate135.Movement||(gate==Gate135.Attack&&HorizontalHammer133)?window:t);
 }
 bool MovementAllowed135{get{
   if(!FlightGate135(Gate135.Movement)||!SwordGate135(Gate135.Movement))return false;
   if(dashTime>0&&!DashInterrupt135(Gate135.Movement))return false;
   switch(skill){
    case Skill.Smash:return HammerGate135(Gate135.Movement);
    case Skill.Star:return catching||Window144(21482,Gate135.Movement,castTime);
    case Skill.Burst:return castReleased&&castTime>=GrenadeLock135;
    case Skill.Flap:return false;
    case Skill.Arc:return BowGate135(Gate135.Movement);
    case Skill.Spike:return !spearReady159;
    default:return true;
   }
 }}
 bool AttackAllowed135{get{
   if(!FlightGate135(Gate135.Attack)||!SwordGate135(Gate135.Attack))return false;
   if(dashTime>0&&!DashInterrupt135(Gate135.Attack))return false;
   switch(skill){
    case Skill.None:return true;
    case Skill.Smash:return HammerGate135(Gate135.Attack);
    case Skill.Star:return catching||Window144(21482,Gate135.Attack,castTime);
    case Skill.Burst:return castReleased&&castTime>=GrenadeLock135;
    case Skill.Arc:return BowGate135(Gate135.Attack);
    default:return false;
   }
 }}
 bool CanQueue135(){
   if(swing!=null)return SwordGate135(Gate135.Queue);
   if(skill==Skill.Smash)return HammerGate135(Gate135.Queue);
   if(flight>0&&flightType==Skill.Launch)return FlightGate135(Gate135.Queue);
   if(skill==Skill.Star)return castAir&&skillFired||Window144(21482,Gate135.Queue,castTime);
   if(skill==Skill.Arc)return BowGate135(Gate135.Queue);
   return false;
 }
 float BowDraw135{get{
   if(castAir)return rapidBow?Data135.BowDrawAirRapid:Data135.BowDrawAir;
   return rapidBow?Data135.BowDrawRapid:Data135.BowDraw;
 }}
 float BowLoose135(bool charged){
   if(charged&&!rapidBow)return castAir?Data135.BowLooseChargedAir:Data135.BowLooseCharged;
   if(castAir)return rapidBow?Data135.BowLooseAirRapid:Data135.BowLooseAir;
   return rapidBow?Data135.BowLooseRapid:Data135.BowLoose;
 }
 bool BowGate135(Gate135 gate){
   if(castReleased){
     if(rapidBow&&(gate==Gate135.Attack||gate==Gate135.Movement))return true;
     bool charged=releasePower>=Wisp.SteadyDelay&&!rapidBow;
     int recovery=castAir?(charged?22130:rapidBow?21060:22284):(charged?21035:rapidBow?21248:20394);
     return Window144(recovery,gate,castTime);
   }
   if(rapidStarted)return gate==Gate135.Attack||gate==Gate135.Movement;
   return gate==Gate135.Movement&&castTime/BowTime>=BowDraw135;
 }
 bool FlightGate135(Gate135 gate){
   return flight<=0||flightType!=Skill.Launch||Window144(through135?21264:21131,gate,flightTotal-flight);
 }
 Vector2 PlatformVelocity135(){
   return rb.velocity-new Vector2(rootSpeed,driveY100);
 }
 bool grenadeAtWall135;
 float GrenadeLock135{get{return grenadeAtWall135?Data135.GrenadeLockWall:castAir?Data135.GrenadeLockAir:Data135.GrenadeLockGround;}}
 float GrenadeEnd135{get{return grenadeAtWall135?Data135.GrenadeMotionWall:castAir?Data135.GrenadeMotionAir:Data135.GrenadeMotionGround;}}
 // Rebinding moves a provider, removing a provider exits its current state.
 // A menu opening, by itself, cannot end a move or write velocity.
 void Rebind135(){
   SuspendCombo166();
   if(skill!=Skill.None){
     int next=Array.IndexOf(slots,skill);
     if(next<0)StopSkill();else skillSlot=next;
   }
   if(swing!=null&&Array.IndexOf(slots,Skill.Edge)<0)ClearCombat();
   if(flight>0&&flightType==Skill.Launch&&Array.IndexOf(slots,flightType)<0)ExitLaunch100();
   RecheckBinding159();
   if(spell133!=null){
     int next=Array.IndexOf(slots,spell133.kind);
     if(next<0)UnbindSpell159();else spell133.slot=next;
   }
 }
}
}
