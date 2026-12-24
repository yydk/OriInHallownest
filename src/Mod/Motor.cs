using System;
using UnityEngine;
using Modding;
using GlobalEnums;

namespace OriHall {
public partial class Bridge {
 // Spatial conversions use the actor scale once. Native jump arcs stay in HK units.
 internal const float Size85=.90f;
 const float JumpUnit85=1.08f,Unit=JumpUnit85*Size85;
 const float DashUnit85=JumpUnit85*.79f;
 const float GroundAccel=Source62.GroundAccel, Brake=Source62.Brake, AirAccel=Source62.AirAccel, MaxSpeed=Source62.MaxSpeed;
 const float Gravity=Source62.Gravity, JumpHeight=Source62.JumpHeight, AirImpulse=Source62.DoubleStrength+.6f, ShortBrake=Source62.ShortBrake;
 const float Grace=Source62.Grace, Buffer=.105f;
 const float GroundDash=Source62.GroundDash, AirDash=Source62.AirDash;
 // Keep HK's native Sprintmaster + Dashmaster synergy. Scale only
 // player-directed movement, never jumps, auto-steps or knockback.
 float Stride83{get{
   if(!Charm83(37)||hero.RUN_SPEED<=0)return 1;
   return Mathf.Max(1,(Charm83(31)?hero.RUN_SPEED_CH_COMBO:hero.RUN_SPEED_CH)/hero.RUN_SPEED);
 }}
 float LaunchRange83{get{
   return Charm83(31)&&hero.RUN_SPEED>0?Mathf.Max(1,hero.RUN_SPEED_CH/hero.RUN_SPEED):1;
 }}
 float DashGap83{get{
   return .155f*(Charm83(31)&&hero.DASH_COOLDOWN>0?Mathf.Clamp01(hero.DASH_COOLDOWN_CH/hero.DASH_COOLDOWN):1);
 }}
 const float GlideFall=Source62.GlideFall, GlideBrake=Source62.Gravity*Source62.GlideGravity;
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
 void ResetMotor(){
   beltY97=0;
   StopShade82();
   if(leap&&hero!=null&&hero.cState!=null)hero.cState.jumping=false;
   launchCarry100=coast100=false;driveY100=0;dashCoast89=false;dashAge=0;leap=doubleSpent=dashSpent=glide=wasGround=false;
   grip=ceiling=crouch=crouchJump=hardLand=dashBump=false;GroundInput71(false);
   jumped=axis=wallFace=nearSide=kickSide=lipSide=0;
   airLock=jumpBuf=dashBuf=dashCD=dashTime=coyote=landing=turnTime=0;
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
  ResetMotor();ReleaseBoxes85();ready=false;hero=h;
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
  if(h==hero)RefreshBoxes85();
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
    // Leave the flag set for the last motion step through Physics2D. An
    // interrupted dash (jump, wall or skill) no longer carries immunity.
    if(shadeActive82&&dashTime<=0&&dashAge>=0)StopShade82();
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
   StopShade82();ResumeClock();broken=true;ready=enabledOri=false;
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
    bool wants=axis*side>=0&&detach<=0&&(axis==side||v>0||former!=0||dashAge<0||dashBump||hero.touchingWallL||hero.touchingWallR);
    if((mid||hi||lo)&&!grounded){nearSide=side;wallGrace=.095f;}
    if(!grounded&&!mid&&!hi&&former!=0&&wasGrip&&v>0&&axis*side>=0&&!Roof(b)&&y>0){
      clamber=.31f;kickSide=side;wallGrace=0;wallLock=.27f;leap=s.jumping=false;
    }else if((mid||hi||lo)&&wants&&(!grounded||v>0)&&(y<=.1f||v>0||former!=0)){
      wallFace=side;
    }
   }
   if(wallFace==0){
     if(former!=0)wallExit=.15f;
     grip=false;return;
   }
   wallAge=former==wallFace?wallAge+dt:0;
   wallExit=0;wallGrace=.095f;nearSide=wallFace;
   grip=true;dashAge=0;dashExit=0;dashBump=false;
   if(wasGrip!=grip)wallAge=0;
   SetFace(wallFace);
   doubleSpent=dashSpent=false;
   leap=s.jumping=false;glide=false;turnTime=0;
   x=.45f*wallFace;
   // Native vertical conveyors drive wallSliding / superDashOnWall only.
   // Climb relative to the surface. Never accumulate belt speed across ticks.
   var belt=surface?surface.GetComponent<ConveyorBelt>():null;
   if(belt&&belt.isActiveAndEnabled&&belt.vertical)beltY97=belt.speed;
   y=(!wasGrip||v==0)?0:y-previousBelt;
   y=beltY97+Mathf.MoveTowards(y,v*(v>0?Source62.ClimbUp:Source62.ClimbDown)*TravelUnit*1.18f*Stride83,Source62.ClimbAccel*TravelUnit*1.18f*dt*Stride83);
   if(grip&&v>0&&grounded&&y>0){if(beltY97==0)y=Mathf.Max(.8f,y);LeaveFloor();}
 }
 void Advance(HeroController h,Vector2 old,float dt){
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
   if(!Learned81(Feather81)||Time.time<glideLock)feather=false;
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
     drop=old.y>0?0:drop-old.y*dt;coyote=Mathf.Max(0,coyote-dt);
   }
   wasGround=ground;
   crouch=ground&&v<0&&dashTime<=0;
   float gravity=Gravity*JumpUnit85;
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
   if(driveY100>0&&y>0)y=Mathf.Max(0,y-driveY100);
   driveY100=0;
   GroundInput71(ground);
   if(axis!=0&&swing==null&&wallFace==0&&dashTime<=0&&airLock<=0)SetFace(axis);
   SwordTick(dt,ground);
   if(!ground&&airMotion!=null)gravity=airMotion.gravity*Unit;
   else if(!ground&&swing==upper)gravity=lumina.launch.gravity*Unit;
   if(Learned81(Wall81)&&!CastLock&&skill!=Skill.Flap&&flight<=0&&bounceClock<=0&&skill!=Skill.Smash)Walls(ground,v,dt,ref x,ref y);
   else beltY97=0;
   if(!s.onGround&&wallFace!=0)ground=wasGround=false;
   if(ground||ceiling||wallFace!=0)impactMove=null;
   if(ceiling||wallFace!=0||clamber>0){dashAge=dashExit=0;dashBump=false;}
   if(Learned81(Hornet81)&&dashBuf>0&&dashTime<=0&&dashCD<=0&&(!dashSpent||ground||wallFace!=0)){
    if(swing!=null)linkAt=0;
    launchCarry100=coast100=dashCoast89=false;airLock=0;
    StopSkill();flight=bounceClock=0;EndSword(false);hitTime=0;impactMove=null;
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
   if(jumpBuf>0&&(dashTime<=0||dashAge>.115f)&&(ground||coyote>0||wallJump||Double91&&!doubleSpent)&&MayCancel&&AllowSkillJump){
    StopSkill();flight=bounceClock=0;EndSword(false);hitTime=0;impactMove=null;
    if(dashTime>0||dashAge<0||dashExit>0){
      x=Mathf.Clamp(x,-MaxSpeed*TravelUnit,MaxSpeed*TravelUnit);
      if(axis==0)x=Mathf.Clamp(x,-8*TravelUnit,8*TravelUnit);
      dashAge=0;dashBump=false;
    }
    bool extra=!wallJump&&!ground&&coyote<=0;
    bool third=extra&&usedDouble;
    if(extra){if(third){usedTriple=true;TripleShock(axis);}doubleSpent=true;}
    gravity=Gravity*JumpUnit85;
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
    y=lift*JumpUnit85+gravity*dt*.5f;
    jumped=extra?2:wallJump?3:1;leapAge=0;leap=true;
    ground=wasGround=grip=crouch=ceiling=false;wallFace=0;
    wallGrace=wallExit=glideExit=dashExit=clamber=dashTime=jumpBuf=coyote=landing=turnTime=0;
    s.jumping=true;LeaveFloor();Cue(wallJump?(wallAnim%2==0?"oriWallJumpAwayA":"oriWallJump"):third?"oriTripleJump":extra?"oriDoubleJump":crouchJump?"oriSpinJump":"oriJump"+FootSurface(),extra?.38f:.32f);
   }
   jumpBuf=Mathf.Max(0,jumpBuf-dt);dashBuf=Mathf.Max(0,dashBuf-dt);
   leapAge+=dt;
   if(dashTime>0){
     float length=dashInAir?13f/60f:12f/60f;
     float v0=dashAge/length,v1=Mathf.Min(1,(dashAge+dt)/length);
     float dist=(dashInAir?AirDash:GroundDash)*DashUnit85*travelScale;
     var hb=hull.bounds;int faceDash=(int)dashFace;
     if((WallRay(hb,faceDash,hb.center.y)||WallRay(hb,faceDash,hb.min.y+.10f)||WallRay(hb,faceDash,hb.max.y-.13f))&&dashAge>.015f){
       Cue("oriDashIntoWall_Play",.35f);dashTime=dashAge=0;x=0;y=0;dashExit=.16f;dashBump=true;
       if(Learned81(Wall81)&&(!ground||v>0)&&axis*faceDash>=0&&!s.touchingNonSlider){
         nearSide=wallFace=faceDash;grip=true;dashExit=0;dashBump=false;wallGrace=.095f;dashSpent=doubleSpent=false;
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
    float top=(ground?MaxSpeed:Source62.AirSpeed)*TravelUnit*stride;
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
    if(airLock<=0)x=Mathf.MoveTowards(x,ground&&swing!=null&&!steadySword83?0:axis*top,accel*dt);
    if(s.onConveyor||s.inConveyorZone)x=rb.velocity.x;
    if(!ground){
     if(leap&&y<=0){s.jumping=false;leap=false;}
     if(leap&&!held&&leapAge>.045f)y=Mathf.Max(0,y-ShortBrake*JumpUnit85*dt);
     bool prev=glide;
     glide=feather&&y<=0&&swing==null&&skill==Skill.None&&flight<=0;
     if(glide){
       glideAge=prev?glideAge+dt:0;glideExit=0;
       y=Mathf.Max(-GlideFall*Unit,y-GlideBrake*Unit*dt);
       if(y>-6)drop=peakDown=0;
     }else{
       if(prev)glideExit=.14f;
       y=Mathf.Max(-38f,y-gravity*dt);
     }
    }else glide=false;
   }
   if(swing!=null&&Release100(skill))SwordCast100(dt,ref x,ref y,ref ground);
   else if(swing!=null)AttackStep(dt,ref x,ref y,ref ground);
   else if(dashTime<=0)KitMotion(dt,ref x,ref y,ref ground);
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
}
}
