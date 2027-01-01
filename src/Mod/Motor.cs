using System;
using UnityEngine;
using Modding;
using GlobalEnums;

namespace OriHall {
public partial class Bridge {
 // The collision skin stays the same for both locomotion profiles.
 internal const float Size85=.90f;
 static readonly float JumpUnit85=Native137?1f:1.08f,Unit=Native137?1f:1.08f*Size85,
   DashUnit85=Native137?1f:1.08f*.79f;
 const float GroundAccel=Source62.GroundAccel, Brake=Source62.Brake, AirAccel=Source62.AirAccel, MaxSpeed=Source62.MaxSpeed;
 const float Gravity=Source62.Gravity;
 const float Buffer=.105f;
 // Keep HK's native Sprintmaster + Dashmaster synergy. Scale only
 // player-directed movement, never jumps, auto-steps or knockback.
 float Stride83{get{
   if(!Charm83(37)||hero.RUN_SPEED<=0)return 1;
   return Mathf.Max(1,(Charm83(31)?hero.RUN_SPEED_CH_COMBO:hero.RUN_SPEED_CH)/hero.RUN_SPEED);
 }}
 float LaunchRange83{get{
   return Charm83(31)&&hero.RUN_SPEED>0?Mathf.Max(1,hero.RUN_SPEED_CH/hero.RUN_SPEED):1;
 }}
 const float GlideFall=Source62.GlideFall;
 HeroController hero;
 Rigidbody2D rb;
 Renderer native;
 Collider2D hull;
 OriRig rig,featherRig;
 Stage stage3D;
 bool enabledOri=true, suppress,ready,broken;
 bool doubleSpent{
    get{return usedDouble&&(!Has(2)||usedTriple);}
    set{usedDouble=value;if(!value)usedTriple=false;}
 }
 int jumped, jumpSeq;
 bool dashCoast89;
 bool leap, usedDouble, usedTriple, dashSpent, dashInAir, glide, wasGround;
 float jumpBuf,dashBuf,dashCD,dashTime,dashAge,dashFace,coyote,airLock,leapAge;
 int axis,wallFace,nearSide,kickSide,wallAnim,lipSide;
 float lipX,lipY,lipLeft;
 bool crouch,crouchJump,grip,ceiling,hardLand,dashBump;
 float turnTime,landing,banner,wallAge,wallExit,wallGrace,wallLock,clamber;
 float airTime,drop,peakDown,dashExit,glideAge,glideExit,ceilingAge,detach;
 BoxCollider2D hurtBox;
 Vector2 hurtSize,hurtOffset;
 bool lowered;
 public bool Usable(HeroController h){
  if(cellPlaying93||Acquiring81||!enabledOri||!ready||h!=hero||h==null||h.cState==null||rb==null||h.controlReqlinquished||!h.acceptingInput||h.inAcid||h.wallLocked)return false;
  var s=h.cState;
  return !(s.dead||s.transitioning||s.hazardDeath||s.hazardRespawning||s.recoiling||s.recoilFrozen||s.casting||s.castRecoiling||s.spellQuake||s.superDashing||s.superDashOnWall||s.freezeCharge||s.focusing||s.dashing||s.backDashing||s.swimming||s.isPaused||s.bouncing||s.shroomBouncing||s.wallSliding||s.recoilingLeft||s.recoilingRight||GameManager.instance.isPaused)
    && (h.hero_state==ActorStates.idle||h.hero_state==ActorStates.running||h.hero_state==ActorStates.airborne||h.hero_state==ActorStates.grounded||h.hero_state==ActorStates.wall_sliding);
 }
 float beltY97;
 // The platform speed can oppose the animator delta. Recover both signs
 // only if the rigidbody still has the exact combined speed we gave it.
 bool combinedHammer161;
 float combinedX161;
 void ResetMotor(){
   combinedHammer161=false;ResetHammerGravity161();
   pendingMelee142=-1;meleeStep160=0;ResetMotion133();
   touchedGround144=flapActive144=false;runDelay144=0;
   dashBack144=restoreLocal144=false;lastDashRoot144=localX144=0;
   beltY97=0;
   StopShade82();
   if(leap&&hero!=null&&hero.cState!=null)hero.cState.jumping=false;
   bashAge134=Wisp.Friction;spentBow134=slowBow134=false;
   endingDash135=coast100=false;wallCoast135=0;driveY100=0;dashCoast89=false;dashAge=0;leap=doubleSpent=dashSpent=glide=wasGround=false;
   grip=ceiling=crouch=crouchJump=hardLand=dashBump=false;GroundInput71(false);
   jumped=axis=wallFace=nearSide=kickSide=lipSide=0;
   wallDouble134=dashWall134=0;openedGlide134=flapFromGlide134=false;
   ResetCombo144();runningJumps144=0;runningWindow144=0;airLock=jumpBuf=dashBuf=dashCD=dashTime=coyote=landing=turnTime=0;
   wallAge=wallExit=wallGrace=wallLock=clamber=airTime=drop=peakDown=dashExit=glideAge=glideExit=ceilingAge=detach=0;
   ClearCombat();Lower(false);ResetKitAction();
   lastJump=Key(KeyCode.Space);lastMouse=Mouse;lastDash=DashKey;
 }
 void BindHurtBox(HeroController h){
   var hit=h.GetComponentInChildren<HeroBox>(true);
   hurtBox=hit==null?null:hit.GetComponent<BoxCollider2D>();
   if(hurtBox==hull||hurtBox!=null&&!hurtBox.isTrigger)hurtBox=null;
   if(hurtBox!=null){hurtSize=hurtBox.size;hurtOffset=hurtBox.offset;}
 }
 void Lower(bool on){lowered=on;RefreshBoxes85();}
 partial void InstallPlayer(){
   InstallClash140();
   InstallSoul85();InstallShakes();InstallShards();InstallInventory80();InstallAcquisition81();InstallDream82();
   On.TinkEffect.OnTriggerEnter2D+=SpikeTrigger80;
   InstallShade82();
   On.ShadowGateColliderControl.FixedUpdate += GateCollider71;
   On.InControl.PlayerAction.UpdateBindings += Bindings;
   On.HeroController.CanAttack += (orig,h)=>!Usable(h)&&orig(h);
   On.HeroController.TakeDamage += Damage;
   On.HeroController.FixedUpdate += PhysicsStep;
   On.HeroController.LookForQueueInput += ReadInput;
   On.HeroController.CanJump += (orig,h)=>!suppress&&orig(h);
   On.HeroController.CanDoubleJump += (orig,h)=>!suppress&&orig(h);
   On.HeroController.CanWallJump += (orig,h)=>!suppress&&orig(h);
   On.HeroController.CanDash += (orig,h)=>!suppress&&orig(h);
   On.HeroController.CanWallSlide += (orig,h)=>!Usable(h)&&orig(h);
   On.HeroController.Jump += (orig,h)=>{if(!leap||!Usable(h))orig(h);};
   On.HeroController.JumpReleased += ReleaseJump95;
 }
 void ReleaseJump95(On.HeroController.orig_JumpReleased orig,HeroController h){
   if(!Usable(h)){orig(h);return;}
   // Ori owns short jumps, upward recoil, bash, launch and attack motion.
   // The native release poll only needs to clear queues on neutral/falling ticks.
   if(leap)return;
   if(rb.velocity.y>0||grip||wallFace!=0||ceiling||clamber>0){
     return;
   }
   orig(h);
 }
 void Bind(HeroController h){
  if((h==hero&&ready&&native!=null&&hull!=null&&rb!=null)||broken||h==null||!h.gameObject.activeInHierarchy)return;
  if(native!=null)native.forceRenderingOff=false;
  ClearClash140();ResetMotor();ReleaseBoxes85();ready=false;hero=h;
  waterActor86=h.GetComponent<tk2dSpriteAnimator>();pulse86=h.GetComponent<InvulnerablePulse>();blinkStart86=-1;onWater86=false;
  native=h.GetComponent<MeshRenderer>();hull=h.GetComponent<Collider2D>();rb=h.GetComponent<Rigidbody2D>();
  if(native==null||hull==null||rb==null)return;
  if(rig==null)rig=new OriRig(transform,h.gameObject.layer);
  if(featherRig==null)featherRig=new OriRig(transform,h.gameObject.layer,true);
  if(stage3D==null)stage3D=new Stage(transform,h.gameObject.layer);
  BindSound(h);Arm(h);BindHurtBox(h);BindBoxes85();LoadKit(h);
  ready=true;Note("bound "+h.gameObject.name+" layer="+h.gameObject.layer+" collider="+hull.bounds+" dt="+Time.fixedDeltaTime+" gravity="+rb.gravityScale);
 }
 void PhysicsStep(On.HeroController.orig_FixedUpdate orig,HeroController h){
  if(h==hero){CheckPair146();StepClash140();RefreshBoxes85();}
  if(HoldSoul96(h))return;
  if(h==hero&&shadeActive82&&(dashTime<=0||!enabledOri||!ready))StopShade82();
  if(!Usable(h)){
   if(h==hero&&ready&&enabledOri&&!GameManager.instance.isPaused){
     ResetMotor();
     if(h.cState.dead||h.cState.transitioning||h.cState.hazardDeath||h.cState.hazardRespawning)hitTime=0;
   }
   orig(h);return;
  }
  Vector2 before=rb.velocity;
  orig(h);
  if(!Usable(h))return;
  try{
    Advance(h,before,Time.fixedDeltaTime);
    for(int i=shots.Count-1;i>=0;i--)if(shots[i].caught137)shots.RemoveAt(i);
    // Leave the flag set for the last motion step through Physics2D. An
    // interrupted dash (jump, wall or skill) no longer carries immunity.
    if(shadeActive82&&(dashTime<=0||endingDash135))StopShade82();
  }
  catch(Exception e){Transient(e);}
 }
 // Discard a stale action when an enemy is pooled or a room unloads mid-hit.
 // Keep the permanent safety fallback for broken data or repeated faults.
 int recentFaults;
 float faultBegin=-10;
 void Transient(Exception e){
   float now=Time.realtimeSinceStartup;
   if(now-faultBegin>1){faultBegin=now;recentFaults=0;}
   if(!ready||++recentFaults>=4){Fail(e);return;}
   try{
     ClearWorld();ResetMotor();
     if(bladeContact!=null)bladeContact.enabled=false;
     Note("isolated action "+e);
   }catch(Exception nested){Fail(nested);}
 }
 void Fail(Exception e){
   ClearClash140();StopShade82();ResumeClock();broken=true;ready=enabledOri=false;
   if(native!=null)native.forceRenderingOff=false;
   Lower(false);StopAudio();Hide();Note("Fallback to knight: "+e);
 }
 void SetFace(int dir){
   if(dir>0&&!hero.cState.facingRight)hero.FaceRight();
   if(dir<0&&hero.cState.facingRight)hero.FaceLeft();
 }
 void LeaveFloor(){
   var s=hero.cState;
   s.falling=false;s.onGround=false;s.willHardLand=false;
   hero.hero_state=ActorStates.airborne;
 }
 readonly RaycastHit2D[] rays=new RaycastHit2D[8];
 bool WallRay(Bounds b,int sign,float h){return WallSurface97(b,sign,h)!=null;}
 Collider2D WallSurface97(Bounds b,int sign,float h){
   int n=Physics2D.RaycastNonAlloc(new Vector2(b.center.x,h),Vector2.right*sign,rays,b.extents.x+.105f,1<<8);
   for(int i=0;i<n;i++){
    var c=rays[i].collider;
    if(c!=null&&!c.isTrigger&&rays[i].normal.x*sign<-.85f&&c.GetComponent<NonSlider>()==null)return c;
   }
   return null;
 }
 bool Roof(Bounds b){
   int n=Physics2D.RaycastNonAlloc(b.center,Vector2.up,rays,b.extents.y+.1f,1<<8);
   for(int i=0;i<n;i++){
    var c=rays[i].collider;
    if(c!=null&&!c.isTrigger&&rays[i].normal.y<-.9f&&c.GetComponent<NonSlider>()==null)return true;
   }
   return false;
 }
 // Check that both the underside and the approach to the outer edge are clear.
 // Use velocity for both legs of the move so a moving obstacle can still stop us.
 bool FindLip(Bounds b,int side){
   Vector2 outside=new Vector2(b.center.x-side*2.62f,b.max.y+.24f);
   var rim=Physics2D.Raycast(outside,side*Vector2.right,2.62f,1<<8);
   if(rim.collider==null||rim.collider.isTrigger||rim.distance<.08f||
      rim.normal.x*side>-.85f||rim.collider.GetComponent<NonSlider>()!=null)return false;
   float x=rim.point.x-side*(b.extents.x+.04f);
   float reach=(b.center.x-x)*side;
   if(reach<.09f||reach>2.47f)return false;
   var size=new Vector2(b.size.x-.04f,b.size.y-.08f);
   if(Physics2D.BoxCast(b.center,size,0,-side*Vector2.right,reach,1<<8).collider!=null)return false;
   if(Physics2D.BoxCast(new Vector2(x,b.center.y),size,0,Vector2.up,.72f,1<<8).collider!=null)return false;
   lipSide=side;lipX=x;lipY=b.max.y+.55f;lipLeft=.58f;return true;
 }
 void Walls(bool grounded,int v,float dt,ref float x,ref float y){
   var s=hero.cState;var b=hull.bounds;
   int former=wallFace;bool wasGrip=grip;
   float previousBelt=wasGrip?beltY97:0;
   beltY97=0;
   Collider2D surface=null;
   wallFace=0;
   int side=former!=0?former:axis!=0?axis:dashTime>0?(int)dashFace:hero.touchingWallL?-1:hero.touchingWallR?1:0;
   if(side==0&&v>0)side=s.facingRight?1:-1;
   if(lipSide!=0&&(v<=0||axis*lipSide<0||grounded||dashTime>0||swing!=null||detach>0||s.touchingNonSlider||(lipLeft-=dt)<=0))lipSide=0;
   bool corner=!grounded&&v>0&&former!=0&&wasGrip&&swing==null&&dashTime<=0&&Roof(b);
   if(corner&&lipSide==0&&axis*former>=0)FindLip(b,former);
   if(lipSide!=0){
     if((b.center.x-lipX)*lipSide>.012f){
       ceiling=true;ceilingAge=.2f;grip=false;wallGrace=0;
       x=-lipSide*Mathf.Min(8f*TravelUnit,Mathf.Abs(b.center.x-lipX)/dt);y=.08f;
       SetFace(-lipSide);return;
     }
     if(b.max.y<lipY){
       ceiling=false;grip=true;wallFace=nearSide=lipSide;wallGrace=.095f;
       x=0;y=8f*TravelUnit;SetFace(lipSide);return;
     }
     lipSide=0;
   }
   if(ceiling||corner||(!grounded&&v>0&&former==0&&clamber<=0&&jumped!=3&&detach<=0&&wallLock<=0)){
    bool was=ceiling;
    ceiling=v>0&&!grounded&&swing==null&&dashTime<=0&&Roof(b)&&!s.touchingNonSlider;
    if(ceiling){
      grip=false;ceilingAge=was?ceilingAge+dt:0;
      s.jumping=leap=false;doubleSpent=dashSpent=false;
      x=Mathf.MoveTowards(x,axis*8*TravelUnit*Stride83,60*TravelUnit*dt*Stride83);y=.12f;wallGrace=0;return;
    }
    if(was){detach=.22f;wallExit=.14f;}
   }
   if(!s.touchingNonSlider&&side!=0&&clamber<=0&&wallLock<=0&&swing==null&&dashTime<=0){
    var middle=WallSurface97(b,side,b.center.y);
    var upperFace=WallSurface97(b,side,b.max.y-.18f);
    var lowerFace=WallSurface97(b,side,b.min.y+.12f);
    bool mid=middle!=null,hi=upperFace!=null,lo=lowerFace!=null;
    surface=mid?middle:hi?upperFace:lowerFace;
    int intent=detach>0?0:WallIntent137(side,v,grounded,y);
    if((mid||hi||lo)&&!grounded&&detach<=0&&axis*side>=0){nearSide=side;wallGrace=.095f;}
    if(!grounded&&!mid&&!hi&&former!=0&&wasGrip&&v>0&&axis*side>=0&&!Roof(b)&&y>0){
      clamber=.31f;kickSide=side;wallGrace=0;wallLock=.27f;leap=s.jumping=false;
    }else if((mid||hi||lo)&&intent>0){
      wallFace=side;
      grip=intent==2;
    }
   }
   if(wallFace==0){
     if(former!=0)wallExit=.15f;
     grip=false;return;
   }
   wallAge=former==wallFace?wallAge+dt:0;
   wallExit=0;wallGrace=.095f;nearSide=wallFace;
   dashAge=0;dashExit=0;dashBump=false;
   if(wasGrip!=grip)wallAge=0;
   SetFace(wallFace);
   doubleSpent=dashSpent=false;
   leap=s.jumping=false;glide=false;turnTime=0;
   x=.45f*wallFace;
   // Native vertical conveyors drive wallSliding / superDashOnWall only.
   // Climb relative to the surface. Never accumulate belt speed across ticks.
   var belt=surface?surface.GetComponent<ConveyorBelt>():null;
   if(belt&&belt.isActiveAndEnabled&&belt.vertical)beltY97=belt.speed;
   if(!grip){y=beltY97+Motion133.Slide(y-previousBelt,JumpUnit85,dt);return;}
   y=!wasGrip?0:y-previousBelt;
   float scale=TravelUnit*Stride83*(Native137?1f:1.18f);
   y=beltY97+Climb134(y,v,Source62.ClimbUp*scale*tune138[Tune138.ClimbSpeed],Source62.ClimbDown*scale*tune138[Tune138.ClimbSpeed],Source62.ClimbAccel*scale,dt);
   if(grip&&v>0&&grounded&&y>0){if(beltY97==0)y=Mathf.Max(.8f,y);LeaveFloor();}
 }
 // Slot numbers are the ordering in SeinLogicCycle, not ability ids.
 // Environment-only states are left to the HK controller.
 static long Phase134(int slot){return 1L<<(slot/10-1);}
 const long fixedStates134=(1L<<4)|(1L<<6)|(1L<<7)|(1L<<17)|(1L<<18)|(1L<<19)|
   (1L<<20)|(1L<<22)|(1L<<23)|(1L<<27)|(1L<<33)|(1L<<37)|(1L<<47);
 long Active134(){
   if(LiveLaunch142)return fixedStates134|Phase134(490);
   if(flight>0)return fixedStates134|Phase134(flightType==Skill.Bash?170:490);
   if(skill==Skill.Heal)return fixedStates134|Phase134(160);
   if(skill==Skill.Burst)return fixedStates134|Phase134(430);
   if(skill==Skill.Arc)return fixedStates134|Phase134(520);
   return fixedStates134;
 }
 void Advance(HeroController h,Vector2 old,float dt){
   var s=h.cState;
   bool held=Key(KeyCode.Space),feather=Key(KeyCode.LeftShift)||Key(KeyCode.RightShift);
   axis=Horizontal;int v=Vertical;
   bool aimingBurst=skill==Skill.Burst&&!castReleased&&Held(skillSlot);
   bool openingAim=aimingBurst&&castTime==0;
   bool turretOnly=skill==Skill.None&&spell133!=null&&spell133.kind==Skill.Sentry&&!LiveLaunch142;
   if(CastLock||LiveLaunch142){
     axis=v=0;dashBuf=0;feather=false;
     if(!aimingBurst&&!turretOnly){jumpBuf=0;held=false;}
   }
   bounceClock=Mathf.Max(0,bounceClock-dt);
   bool ground=s.onGround&&old.y<.5f;
   if(flapActive144&&(flapElapsed144+=dt)>Data135.FlapLeafAttackCooldown)flapActive144=false;
   touchedGround144|=ground;
   float raw144=CastLock||LiveLaunch142?0:RawAxis144(axis);
   bool running144=(States135()&Data135.BlockRun)==0;
   float run144=RunInput144(raw144,ground&&running144,dt,ref runDelay144);
   ReadTurn144(run144);
   axis=Math.Sign(run144);
   // CharacterAirNoDeceleration is cleared by contact or a new input.
   wallCoast135=Physics134.DashClock(wallCoast135,dt);
   if(ground||axis!=0||wallFace!=0||ceiling)wallCoast135=0;
   // JumpOffTarget sets NoDeceleration. Bash renews it for the initial
   // interval only. A direction or contact still wins on this step.
   // ApplyFrictionToSpeed is independent and still runs at 280.
   if(flight>0&&flightType==Skill.Bash&&bashAge134+dt<Wisp.Decel)coast100=true;
   if(coast100&&(ground||wallFace!=0||ceiling||old.y>=0&&Roof(hull.bounds)||axis!=0))coast100=false;
   if(unboundAim166&&(ground||wallFace!=0||ceiling))unboundAim166=false;
   WorldTick(dt,ground);
   feather=Learned81(Feather81)&&WantsGlide134(feather,false,glideLock-Time.time);
   if(ground)wallDouble134=0;
   else wallDouble134=Physics134.DashClock(wallDouble134,dt);
   UpdateClocks135(dt,ground&&!wasGround);
   if(ground){bounceClock=0;history133=new AirHistory133();}
   if(Native137)LandPoke155(ground?0:WallContacts155());
   if(ground||wallFace!=0)spentBow134=spentAirAim133=false;
   if(ground||!leap)sustain133=0;
   bool gliding=feather&&!ground&&dashTime<=0&&wallFace==0&&!ceiling&&flight<=0&&
       swing==null&&spell133==null&&skill==Skill.None;
   // Snapshot the providers before the grenade handler can cancel aim.
   // Blocked providers do not spend jumps or advance the ground clock.
   long jumpFlags=gliding?Data135.IsGliding:0L;
   bool castingAtJump=CastingAtJump159();
   if(castingAtJump)jumpFlags|=Data135.IsCastingSpell;
   bool activeJump=Motion133.AllowsJump(jumpFlags,0);
   bool activeDouble=(jumpFlags&Data135.BlockDoubleJump)==0;
   bool previousContact=ground||wasGround;
   dashCD=Physics134.DashClock(dashCD,dt);airLock-=dt;turnTime-=dt;landing-=dt;dashExit-=dt;
   wallGrace-=dt;wallExit-=dt;wallLock-=dt;clamber-=dt;glideExit-=dt;detach-=dt;
   if(ground){
     if(!wasGround&&(airTime>.115f||peakDown>6f)){
       hardLand=drop>=5f||peakDown>=16f;
       landing=hardLand?.34f:.15f;
       LandAudio(hardLand);
       if(swing==poke)EndSword(false);
       wallExit=glideExit=clamber=0;
     }
     drop=peakDown=airTime=0;doubleSpent=dashSpent=false;jumped=0;leap=false;
   }else {
     airTime+=dt;peakDown=Mathf.Max(peakDown,-old.y);
     drop=old.y>0?0:drop-old.y*dt;
   }
   wasGround=ground;
   crouch=ground&&v<0&&dashTime<=0;
   float gravity=Gravity*JumpUnit85*tune138[Tune138.GravityScale];
   float x=old.x-(old.x*rootSpeed>0?Mathf.Sign(rootSpeed)*Mathf.Min(Mathf.Abs(rootSpeed),Mathf.Abs(old.x)):0);
   if(combinedHammer161&&Mathf.Abs(old.x-combinedX161)<.0001f)x=old.x-rootSpeed;
   combinedHammer161=false;
   rootSpeed=0;
   if(restoreLocal144){
     x=localX144;
     if(dashTime<=0&&dashAge<0&&!finished144)x=Handoff144(x,raw144);
     restoreLocal144=false;
   }
   float y=old.y < -h.MAX_FALL_VELOCITY ? old.y : rb.velocity.y;
   if(driveY100!=0&&!ground&&Mathf.Abs(y)>.0001f&&Mathf.Abs(y-old.y)<.1f)y-=driveY100;
   driveY100=0;
   GroundInput71(ground);
   if(ground)ResetHammerGravity161();
   // Stomp overrides normal air steering and gravity until contact.
   bool stomping145=!ground&&skill==Skill.Smash&&castAir&&hammerDown&&!castReleased;
   if(!stomping145&&axis!=0&&swing==null&&wallFace==0&&dashTime<=0&&airLock<=0)SetFace(axis);
   ClearMotionSample133();
   bool enteredAt490=false;
   ApplySwordLift160(dt,x,ref y,ground);
   bool normal133=false,wallJump=false;
   var cycle=new Cycle134();
   cycle.Refresh(Active134());
   for(int slot;(slot=cycle.Take())!=0;){
     bool refresh=false;
     switch(slot){
     case 50:{
       if(LiveLaunch142||unboundAim166||stomping145)break;
      if(!ground&&airMotion!=null)gravity=airMotion.gravity*Unit;
      else if(!ground&&swing==upper)gravity=lumina.launch.gravity*Unit;
      else if(!ground&&swing==poke)gravity=MoveData133.Air[7].gravity*Unit;
      // Gravity is owned by the current weapon until its final movement
      // sample. A ground combo can lift off without changing its move.
      else if(!ground&&HorizontalHammer133&&!airMotionEnd160)
        gravity=SimpleGravity161(gravity,dt);
      else if(!ground&&(GroundForward161&&!airMotionEnd160||GroundSlam166))
        gravity=5f*Unit;
      else if(!ground&&skill==Skill.Smash&&hammerUp&&(castAir?!airMotionEnd160:castTime<hammer.length))gravity=0;
      else if(!ground&&skill==Skill.Star&&!catching)gravity=Data135.StarGravity*Unit;
      else if(!ground&&skill==Skill.Flap)gravity=FlapGravity134(gravity,y,flapFromGlide134);
      // SeinGrenadeAttack reduces gravity throughout every airborne aim.
      // Only BeginAiming and the air speed cap depend on the ground reset.
      else if(!ground&&skill==Skill.Burst&&castAir&&!castReleased)gravity=Physics134.Aim(gravity,GrenadeAim134);
      else if(!ground&&skill==Skill.Arc&&castAir&&!castReleased&&slowBow134)gravity=Physics134.Aim(gravity,Wisp.BowAir);
       if(!ground&&dashTime>0){
         float factor144=dashInAir?Curve144(dashBack144?airBackward144:airForward144,dashAge):1;
         y=Physics134.Gravity(y,gravity*factor144,80*Unit,dt);
       }
       if(!ground&&dashTime<=0&&wallFace==0&&!ceiling&&clamber<=0){
         if(leap&&y<=0){s.jumping=false;leap=false;}
         // The old compatibility motor counted the takeoff step, then
         // braked before gravity. Slot 240 advances the pose clock later,
         // and slot 480 starts that clock at zero after takeoff.
         if(!Native137&&leap&&!held&&leapAge+dt+dt>.045f&&y>0)
           y=Mathf.Max(0,y-Source62.ShortBrake*JumpUnit85*dt);
         bool open=gliding&&y<=0;
         y=Physics134.Gravity(y,Motion133.GlideGravity(open,y,gravity),Native137?80*Unit:38f,dt);
         if(open)y=Mathf.Max(-GlideFall*Unit*tune138[Tune138.GlideFall],y);
       }
       break;
     }
     case 70:{
       if(LiveLaunch142)break;
       break;
     }
     case 80:{
       if(LiveLaunch142||stomping145)break;
       if(wallFace!=0||ceiling||clamber>0)break;
       if(dashAge<0){dashAge=0;dashCoast89=true;}
       if(axis!=0||x==0||leap||swing!=null||skill!=Skill.None||spell133!=null||flight>0||bounceClock>0)dashCoast89=false;
       float stride=Stride83;
       bool useFloor144=GroundSet144(touchedGround144,airTime);
       float top=(useFloor144?MaxSpeed:Source62.AirSpeed)*TravelUnit*stride*tune138[useFloor144?Tune138.GroundSpeed:Tune138.AirSpeed];
       if(dashTime>0)top*=Curve144(maxSpeed144,dashAge/(endingDash135?DashEnd144:DashStart144));
       if(s.inWalkZone)top*=.52f;
       if(crouch)top*=.45f;
       if(ground&&!Rapid71&&!crouch&&axis*x<0&&Mathf.Abs(x)>top*.52f&&turnTime<=0&&swing==null)turnTime=.19f;
       float accel=(useFloor144?GroundAccel:AirAccel)*TravelUnit*stride;
       float brake=(useFloor144?Brake:Source62.AirBrake)*TravelUnit*stride;
       bool launchTail148=!Native137&&flight>0&&flightType==Skill.Launch&&flightTotal-flight>=CompatibilityDrive148;
       if(axis*x<=0&&x!=0&&swing==null&&skill==Skill.None&&spell133==null&&(flight<=0||launchTail148)&&!feather&&!dashCoast89){
         accel/=turnInertia89;brake/=turnInertia89;
       }
       if(!catching)Settings134(skill,ground,TravelUnit,ref accel,ref brake,ref top);
       // MeleeComboMoveHammerSimple.ModifyHorizontalPlatformMovementSettings
       // uses AirSpeedSet.acceleration / maxSpeed, preserving deceleration.
       // Components 19548, 19285 and 19319 all select (10, 0, 5).
       if(!ground&&HorizontalHammer133&&!airMotionEnd160){
         accel=10f*TravelUnit*stride;
         top=5f*TravelUnit*stride*tune138[Tune138.AirSpeed];
       }
       if(spell133!=null&&!spell133.fired)
         Settings134(spell133.kind,ground,TravelUnit,ref accel,ref brake,ref top);
       if(!ground&&castAir&&!castReleased){
         if(skill==Skill.Arc){
           accel=0;
           if(slowBow134){top=Physics134.Aim(top,Wisp.BowAir);brake*=1-Wisp.BowAir;}
         }else if(skill==Skill.Burst){
           accel=0;
           if(slowAirAim133){top=Physics134.Aim(top,GrenadeAim134);brake=AirBrake134*Unit;}
         }
       }
       if(!ground&&(coast100||wallCoast135>0))brake=0;
       float input=run144;
       if(ground&&swing!=null&&!steadySword83)input=0;
       // Reversing retains the tuned turn acceleration. Releasing the
       // direction still takes the same immediate stop path in both modes.
       bool reversing146=!Native137&&(ground&&flight<=0||launchTail148)&&x*input<0&&
           swing==null&&skill==Skill.None&&spell133==null&&dashTime<=0&&!CastLock;
       if(airLock<=0)x=reversing146?Mathf.MoveTowards(x,input*top,accel*dt):
           Physics134.Horizontal(x,input,accel,brake,top,dt);
       long flags=States135()|(s.swimming?Data135.IsSwimming:0);
       if(!reversing146)x=InstantStop135(x,axis,ground,(flags&Data135.BlockInstantStop)==0,false,CastLock);
       if(s.onConveyor||s.inConveyorZone)x=rb.velocity.x;
       break;
     }
     case 490:
       // ChargeJump owns order 490. An active weapon has already updated
       // at 480. Its movement delta is applied once by DispatchMotion133.
       if(LiveLaunch142)AimMovement142(dt,ref x,ref y,ref ground,enteredAt490);
       else if(flight>0&&flightType==Skill.Launch){
         // UpdateJumping checks existing contact after the first step.
         // A sweep alone cannot see a floor already touching the body.
         if(flightTotal-flight>Data135.LaunchMinTime&&(ground||wallFace!=0)){
           ExitLaunch100();launchUsed=false;
         }else FlightTick(dt,ref x,ref y,ref ground);
         refresh=true;
       }
       break;
     case 430:
       // BeginAiming and UpdateAiming are separate updates. Only the latter
       // cancels on a new jump edge (+0x50d), refunding the actual prepayment.
       if(aimingBurst&&!openingAim&&jumpBuf>0){
         jumpBuf=0;
         if(cache144==Press144.Jump)cache144=Press144.None;
         StopSkill();refresh=true;break;
       }
       goto case 160;
     case 160:case 170:case 520:
       if(dashTime<=0&&swing==null){KitMotion(dt,ref x,ref y,ref ground);refresh=true;}
       break;
     case 180:{
       bool prev=glide;
       openedGlide134=gliding;glide=gliding&&y<=0;
       if(glide){
         glideAge=prev?glideAge+dt:0;glideExit=0;
         if(y>-6)drop=peakDown=0;
       }else if(prev)glideExit=.14f;
       break;
     }
     case 190:case 210:case 230:{
       if(slot==230){
         // Jump.UpdateCharacterState +db..149 and +239..248.
         if(!previousContact)runningWindow144=.2f;
         if(runningWindow144>0){runningWindow144-=dt;if(runningWindow144<0)runningJumps144=0;}
         if(ground&&x==0)runningJumps144=0;
       }
       if(slot==190){
         coyote=Motion133.JumpClock(activeJump,previousContact,coyote,dt);
         normal133=activeJump&&ground||Motion133.CanJump(activeJump,old.y,coyote,ceiling,false);
         wallJump=(jumpFlags&Data135.BlockWallJump)==0&&!ground&&wallGrace>0&&nearSide!=0&&wallLock<=0;
       }
       break;
     }
     case 200:
      if(clamber>0){
       SetFace(kickSide);
       x=kickSide*MaxSpeed*.65f*TravelUnit;y=clamber>.19f?9f*Unit:Mathf.Max(-4f,y-gravity*dt*2);
       if(clamber<.19f&&axis*kickSide<=0)x=0;
       glide=false;
      }
       break;
     case 240:{
      if(dashWall134>0){dashWall134-=dt;y=AfterWall134(y);}
      leapAge+=dt;
      break;
     }
     case 280:Friction134(dt,ground,ref x,ref y);break;
     case 340:
       if(dashTime>0||LiveLaunch142)break;
      if(Learned81(Wall81)&&!CastLock&&skill!=Skill.Flap&&flight<=0&&skill!=Skill.Smash&&skill!=Skill.Spike)Walls(ground,v,dt,ref x,ref y);
      else beltY97=0;
      if(!s.onGround&&wallFace!=0)ground=wasGround=false;
      if(ground||ceiling||wallFace!=0)impactMove=null;
      if(ceiling||wallFace!=0||clamber>0){dashAge=dashExit=0;dashBump=false;coyote=0;history133.Refresh();}
       refresh=wallFace!=0;
       break;
     case 380:
       if(Native137&&!ground&&leap&&dashTime<=0&&wallFace==0&&!ceiling)
         y=Motion133.Sustain(y,held,JumpUnit85,dt,ref sustain133,gravity);
       break;
     case 480:{
       // 190/210/230 maintain eligibility. JumpHandler enters through this
       // single combo dispatch, after this step's gravity and sustain updates.
       if(running144)turnClock144+=dt;
       // The grenade throw is not a combo move. Its restriction on
       // horizontal movement is separate from the jump providers.
       bool throwing=skill==Skill.Burst&&castReleased;
       if(resetLaunchOnContact166){
         resetLaunchOnContact166=false;
         launchUsed=false;
       }
       ResumeProvider166(ref x,ref y);
       var pick=Poll144(openingAim||throwing);
      if(pick==Press144.Jump&&ceiling){ceiling=false;pick=cache144=Press144.None;detach=.35f;wallExit=.17f;y=-2;}

      if(pick==Press144.Jump&&(normal133||wallJump||activeDouble&&Double91&&CanDouble134(doubleSpent?0:1,wallDouble134))&&(MovementAllowed135||openingAim||throwing)){
       cache144=Press144.None;
       if(swing!=null)linkAt=0;
       // JumpHandler (480) sets takeoff speed after grenade (430) has
       // entered aim. Do not re-enter aim and scale the new jump velocity.
       if(openingAim){
         // The first aim is still the slow horizontal profile even if the
         // jump began on the floor. Ending it in air consumes that first aim.
         if(!castAir)slowAirAim133=true;
         spentAirAim133=castAir=true;
         groundGrenade134=grenadeAtWall135=false;
       }
       // A pending projectile still belongs to the throw timeline.
       // OnDoubleJump may end the pose once the projectile is out.
       else if(!throwing||(!normal133&&!wallJump&&skillFired))StopSkill();
       SpellOnTakeoff159();flight=bounceClock=0;EndSword(false);hitTime=0;impactMove=null;
       if(dashTime>0||dashAge<0){
         x=Handoff144(x,raw144);InterruptDash135();
         dashAge=0;dashBump=false;
       }
       bool extra=!wallJump&&!normal133;
       bool third=extra&&usedDouble;
       if(extra){if(third){usedTriple=true;TripleShock(axis);}doubleSpent=true;}
       gravity=Gravity*JumpUnit85*tune138[Tune138.GravityScale];
       y=Native137?Motion133.Jump(extra,JumpUnit85,0)*tune138[extra?Tune138.AirJumpPower:Tune138.JumpPower]:
         JumpVelocity146(h,dt,extra,gravity);
       if(wallJump){
         history133.Refresh();
         bool lowRoof=Roof(hull.bounds);
         x=-nearSide*(lowRoof?Source62.RoofX:Source62.WallX)*TravelUnit;
         y=(lowRoof?Source62.RoofY:Source62.WallY)*JumpUnit85*tune138[Tune138.WallJumpPower];
         if(!Native137)y-=gravity*dt*.5f;
         // LockForDuration applies to the double jump only on input into the wall.
         if(axis*nearSide>0)wallDouble134=WallJumpLock134(wallDouble134,Source62.WallLock);
         if(Native137){
           airLock=wallLock=0;wallCoast135=axis==0?Data135.WallAirNoDecelerationDurationForNoInputWallJump:0;
         }else{
           airLock=.108f;wallLock=Source62.WallLock;wallCoast135=0;
         }
         doubleSpent=dashSpent=false;
         kickSide=-nearSide;wallAnim++;SetFace(kickSide);
       }
       // A buffered tap can already be up on the takeoff step.
       if(!Native137&&!held&&dt>.045f)
         y=Mathf.Max(-gravity*dt,y-Source62.ShortBrake*JumpUnit85*dt);
       if(!extra&&!wallJump)jumpSeq=(jumpSeq+1)%3;
       crouchJump=crouch&&!extra&&!wallJump;
       if(!extra){
         sustain133=crouchJump?0:y;
         if(!crouchJump&&!wallJump&&run144!=0){
           // PerformThirdRunningJump changes the release budget only.
           if(++runningJumps144==3){sustain133*=.5f;runningJumps144=0;}
         }
       }
       // SeinJump.PerformCrouchJump +0x68c..0x6de, solid floor path.
       if(crouchJump)x=(s.facingRight?3f:-3f)*TravelUnit;
       // A neutral double jump does not change CharacterAirNoDeceleration.
       if(!extra)coast100=crouchJump;
       jumped=extra?2:wallJump?3:1;leapAge=0;leap=true;
       // PerformJump clears the timer. UpdateCharacterState reads the
       // previous contact, even when the body is already moving upwards.
       coyote=Motion133.JumpClock(spell133==null||spell133.kind==Skill.Sentry,ground,0,dt);
       ground=wasGround=grip=crouch=ceiling=false;wallFace=0;
       wallGrace=wallExit=glideExit=dashExit=clamber=dashTime=jumpBuf=landing=turnTime=0;
       s.jumping=true;LeaveFloor();Cue(wallJump?(wallAnim%2==0?"oriWallJumpAwayA":"oriWallJump"):third?"oriTripleJump":extra?"oriDoubleJump":crouchJump?"oriSpinJump":"oriJump"+FootSurface(),extra?.38f:.32f);
      }
      if(pick==Press144.Dash&&Learned81(Hornet81)&&CanDash135(ground)){
       cache144=Press144.None;
       int direction144=wallFace!=0?-wallFace:DashDirection144(raw144,s.facingRight?1:-1);
       // TryPerformDash_2 refuses an existing contact before changing air
       // allowance, vertical speed or timeline. A later impact stops the dash.
       if(!HitDashWall144(direction144,x)){
         coyote=0;
         if(swing!=null)linkAt=0;
         coast100=dashCoast89=false;airLock=wallCoast135=0;
         StopSkill();CloseSpell133();flight=bounceClock=0;EndSword(false);hitTime=0;impactMove=null;
         dashInAir=!ground;dashSpent=AirDashSpent144(dashInAir,touchedGround144,airTime);
         dashFace=direction144;
         ReminderDone88("Dash","DOWN");
         dashBack144=Backward144(raw144,turnClock144,wallFace!=0);
         endingDash135=false;dashTime=DashStart144;dashAge=0;
         if(!Native137)BeginDash146();
         y=lastDashRoot144=0;
         s.jumping=leap=false;jumped=0;glide=ceiling=grip=crouch=dashBump=false;
         wallFace=0;wallGrace=clamber=turnTime=landing=dashExit=0;
         SetFace(DashFacing144);
         if(!StartShade82(h))Cue("oriDash_Play",.39f);
       }
      }
       bool wasDash144=dashTime>0;
       CommitSlot144(pick,ref x,ref y);
       ResolveWeapon144(pick,ground);
       if(wasDash144&&dashTime<=0)x=Handoff144(x,raw144);
       if(!CanQueue135())cache144=Press144.None;
      if(dashTime>0){
        var duration=endingDash135?DashEnd144:DashStart144;
        int faceDash=(int)dashFace;
        if(HitDashWall144(faceDash,x)){
          Cue("oriDashIntoWall_Play",.35f);dashTime=dashAge=0;x=0;y=0;endingDash135=false;dashWall134=Data135.DashStuckOnWallDuration;dashExit=Data135.hitWall;dashBump=true;
          int intent=WallIntent137(faceDash,v,ground,0);
          if(Learned81(Wall81)&&intent>0&&!s.touchingNonSlider){
            nearSide=wallFace=faceDash;grip=intent==2;dashExit=0;dashBump=false;wallGrace=.095f;dashSpent=doubleSpent=false;
            wallAge=0;SetFace(faceDash);
          }
        }else{
          // ScaleForwardMotionToEnemies is disabled on #19529. In this branch
          // TryPerformDash_2 leaves m_predictedTravelDistance zero and scale one.
          float next=Math.Min(duration,dashAge+dt);
          if(duration-next<.0001f)next=duration; // MoonTimeline.IsStoppingThisFrame
          localX144=x;restoreLocal144=true;finished144=false;
          if(Native137)x+=Drive144(dt,next);
          else{x=TravelDash146(next,duration,dt);y=0;}
          dashAge=next;dashTime=duration-next;
          if(dashTime<=0){
            if(!endingDash135){
              SelectEnd144(raw144);
              if(!Native137)endSpan146=DashSpan146(true);
              endingDash135=true;dashAge=0;dashTime=DashEnd144;
            }else{
              localX144=Handoff144(localX144,raw144);finished144=true;
              endingDash135=false;dashAge=-1;dashExit=0;
            }
          }
        }
        glide=false;
      }

       SwordTick(dt,ground);
       TickSpell133(dt,ref x,ref y,ground);
       if(swing!=null)AttackStep(dt,ref x,ref y,ref ground);
       else if((LiveLaunch142||flight>0&&flightType==Skill.Launch)&&skill==Skill.Smash)
         TickMelee142(dt,ref x,ref y,ref ground);
       else if(dashTime<=0&&flight<=0&&skill!=Skill.Heal&&skill!=Skill.Arc&&skill!=Skill.Burst&&skill!=Skill.None)
         KitMotion(dt,ref x,ref y,ref ground);
       bool comboAim=LiveLaunch142;
       IdleCharge144();
       enteredAt490=!comboAim&&LiveLaunch142;
       refresh=true;
       break;
     }
     }
     if(refresh)cycle.Refresh(Active134());
   }
   meleeStep160=HasMelee142?dt:0;
   DispatchMotion133(dt,ref x,ref y,ref ground,castingAtJump);
   if(!Usable(h))return;
   Lower(ground&&(swing==low||(crouch&&swing==null)||landing>.15f&&hardLand));
   if(!ground){s.willHardLand=false;h.ResetHardLandingTimer();}
   if(!ground||dashTime>0||dashAge<0)y-=Physics2D.gravity.y*rb.gravityScale*dt;
   combinedHammer161=HorizontalHammer133&&rootSpeed!=0;
   combinedX161=x;
   rb.velocity=new Vector2(x,y);
 }
 string DashKey135{get{
   if(dashBack144){
     if(endingDash135)return dashInAir?"AirDashBackwardsEnd":"DashBackwardsEnd";
     return dashInAir?"AirDashBackwardsStart":"DashBackwardsStart";
   }
   if(endingDash135)return dashInAir?"AirDashForwardEnd":"DashForwardEnd";
   return dashInAir?"AirDashForwardStart":"DashForwardStart";
 }}
 int runningJumps144;
 float runningWindow144;
 float wallCoast135;
}
}
