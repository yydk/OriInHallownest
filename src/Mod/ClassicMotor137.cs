using System;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Classic keeps the Knight's jump arcs, approach speeds and dash distances.
 const float JumpHeight=Source62.JumpHeight,AirImpulse=Source62.DoubleStrength+.6f,ShortBrake=Source62.ShortBrake;
 const float Grace=Source62.Grace,GroundDash=Source62.GroundDash,AirDash=Source62.AirDash;
 const float GlideBrake=Source62.Gravity*Source62.GlideGravity;
 bool launchCarry100;
  float DashGap83{get{
   return .155f*(Charm83(31)&&hero.DASH_COOLDOWN>0?Mathf.Clamp01(hero.DASH_COOLDOWN_CH/hero.DASH_COOLDOWN):1);
 }}
 void AdvanceClassic137(HeroController h,Vector2 old,float dt){
   var s=h.cState;
   bool held=Key(KeyCode.Space),feather=Key(KeyCode.LeftShift)||Key(KeyCode.RightShift);
   axis=Horizontal;int v=Vertical;
   if(CastLock){axis=v=0;jumpBuf=dashBuf=0;held=feather=false;}
   bounceClock=Mathf.Max(0,bounceClock-dt);
   bool ground=s.onGround&&old.y<.5f;
   // A crouch jump only arms the long wheel cancel. Do not transfer its
   // no-braking state to normal jumps, dashes, gliding or wall movement.
   if(coast100&&(ground||wallFace!=0||ceiling||clamber>0||feather||swing!=null||
       old.y>=0&&Roof(hull.bounds)||axis!=0&&airLock<=0))coast100=false;
   WorldTick(dt,ground);
   feather=Learned81(Feather81)&&WantsGlide134(feather,false,glideLock-Time.time);
   if(ground)wallDouble134=0;
   else wallDouble134=Physics134.DashClock(wallDouble134,dt);
   UpdateClocks135(dt,ground&&!wasGround);
   if(ground){bounceClock=0;history133=new AirHistory133();}
   if(ground||wallFace!=0)spentBow134=spentAirAim133=false;
   if(ground||!leap)sustain133=0;
   bool gliding=feather&&!ground&&dashTime<=0&&wallFace==0&&!ceiling&&flight<=0&&
       swing==null&&spell133==null&&skill==Skill.None;
   openedGlide134=gliding;
   ClearMotionSample133();
   dashCD-=dt;airLock-=dt;turnTime-=dt;landing-=dt;dashExit-=dt;
   wallGrace-=dt;wallExit-=dt;wallLock-=dt;clamber-=dt;glideExit-=dt;detach-=dt;
   if(ground){
     if(!wasGround&&(airTime>.115f||peakDown>6f)){
       hardLand=drop>=5f||peakDown>=16f;
       landing=hardLand?.34f:.15f;
       LandAudio(hardLand);
       if(swing==poke)EndSword(false);
       wallExit=glideExit=clamber=0;
     }
     drop=peakDown=airTime=0;coyote=Grace;doubleSpent=dashSpent=false;jumped=0;leap=false;
   }else {
     airTime+=dt;peakDown=Mathf.Max(peakDown,-old.y);
     drop=old.y>0?0:drop-old.y*dt;if(!openedGlide134)coyote=Mathf.Max(0,coyote-dt);
   }
   wasGround=ground;
   crouch=ground&&v<0&&dashTime<=0;
   float gravity=Gravity*JumpUnit85*tune138[Tune138.GravityScale];
   float x=old.x-(old.x*rootSpeed>0?Mathf.Sign(rootSpeed)*Mathf.Min(Mathf.Abs(rootSpeed),Mathf.Abs(old.x)):0);
   rootSpeed=0;
   // Apply CharacterInstantStop to the landing after a launch. Keep the
   // user's normal ground reversal tuning and the banked speed in the air.
   if(ground&&launchCarry100&&flight<=0){
     if(axis*x<=0)x=0;
     else x=Mathf.Clamp(x,-MaxSpeed*TravelUnit*Stride83,MaxSpeed*TravelUnit*Stride83);
     launchCarry100=false;
   }
   float y=old.y < -h.MAX_FALL_VELOCITY ? old.y : rb.velocity.y;
   if(driveY100!=0&&!ground&&Mathf.Abs(y)>.0001f&&Mathf.Abs(y-old.y)<.1f)y-=driveY100;
   driveY100=0;
   GroundInput71(ground);
   if(axis!=0&&swing==null&&wallFace==0&&dashTime<=0&&airLock<=0)SetFace(axis);
   SwordTick(dt,ground);
      if(!ground&&airMotion!=null)gravity=airMotion.gravity*Unit;
      else if(!ground&&swing==upper)gravity=lumina.launch.gravity*Unit;
      else if(!ground&&swing==poke)gravity=MoveData133.Air[7].gravity*Unit;
      else if(!ground&&HorizontalHammer133&&castTime>=prep&&castTime<prep+hammer.length)
        gravity=MoveData133.Air[8+hammerStep].gravity*Unit;
      else if(!ground&&skill==Skill.Smash&&hammerUp&&castTime<hammer.length)gravity=0;
      else if(!ground&&skill==Skill.Star&&!catching)gravity=Data135.StarGravity*Unit;
      else if(!ground&&skill==Skill.Flap)gravity=FlapGravity134(gravity,y,flapFromGlide134);
      else if(!ground&&skill==Skill.Burst&&castAir&&!castReleased&&slowAirAim133)gravity=Physics134.Aim(gravity,GrenadeAim134);
      else if(!ground&&skill==Skill.Arc&&castAir&&!castReleased&&slowBow134)gravity=Physics134.Aim(gravity,Wisp.BowAir);
   if(Learned81(Wall81)&&!CastLock&&skill!=Skill.Flap&&flight<=0&&bounceClock<=0&&skill!=Skill.Smash&&skill!=Skill.Spike)Walls(ground,v,dt,ref x,ref y);
   else beltY97=0;
   if(!s.onGround&&wallFace!=0)ground=wasGround=false;
   if(ground||ceiling||wallFace!=0)impactMove=null;
   if(ceiling||wallFace!=0||clamber>0){coyote=0;history133.Refresh();}
   if(ceiling||wallFace!=0||clamber>0){dashAge=dashExit=0;dashBump=false;}
   if(Learned81(Hornet81)&&dashBuf>0&&dashTime<=0&&dashCD<=0&&(!dashSpent||ground||wallFace!=0)){
    if(swing!=null)linkAt=0;
    launchCarry100=coast100=dashCoast89=false;airLock=0;
    StopSkill();CloseSpell133();flight=bounceClock=0;EndSword(false);hitTime=0;impactMove=null;
    dashInAir=!ground;dashSpent=dashInAir;
    dashFace=wallFace!=0?-wallFace:axis!=0?axis:s.facingRight?1:-1;
    ReminderDone88("Dash","DOWN");
    dashTime=dashInAir?13f/60f:12f/60f;dashAge=0;dashCD=dashTime+DashGap83;dashBuf=0;
    s.jumping=leap=false;jumped=0;glide=ceiling=grip=crouch=dashBump=false;
    wallFace=0;wallGrace=clamber=turnTime=landing=dashExit=0;
    SetFace((int)dashFace);
    if(!StartShade82(h))Cue("oriDash_Play",.39f);
   }
   if(jumpBuf>0&&ceiling){ceiling=false;jumpBuf=0;detach=.35f;wallExit=.17f;y=-2;}
   bool wallJump=!ground&&wallGrace>0&&nearSide!=0&&wallLock<=0;
   bool normal137=ground||Motion133.CanJump(!openedGlide134,old.y,coyote,ceiling,false);
   if(jumpBuf>0&&(dashTime<=0||dashAge>.115f)&&(normal137||wallJump||Double91&&!doubleSpent)&&(dashTime>0||MovementAllowed135)){
    StopSkill();CloseSpell133();flight=bounceClock=0;EndSword(false);hitTime=0;impactMove=null;
    linkAt=0;
    if(dashTime>0||dashAge<0||dashExit>0){
      x=Mathf.Clamp(x,-MaxSpeed*TravelUnit,MaxSpeed*TravelUnit);
      if(axis==0)x=Mathf.Clamp(x,-8*TravelUnit,8*TravelUnit);
      dashAge=0;dashBump=false;
    }
    bool extra=!wallJump&&!normal137;
    bool third=extra&&usedDouble;
    if(extra){if(third){usedTriple=true;TripleShock(axis);}doubleSpent=true;}
    gravity=Gravity*JumpUnit85*tune138[Tune138.GravityScale];
    float lift=Mathf.Sqrt(2*Gravity*KnightApex84(h,dt,extra)/JumpUnit85);
    if(extra)lift=Mathf.Max(AirImpulse,lift);
    if(!wallJump)lift*=1.025f;
    if(wallJump){
      bool lowRoof=Roof(hull.bounds);
      x=-nearSide*(lowRoof?Source62.RoofX:Source62.WallX)*TravelUnit;lift=lowRoof?Source62.RoofY:Source62.WallY;
      airLock=.108f;wallLock=Source62.WallLock;doubleSpent=dashSpent=false;
      kickSide=-nearSide;wallAnim++;SetFace(kickSide);
    }
    if(!extra&&!wallJump)jumpSeq=(jumpSeq+1)%3;
    crouchJump=crouch&&!extra&&!wallJump;
    coast100=crouchJump;launchCarry100=false;
    y=lift*JumpUnit85*tune138[wallJump?Tune138.WallJumpPower:extra?Tune138.AirJumpPower:Tune138.JumpPower]+gravity*dt*.5f;
    jumped=extra?2:wallJump?3:1;leapAge=0;leap=true;
    coyote=Motion133.JumpClock(true,ground,0,dt);
    ground=wasGround=grip=crouch=ceiling=false;wallFace=0;
    wallGrace=wallExit=glideExit=dashExit=clamber=dashTime=jumpBuf=landing=turnTime=0;
    s.jumping=true;LeaveFloor();Cue(wallJump?(wallAnim%2==0?"oriWallJumpAwayA":"oriWallJump"):third?"oriTripleJump":extra?"oriDoubleJump":crouchJump?"oriSpinJump":"oriJump"+FootSurface(),extra?.38f:.32f);
   }
   jumpBuf=Mathf.Max(0,jumpBuf-dt);dashBuf=Mathf.Max(0,dashBuf-dt);
   leapAge+=dt;
   if(dashTime>0){
     float length=dashInAir?13f/60f:12f/60f;
     float v0=dashAge/length,v1=Mathf.Min(1,(dashAge+dt)/length);
     float dist=(dashInAir?AirDash:GroundDash)*DashUnit85*travelScale*tune138[Tune138.DashDistance];
     var hb=hull.bounds;int faceDash=(int)dashFace;
     if((WallRay(hb,faceDash,hb.center.y)||WallRay(hb,faceDash,hb.min.y+.10f)||WallRay(hb,faceDash,hb.max.y-.13f))&&dashAge>.015f){
       Cue("oriDashIntoWall_Play",.35f);dashTime=dashAge=0;x=0;y=0;dashExit=.16f;dashBump=true;
       int intent=WallIntent137(faceDash,v,ground,0);
       if(Learned81(Wall81)&&intent>0&&!s.touchingNonSlider){
         nearSide=wallFace=faceDash;grip=intent==2;dashExit=0;dashBump=false;wallGrace=.095f;dashSpent=doubleSpent=false;
         wallAge=0;SetFace(faceDash);
       }
     }else{
       x=dashFace*dist*(DashCurve(v1)-DashCurve(v0))/dt;
       dashAge+=dt;dashTime=Mathf.Max(0,length-dashAge-1e-5f);y=0;
       if(dashTime<=0){dashAge=-1;dashExit=dashInAir?.2f:.15f;}
     }
     glide=false;
   }else if(clamber>0){
    SetFace(kickSide);
    x=kickSide*MaxSpeed*.65f*TravelUnit;y=clamber>.19f?9f*Unit:Mathf.Max(-4f,y-gravity*dt*2);
    if(clamber<.19f&&axis*kickSide<=0)x=0;
    glide=false;
   }else if(wallFace==0&&!ceiling){
    if(dashAge<0){x=dashFace*Source62.DashExitSpeed*TravelUnit;dashAge=0;dashCoast89=true;}
    if(axis!=0||x==0||leap||swing!=null||skill!=Skill.None||flight>0||bounceClock>0)dashCoast89=false;
    float stride=Stride83;
    float top=(ground?MaxSpeed:Source62.AirSpeed)*TravelUnit*stride*tune138[ground?Tune138.GroundSpeed:Tune138.AirSpeed];
    if(s.inWalkZone)top*=.52f;
    if(crouch)top*=.45f;
    if(ground&&!Rapid71&&!crouch&&axis*x<0&&Mathf.Abs(x)>top*.52f&&turnTime<=0&&swing==null)turnTime=.19f;
    float accel=(ground?(axis==0?Brake:GroundAccel):axis==0?Source62.AirBrake:AirAccel)*TravelUnit*stride;
    // Resist only momentum the player is trying to shed. Starting, same-
    // direction acceleration, dash carry and all vertical arcs are unchanged.
    if(axis*x<=0&&x!=0&&swing==null&&skill==Skill.None&&flight<=0&&bounceClock<=0&&
       !grip&&!glide&&!feather&&!dashCoast89&&(dashExit<=0||axis!=0))accel/=turnInertia89;
    if(!ground&&skill==Skill.Flap){
      top*=Wisp.FlapSpeed;accel*=axis==0?Wisp.FlapDecel:Wisp.FlapAccel;
    }
    if(!ground&&coast100&&launchCarry100&&axis==0)accel=0;
    // Launch controls both axes during its speed curve. Air control and
    // gravity resume on exit, including an early exit via the skill wheel.
    if(!ground&&flight>0&&flightType==Skill.Launch){accel=0;gravity=0;}
    if(airLock<=0){
      if(skill==Skill.Burst||skill==Skill.Spike||spell133!=null){
       float brake=(ground?Brake:Source62.AirBrake)*TravelUnit*stride;
       accel=(ground?GroundAccel:AirAccel)*TravelUnit*stride;
       Settings134(skill,ground,TravelUnit,ref accel,ref brake,ref top);
       if(spell133!=null&&!spell133.fired)
         Settings134(spell133.kind,ground,TravelUnit,ref accel,ref brake,ref top);
       if(skill==Skill.Burst&&!ground&&castAir&&!castReleased){
         accel=0;
         if(slowAirAim133){top=Physics134.Aim(top,GrenadeAim134);brake=AirBrake134*Unit;}
       }
       x=Physics134.Horizontal(x,ground&&swing!=null&&!steadySword83?0:axis,accel,brake,top,dt);
      }else x=Mathf.MoveTowards(x,ground&&swing!=null&&!steadySword83?0:axis*top,accel*dt);
    }
    if(s.onConveyor||s.inConveyorZone)x=rb.velocity.x;
    if(!ground){
     if(leap&&y<=0){s.jumping=false;leap=false;}
     if(leap&&!held&&leapAge>.045f)y=Mathf.Max(0,y-ShortBrake*JumpUnit85*dt);
     bool prev=glide;
     glide=gliding&&y<=0;
     if(glide){
       glideAge=prev?glideAge+dt:0;glideExit=0;
       y=Mathf.Max(-GlideFall*Unit*tune138[Tune138.GlideFall],y-GlideBrake*Unit*dt);
       if(y>-6)drop=peakDown=0;
     }else{
       if(prev)glideExit=.14f;
       y=Mathf.Max(-38f,y-gravity*dt);
     }
    }else glide=false;
   }
   TickSpell133(dt,ref x,ref y,ground);
   if(swing!=null)AttackStep(dt,ref x,ref y,ref ground);
   else if(dashTime<=0)KitMotion(dt,ref x,ref y,ref ground);
   DispatchMotion133(dt,ref x,ref y,ref ground);
   if(!Usable(h))return;
   Lower(ground&&(swing==low||(crouch&&swing==null)||landing>.15f&&hardLand));
   if(!ground){s.willHardLand=false;h.ResetHardLandingTimer();}
   if(!ground||dashTime>0||dashAge<0)y-=Physics2D.gravity.y*rb.gravityScale*dt;
   rb.velocity=new Vector2(x,y);
 }
 float KnightApex84(HeroController h,float dt,bool wings){
   float dv=-Physics2D.gravity.y*h.DEFAULT_GRAVITY*dt;
   float v=h.JUMP_SPEED*(wings?1.1f:1)-dv;
   if(dv<=0||v<=0)return JumpHeight*JumpUnit85;
   int more=Mathf.FloorToInt(v/dv);
   int steps=wings?h.DOUBLE_JUMP_STEPS-3:h.JUMP_STEPS+1;
   return dt*((steps+more)*v-dv*more*(more+1)*.5f);
 }
 float DashCurve(float t){
   // SeinDashNew scales the puppet's root displacement to the dash distance.
   string key=dashInAir?"AirDashForwardStart":"DashForwardStart";
   float duration=rig.Duration(key);
   return Mathf.InverseLerp(rig.RootAt(key,0).z,rig.RootAt(key,duration).z,rig.RootAt(key,t*duration).z);
 }
 void ExitClassic137(){
   float age=flightTotal-flight;
   if(age<=Wisp.LaunchEnd*Wisp.SurfTime+.00001f&&Vector2.Dot(rb.velocity,flightDir)>0){
     // The cut retains the launch motor's instantaneous velocity. Use
     // the last completed physics sample, never an accumulated impulse.
     rb.velocity=JumpSpeed100(Mathf.Max(0,age-Time.fixedDeltaTime));
     launchCarry100=true;
   }else coast100=false;
   flight=0;pose=null;airLock=0;
 }
 float TravelLaunch104(float t){
   float up=Mathf.SmoothStep(.57f,1.14f,Mathf.Clamp01(t/.16f));
   return Wisp.LaunchSpeed*LaunchRange83*tune138[Tune138.LaunchSpeed]*TravelUnit*up*
     SourceCurves.At(SourceCurves.LaunchSpeed,Mathf.InverseLerp(.22f,1,t));
 }
 void ClassicFlight137(float dt,ref float x,ref float y,ref bool ground){
   float age=flightTotal-flight,t=age/flightTotal;
   bool launch=flightType==Skill.Launch;
   bool cut=launch&&System.Array.IndexOf(slots,Skill.Launch)<0;
   Vector2 v=launch?(cut?JumpSpeed100(age):flightDir*TravelLaunch104(t)):
     flightDir*(Wisp.BashSpeed*.845f*bashScale71*TravelUnit*tune138[Tune138.BashSpeed]*Mathf.Lerp(1,.15f,Mathf.SmoothStep(0,1,t)));
   float speed=v.magnitude;
   Vector2 direction=speed>.0001f?v/speed:flightDir;
   var hit=Physics2D.BoxCast(Center,hull.bounds.size*.91f,0,direction,speed*dt+.04f,1<<8);
   if(hit.collider!=null&&!hit.collider.isTrigger&&hit.distance>.0001f){
     v=direction*(Mathf.Max(0,hit.distance-.025f)/dt);flight=dt;
     RangeBurst(3692,hit.point,.88f,.30f,1,Angle44(flightDir));
     AtSound("oriDashIntoWall_Play",hit.point,.31f);Shake(.16f,.16f);
     Pulse(hit.point,1.65f,.18f,flightType,6);
   }
   if(flightType==Skill.Launch&&Rebound(v.magnitude*dt,v,age,ref x,ref y,ref ground))return;
   x=v.x;y=v.y;ground=false;wasGround=false;flight=Mathf.Max(0,flight-dt);
   sign=flightDir.x<0?-1:1;SetFace(sign);
   pose=flightType==Skill.Bash?"Bash"+DirectionName(flightDir,false):"ChargeJump"+DirectionName(flightDir,false);
   poseTime=age;poseLoop=false;
   if(!lumina.MoonOn)lumina.Burst(Center-flightDir*.65f,3,Tint(flightType),3,.3f);
   if(cut&&flight>0){launchCarry100=true;flight=0;}
   if(flight<=0){pose=null;airLock=0;}
 }
}
}
