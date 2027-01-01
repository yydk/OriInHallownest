using System;
using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 sealed class Target {
   public HealthManager hp;
   public Collider2D col;
   public GameObject projectile;
   public Shot ball;
   public Return146 return146;
   public bool spring,requireBashBody,knight105,bee122;
   public Lamp71 lamp;
   public BounceShroom shroom;
   public bool Valid{get{
    if(ball!=null)return ball.alive&&ball.charged;
    if(lamp!=null)return lamp.Live;
    if(col==null||!col.enabled||!col.gameObject.activeInHierarchy)return false;
    if(return146!=Return146.None)return ReadyReturn146(return146,col,hp);
    if(bee122)return LiveBee122(col);
    if(shroom!=null)return shroom.active&&shroom.isActiveAndEnabled;
    if(projectile!=null)return VisibleShot71(projectile);
    return requireBashBody?BashBody105(hp,col,knight105):CombatActive80(hp);
   }}
   public Vector2 At{get{return ball!=null?ball.p:lamp!=null?lamp.At:(Vector2)col.bounds.center;}}
 }
 readonly Collider2D[] targets=new Collider2D[192];

 readonly List<Parry> deflected=new List<Parry>();
 sealed class Parry {public GameObject go; public float until;}
 // Store input separately. Floor and wall corrections expire on their own
 // timer and must not feed the corrected direction back into the next step.
 Vector2 uncorrectedAim161;
 Skill aimMode=Skill.None;
 Target aimTarget,bashHint;
 float bashNext,glideLock,scanNext,shieldUntil,flight,flightTotal;
 Vector2 flightDir,pullFrom,pullTo,jetStart;
 float pullTime,bounceClock;
 bool through135;
 float launchDelay135;
 float launchSlope135;
 int launchWall135;
 void PullPlan(Target t){
   pullFrom=pullTo=Center;pullTime=0;
   if(t==null)return;
   Vector2 delta=pullFrom-focus;
   Vector2 side=delta.sqrMagnitude<.01f?Vector2.up:delta.normalized;
   Vector2 edge=t.col!=null?t.col.ClosestPoint(pullFrom):focus;
   float dist=Vector2.Distance(edge,pullFrom);
   if(dist<=.44f)return;
   pullTo=edge+side*.43f;
   Vector2 dir=pullTo-pullFrom;
   float len=dir.magnitude;
   var cast=Physics2D.BoxCast(pullFrom,hull.bounds.size*.94f,0,dir.normalized,len+.03f,1<<8);
   if(cast.collider!=null&&!cast.collider.isTrigger)pullTo=pullFrom+dir.normalized*Mathf.Max(0,cast.distance-.048f);
   pullTime=Mathf.Clamp(Vector2.Distance(pullTo,pullFrom)/22f,.045f,.174f);
 }
 void PullStep(float elapsed){
   if(pullTime<=.001f)return;
   float t=Mathf.Clamp01(elapsed/pullTime);
   var pos=Vector2.Lerp(pullFrom,pullTo,1-(1-t)*(1-t)*(1-t));
   Vector2 diff=pos-Center;
   if(diff.sqrMagnitude>.000001f){
      var next=rb.position+diff;rb.position=next;
      hero.transform.position=new Vector3(next.x,next.y,hero.transform.position.z);
      Physics2D.SyncTransforms();
   }
   if(t>=1)pullTime=0;
 }
 bool launchUsed,launchStartedGround;
 Skill flightType;
 bool Aiming{get{return aimMode!=Skill.None;}}
 float AimLimit{get{return aimMode==Skill.Launch?Wisp.AimTime:2f;}}
 float gearFade=1;
 bool ClearLine(Vector2 a,Vector2 b,Collider2D c=null){
   var tmp=b;RaycastHit2D hit;
   return !blade.ClipToTerrain(a,ref tmp,out hit)||hit.collider==c||(tmp-b).sqrMagnitude<.015f;
 }
 Target FindBash(){
   Vector2 p=Center;float radius=Wisp.Range*Unit*tune138[Tune138.BashRange]*(Native137?1f:.85f);
   int n=Physics2D.OverlapCircleNonAlloc(p,radius,targets);
   bool pad=PadMode93;
   var best=new BashRank130(pad,0,float.MaxValue);Target choice=null;
   var mouse=pad?Vector2.zero:Pointer;bool screen=!pad&&Camera.main!=null;
   for(int i=0;i<n;i++){
     var c=targets[i];if(c==null||c.gameObject.layer==13||c.gameObject.layer==8||c.transform.IsChildOf(hero.transform))continue;
     var hp=c.GetComponentInParent<HealthManager>();
     var kind146=Kind146(Object70(c.name),c.gameObject.layer);
     if(kind146!=Return146.None){
       if(!ReadyReturn146(kind146,c,hp))continue;
       bool shell=kind146==Return146.Shell;
       if(shell&&!BashBody105(hp,c))continue;
       var center=(Vector2)c.bounds.center;
       float dist2=(center-p).sqrMagnitude;
       if(dist2>radius*radius||!ClearLine(p,c.ClosestPoint(p),c))continue;
       // Let a nearby throwable compete with the launcher on pad.
       float score146=screen?(ScreenPoint(c.bounds.center)-mouse).sqrMagnitude:dist2;
       if(score146>=best.LimitFor(pad,Body130))continue;
       best=new BashRank130(pad,Body130,score146);
       choice=new Target{hp=hp,col=c,return146=kind146};
       continue;
     }
     bool spring;GameObject hostile=HostileShot(c,hp,out spring);
     var shroom=c.GetComponent<BounceShroom>();
     if(shroom!=null&&(!shroom.active||!shroom.isActiveAndEnabled||hp!=null))shroom=null;
     bool tinyBee=hp==null&&LiveBee122(c);
     if(!tinyBee&&hostile==null&&shroom==null&&!BashBody105(hp,c))continue;
     var a=c.ClosestPoint(p);float d=Vector2.Distance(p,c.bounds.center);
     if(d>radius||!ClearLine(p,a,c))continue;
     // Use the same anchor for the range and the grab. Only LOS uses the edge.
     int kind=spring||shroom!=null?Lamp130:hostile!=null?Projectile130:Body130;
     float squared=pad?((Vector2)c.bounds.center-p).sqrMagnitude:screen?(ScreenPoint(c.bounds.center)-mouse).sqrMagnitude:d*d;
     if(squared>=best.LimitFor(pad,kind))continue;
     best=new BashRank130(pad,kind,squared);choice=new Target{bee122=tinyBee,requireBashBody=true,knight105=Knight105,hp=hostile==null?hp:null,projectile=hostile,col=c,spring=spring||shroom!=null,shroom=shroom};
   }
   for(int i=0;i<shots.Count;i++){
     Shot s=shots[i];if(!s.alive||s.kind!=Skill.Burst||!s.charged)continue;
     float d=Vector2.Distance(p,s.p);
     float score=screen?(ScreenPoint(s.p)-mouse).sqrMagnitude:d*d;
     if(d<=radius&&score<best.LimitFor(pad,Body130)&&ClearLine(p,s.p)){best=new BashRank130(pad,Body130,score);choice=new Target{ball=s};}
   }
   float lampLimit=best.LimitFor(pad,Lamp130);
   FindLamp71(p,radius,mouse,screen,ref lampLimit,ref choice);
   return choice;
 }
 void StartAim(Skill which,Target t,int index,bool fromCombo=false){
   CloseSpell133();
   coyote=0;
   InterruptDash135();
   // Preserve a running weapon only when the charge controller
   // entered aim independently of the combo handler.
   bool continuing=which==Skill.Launch&&!fromCombo&&HasMelee142;
   if(!continuing){StopSkill();ClearCombat();}
   pendingMelee142=-1;queued=false;dashAge=jumpBuf=dashBuf=clamber=0;
   aimButton142=index;
   launchStartedGround=hero.cState.onGround;flight=0;aimMode=which;aimTarget=t;
   launchWall135=wallFace;launchSlope135=0;
   if(which==Skill.Launch&&index<0){
     // The combo still exists. An unbound charge provider receives no
     // UpdateAiming, so neither damping nor a button release can run.
     aimMode=Skill.None;unboundAim166=true;launchUsed=true;
     aim=uncorrectedAim161=Vector2.up;
     OpenLiveAim142();return;
   }
   if(which==Skill.Launch&&launchStartedGround){
     var floor=Physics2D.Raycast(Center,Vector2.down,hull.bounds.extents.y+.1f,1<<8);
     if(floor.collider!=null)launchSlope135=-floor.normal.x;
   }
   focus=t==null?Center:t.At;
   if(t!=null&&Vector2.Distance(Center,focus)>Wisp.Range*Unit*tune138[Tune138.BashRange])focus=t.col!=null?t.col.ClosestPoint(Center):focus;
   if(which==Skill.Bash)GuardBash146(t);
   PullPlan(t);bounceClock=0;
   // OnEnterAiming starts at +Y. An expired combo press can release
   // before UpdateDirection, so preserve that default without a fresh axis.
   aim=LiveLaunch142&&fromCombo&&!Held(index)?Vector2.up:Vector2.zero;
   aim=GrabDirection130();
   if(LiveLaunch142){uncorrectedAim161=aim;OpenLiveAim142();}else FreezeClock();
   SetAimPose();
   if(which==Skill.Launch)StartAimPad();
   Cue(which==Skill.Bash?"oriBashStart_Play":"oriUpgradedBashStart_Play",.38f,"aim",0);
   Cue(which==Skill.Bash?"oriBashLoop_Play":"oriUpgradedBashLoop_Play",.16f,"aim",0);
 }
 static string DirectionName(Vector2 d,bool charge){
   float a=Mathf.Asin(Mathf.Clamp(d.y,-1,1))*Mathf.Rad2Deg;
   return a>67.5f?"Up":a>22.5f?(charge?"DiagonalUp":"UpDiagonal"):a< -67.5f?"Down":a< -22.5f?(charge?"DiagonalDown":"DownDiagonal"):"Horizontal";
 }
 void SetAimPose(){
   if(aimMode==Skill.Launch&&HasMelee142)return;
   pose=aimMode==Skill.Bash?"BashCharge"+DirectionName(aim,true):"ChargeJumpAim";
   sign=aim.x>=0?1:-1;poseTime=(Time.unscaledTime-uiSince)*.82f;poseLoop=true;
 }
 void UpdateAim(bool held){
   if(aimTarget!=null&&!aimTarget.Valid){CloseAim();StopSkill();return;}
   if(aimMode==Skill.Bash)PullStep(Time.unscaledTime-uiSince);
   if(LiveLaunch142)focus=Center;
   float elapsed=LiveLaunch142?aimAge142:Time.unscaledTime-uiSince;
   // BashAttackGame checks release only after the appearing timeline.
   // The UI clock continues while the world is paused. Charge jump
   // keeps using its own simulation clock and release rules.
   const float BashAppearance=.30f;
   bool appearing=aimMode==Skill.Bash&&elapsed<=BashAppearance+.0001f;
   bool charging=appearing||(aimMode==Skill.Bash?held:Held(aimButton142))&&elapsed<AimLimit;
   // UpdateAiming +0x2f4 exits to Jumping before UpdateDirection +0x35c.
   // Release uses the last direction, including when the input changes.
   if(LiveLaunch142){
     if(charging)uncorrectedAim161=GrabDirection130();
     aim=LaunchAim135(uncorrectedAim161,launchStartedGround,launchWall135,launchSlope135,elapsed);
   }else aim=GrabDirection130();
   SetAimPose();
   if(charging)return;
   var type=aimMode;var t=aimTarget;
   if(type==Skill.Bash){PullStep(1);ThrowPair146(t);}
   RangeBurst(type==Skill.Bash?2477:7136,Center+Vector2.up*.12f,ArrowSize44(type,elapsed),type==Skill.Bash?.25f:.15f,.64f,Angle44(aim)-Turn90);
   LeaveAim142(true);
   Cue(type==Skill.Bash?"oriBashEnd_Play":"oriUpgradedBashEnd_Play",.49f,null,.03f);
   shieldUntil=Mathf.Max(shieldUntil,Time.time+(type==Skill.Bash?Data135.BashInvincible:Data135.LaunchAttackOff));
   if(type==Skill.Bash){
     bashNext=Time.time+Wisp.BashWait;glideLock=Time.time+Wisp.GlideWait;
     if(t==null||!t.Valid)return;
     bashScale71=t.shroom!=null?1.32f:1f;
     if(t.return146!=Return146.None)ReturnBash146(t,-aim);
     else if(t.shroom!=null)t.shroom.BounceLarge(true);
     else if(t.bee122)PushBee122(t.col,-aim);
     else if(t.lamp!=null){/* Borrow the light without hitting a switch or breaking it. */}
     else if(t.ball!=null)BashBall134(t.ball,aim);
     else if(t.projectile!=null){if(!t.spring)Redirect(t.projectile,t.col,-aim);}
     else if(BashBody105(t.hp,t.col)){
       HitSkill(t.hp,Center,t.At,Has(32)?Val(32):1f,Skill.Bash,-aim);
       if(t.hp!=null&&t.hp.hp>0&&!Boss70(t.hp))Push(t.hp,-aim,Wisp.EnemyThrow*.38f*(Has(32)?Val(32,1):1),t.col);
     }
     bashHint=null;
     RangeBurst(2765,focus,.68f,.28f);
     Pulse(focus,2.8f,.28f,type,20);
   }else{
     // An immediate, downward collision is a launch impact in its own right.
     // Do not detach the controller or turn the requested direction upward.
     if(launchStartedGround&&hero.cState.onGround&&aim.y<0){
       Vector2 contact=new Vector2(Center.x,hull.bounds.min.y+.06f);
       flight=flightTotal=0;launchUsed=false;leap=hero.cState.jumping=false;
       rb.velocity=Vector2.zero;sign=aim.x<0?-1:1;SetFace(sign);
       float theta=Angle44(aim);
       RangeBurst(4991,Center-aim*.19f,.96f,.095f,.86f,theta,4.4f);
       RangeBurst(7424,Center,1.42f,.37f,1,theta);
       RangeBurst(3692,contact,.99f,.29f,1,theta);
       if(!lumina.MoonOn)BurstAt(contact,type,3.7f,.26f);
       
       LaunchImpact(contact);
       return;
     }
   }
   BeginFlight134(type);
 }
 static void BashBall134(Shot ball,Vector2 direction){
   ball.v=-direction*Wisp.AimHigh*Unit;ball.age=0;ball.travel=0;
   if(ball.path!=null)ball.path.Clear();
   ball.charged=false;ball.redirected=true;
 }
 // The air-limit event also reaches bow and melee. It is independent
 // of landing, the grenade's first aim, and the sword pogo contact.
 void RestoreAirLimits158(){
   ResetMovement100();
   history133.Refresh();
   spentBow134=false;
 }
 void BeginFlight134(Skill type){
   RestoreAirLimits158();
   // SeinChargeJump.Jump +0x407 raises the event before spending this launch.
   resetLaunchOnContact166=type==Skill.Launch&&LaunchContact166();
   if(type==Skill.Launch)launchUsed=true;
   through135=false;launchDelay135=0;
   leap=hero.cState.jumping=false;LeaveFloor();wasGround=false;glide=grip=ceiling=false;
   jumped=0;wallFace=0;wallGrace=landing=coyote=turnTime=0;detach=.17f;
   flightDir=aim.normalized;flightType=type;
   if(type==Skill.Bash){
     coast100=true;rb.velocity=BashInitial134();bashAge134=0;bashAxis134=flightDir;
   }else{
     // Jump writes the initial speed on release. The next simulation step
     // can refine it, but the provider may already be gone by then.
     bashAge134=Wisp.Friction;
     rootSpeed=driveY100=0;
     rb.velocity=LaunchInitial160();
   }
   flight=flightTotal=type==Skill.Bash?Wisp.Decel:Data135.LaunchJumpTime;
   jetStart=Center;KickAt(Center,type==Skill.Bash?1:2.05f);Pad(type==Skill.Bash?1:3);
   if(lumina.MoonOn){
     if(type==Skill.Launch){
        RangeBurst(7424,Center,1.44f,.41f,.96f,Angle44(flightDir));
        // AppendRanged owns the jet. No second stationary streak at the takeoff point.
      }
     else RangeBurst(2765,Center,.56f,.22f,.72f);
   }else BurstAt(Center,type,3.7f,.28f);
   if(!HasMelee142){sign=flightDir.x<0?-1:1;SetFace(sign);}
   Pulse(Center,1.85f,.26f,type,14);
 }
 bool Rebound(float travel,Vector2 velocity,float age,ref float x,ref float y,ref bool ground){
    if(age>Data135.LaunchAttackOff||through135&&launchDelay135>0)return false;
    Vector2 center=Center;
    int n=Physics2D.CircleCastNonAlloc(center,Wisp.LaunchRadius*.53f*Size85*tune138[Tune138.LaunchRadius],flightDir,sweepBuffer,travel+.07f);
    float best=float.MaxValue;HealthManager target=null;Vector2 point=center;
    for(int i=0;i<n;i++){
      var c=sweepBuffer[i].collider;
      if(c==null||sweepBuffer[i].distance>=best||c.gameObject.layer==13||c.gameObject.layer==22||c.gameObject.layer==8)continue;
      var hp=HitBody70(c);if(hp==null||hp.hp<1)continue;
      Vector2 to=(Vector2)c.bounds.center-center;
      var q=c.ClosestPoint(center);
      if(Vector2.Dot(flightDir,to)<-.06f||!ClearLine(center,q,c))continue;
      best=sweepBuffer[i].distance;point=q;target=hp;
    }
    if(target==null)return false;
    HitSkill(target,center,point,Wisp.LaunchDamage,Skill.Launch,flightDir);
    // TryAttacking +0x35: an initial upward contact goes through the target.
    if(Through135(age,velocity.y)){
      through135=true;launchDelay135=Data135.LaunchAttackDelay;
      flight=flightTotal=Data135.ThroughMotion;
      shieldUntil=Mathf.Max(shieldUntil,Time.time+Data135.LaunchAttackOff);
      var passthrough=JumpSpeed100(0);
      x=passthrough.x;y=passthrough.y;ground=wasGround=false;return true;
    }
    if(!HasMelee142)cache144=Press144.None;
    var bounce=LaunchBounce135(velocity.x);
    x=bounce.x;y=bounce.y;bounceClock=Data135.BounceMotion;flight=0;ground=wasGround=false;airLock=0;
    sign=x<0?-1:1;pose=null;leap=false;wallFace=0;detach=0;leapAge=0;jumped=4;
    shieldUntil=Mathf.Max(shieldUntil,Time.time+Data135.BounceInvincible);LaunchImpact(point);if(lumina.MoonOn)RangeBurst(7568,point,1.10f,.44f,1,Angle44(flightDir));
    else BurstAt(point,Skill.Launch,4.1f,.34f);
    return true;
 }
 void Push(HealthManager hp,Vector2 d,float speed,Collider2D bashBody=null){
   Push70(hp,d,speed*Unit,bashBody);
 }
 bool Deflects(GameObject source,int hazard){
   if(hazard!=1)return false;
   if(Time.time<shieldUntil)return true;
   if(source==null)return false;
   for(int i=0;i<deflected.Count;i++){
     var p=deflected[i];
     if(p.go!=null&&p.until>=Time.time&&(source==p.go||source.transform.IsChildOf(p.go.transform)))return true;
   }
   return false;
 }
 void Redirect(GameObject obj,Collider2D c,Vector2 dir,bool mirror=false){
   if(obj==null||c==null||!Missile70(Object70(obj.name)))return;
   for(int i=0;i<deflected.Count;i++)if(deflected[i].go==obj)return;
   var body=obj.GetComponent<Rigidbody2D>();
   Vector2 pos=c.bounds.center;
   float v=body!=null?body.velocity.magnitude:0;
   // Projectile.HandleMirrorStrike normalizes Damage.Force and applies the
   // shard multiplier to Speed. Scripted HK bullets may have no Rigidbody speed.
   float speed=mirror&&v>0?v*Val(44):Mathf.Clamp(v*Wisp.ThrowForce,22,63);
   var proj=NewShot(Skill.Bash,pos,dir.normalized*speed,Wisp.BaseDamage*Wisp.Reflect,2.4f);
   proj.mirror=mirror;
   proj.original=obj;proj.body=body;proj.radius=Mathf.Clamp(c.bounds.extents.magnitude*.68f,.18f,.64f);
   proj.offset=(Vector2)obj.transform.position-pos;
   string label=Object70(obj.name);
   if(body&&(Firebat86(label)||label=="Falling Barrel"||label=="Spore Bomb")){
     proj.transfer86=obj.GetComponent<Returned86>()??obj.AddComponent<Returned86>();
     proj.transfer86.Take(body,Firebat86(label),proj.v);
   }else if(body!=null)body.velocity=proj.v;
   deflected.Add(new Parry{go=obj,until=Time.time+2.5f});
   Pulse(pos,1.7f,.19f,Skill.Bash,9);
 }
 // Both normalized charge jump curves in prefab 22151 have identical keys.
 // Leaving the provider simply stops subsequent writes to the platform speed.
 void ExitLaunch100(){
   flight=0;if(!HasMelee142)pose=null;airLock=0;
   if(!HasMelee142)cache144=Press144.None;
 }
 // Compatibility uses the original short propulsion curve. Keep the
 // shared move clock for interruptions, melee, collision and presentation.
 const float CompatibilityDrive148=Wisp.LaunchRecovery+.07f;
 float TravelLaunch104(float t){
   float up=Mathf.SmoothStep(.57f,1.14f,Mathf.Clamp01(t/.16f));
   return Wisp.LaunchSpeed*LaunchRange83*tune138[Tune138.LaunchSpeed]*TravelUnit*up*
     SourceCurves.At(SourceCurves.LaunchSpeed,Mathf.InverseLerp(.22f,1,t));
 }
 Vector2 LaunchInitial160(){
   float speed=Native137
     ? Wisp.LaunchSpeed*TravelUnit*LaunchRange83*tune138[Tune138.LaunchSpeed]*SourceCurves.At(SourceCurves.LaunchSpeed,0)
     : TravelLaunch104(0);
   return flightDir*speed;
 }
 Vector2 JumpSpeed100(float age){
   float speed=Physics134.Launch(flightDir.y,Wisp.Boost,Wisp.LaunchSpeed)*TravelUnit*LaunchRange83*tune138[Tune138.LaunchSpeed];
   return flightDir*(speed*SourceCurves.At(SourceCurves.LaunchSpeed,age/Wisp.SurfTime));
 }
 static readonly float[] bashCurve134={0,250,-704.5877075f,-704.5877075f,.399999976f,-.59274423f,0,0};
 float bashAge134=Wisp.Friction;
 Vector2 bashAxis134;
 void Friction134(float dt,bool ground,ref float x,ref float y){
   if(ground)bashAge134=Wisp.Friction;
   if(bashAge134>=Wisp.Friction)return;
   bashAge134+=dt;
   float force=SourceCurves.At(bashCurve134,bashAge134);
   Vector2 dir=new Vector2(x,y).normalized;
   x=Physics134.Friction(x,bashAxis134.x,dir.x,force,dt);
   y=Physics134.Friction(y,bashAxis134.y,dir.y,force,dt);
 }
 Vector2 BashInitial134(){
   float speed=Wisp.BashSpeed*bashScale71*TravelUnit*tune138[Tune138.BashSpeed];
   return new Vector2(Physics134.Bash(flightDir.x,speed),Physics134.Bash(flightDir.y,speed));
 }
 void FlightTick(float dt,ref float x,ref float y,ref bool ground){
   float age=flightTotal-flight;
   bool launch=flightType==Skill.Launch;
   if(launch&&launchDelay135>0)launchDelay135-=dt;
   // Platform velocity can be replaced by Launch while a surviving
   // weapon's animation still contributes its own translation.
   float weaponX=launch&&HasMelee142?rootSpeed:0;
   Vector2 v=new Vector2(x-weaponX,y);
   if(launch&&!Native137){
     if(age<CompatibilityDrive148)v=flightDir*TravelLaunch104(age/CompatibilityDrive148);
   }else if(launch&&!through135&&age==0){
     // Jump sets base speed. UpdateJumping first evaluates the directional
     // boost on the following step, including when a weapon is still active.
     v=LaunchInitial160();
   }else if(launch&&age<Data135.LaunchSurfaceDashCurveDuration){
     float mix=Physics134.Recovery(age,Wisp.SurfTime,Wisp.LaunchEnd,Wisp.LaunchRecovery);
     v=Vector2.Lerp(JumpSpeed100(age),v,Mathf.Clamp01(mix));
   }
   // JumpOffTarget already assigned the launch vector. Keep the velocity
   // from this step's gravity and steering before the friction pass.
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
   x=v.x+weaponX;y=v.y;ground=false;wasGround=false;flight=Mathf.Max(0,flight-dt);
   FlightPose142(age);
   if(!lumina.MoonOn)lumina.Burst(Center-flightDir*.65f,3,Tint(flightType),3,.3f);
   
   // The final timeline step closes the input window even when dt takes
   // flight straight past zero. Never consume that buffer on the idle step.
   if(launch&&flight<.0001f)ExitLaunch100();
   else if(flight<=0){if(!HasMelee142)pose=null;airLock=0;}
 }
}
}
