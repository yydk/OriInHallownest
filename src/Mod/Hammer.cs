using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 sealed class Slam {
   public readonly string body,weapon,tail;
   public readonly float start,end,length,power;
   public Slam(string name,int frames,int from,int to,float value,string resolve,string weaponName=null){
    body="Hammer"+name;weapon=weaponName==null?body:"Hammer"+weaponName;tail=resolve==null?null:"Hammer"+resolve;
    start=from/60f;end=to/60f;length=frames/60f;power=value;
   }
 }
 // Damage sample ranges. Queueing and cancellation use the event stream.
 static readonly Slam[] groundSmash={
  new Slam("GroundAttackA",44,11,22,Wisp.HammerA,"GroundResolveA"),
  new Slam("GroundAttackB",59,23,36,Wisp.HammerB,"GroundResolveB"),
  new Slam("GroundAttackC",40,34,45,Wisp.HammerC,"GroundResolveC")};
 static readonly Slam[] airSmash={
  new Slam("AirAttackA",59,28,39,Wisp.HammerAirA,"AirAttackResolveA"),
  new Slam("AirAttackB",49,17,31,Wisp.HammerAirB,"AirAttackResolveB"),
  new Slam("AirAttackC",49,22,36,Wisp.HammerAirC,"AirAttackResolveC")};
 static readonly Slam groundHammerUp=new Slam("UpperCutAttack",60,32,48,Wisp.HammerUp,"UpperCutResolve"),
  skyHammerUp=new Slam("AirUpperCut",51,30,40,Wisp.HammerAirUp,"AirUpperCutResolve"),
  lowHammer=new Slam("SlamAttack",44,35,44,Wisp.HammerSlam,"SlameResolve");
 Slam hammer;
 int hammerStep=-1,hammerDirection;
 bool hammerDown,hammerUp,hammerQueued,shortDrop;
 bool diving83;
 float prep,hammerClock,fallStart134;
 bool groundBurst,slamCommitted158,hammerHitFloor166,hammerExited166;
 bool GroundSlam166{get{return skill==Skill.Smash&&hammerDown&&!castAir;}}
 // #19606 exits the attack into #19717 (hit) or #19768 (miss).
 // A damage effect can play without terrain. It cannot confirm a hit.
 bool HammerSurface166(Vector2 point){
   Vector2 surface;
   return FloorPoint(point,1.24f,2.52f,out surface);
 }
 // RaycastForDamageableOrGround. A close start goes straight to Land.
 // Use HK terrain and active hit receivers. Keep the swept contacts below
 // for actual physics, damage, parries and breakable surfaces.
 bool StompContact158(float reach){
   if(reach<=0)return false;
   var p=Center;
   int n=Physics2D.RaycastNonAlloc(p,Vector2.down,hammerSweep,reach);
   for(int i=0;i<n;i++){
     var c=hammerSweep[i].collider;
     if(c==null)continue;
     if(c.gameObject.layer==8){if(!c.isTrigger)return true;continue;}
     HealthManager hp;
     if(c.bounds.min.y<p.y&&EnemyBody(c,out hp)&&hp.hp>0&&!hp.isDead)return true;
   }
   return false;
 }
 bool CanHammer(int v,bool air){
    int step=skill==Skill.Smash&&!hammerUp&&!hammerDown&&v==0&&castAir==air&&hammerStep>=0&&hammerStep<2?hammerStep+1:0;
    return !OnCooldown135(HammerId135(air,v,step));
 }
 readonly HashSet<int> smashed=new HashSet<int>();
 // An airborne chain shares the weapon's gravity multiplier. The combo
 // handler clears ShouldModifyGravity on replacement and restores it on
 // ground contact. UpdateRootMotion still consumes X in that state.
 bool hammerGravityRamp161,airHammerUsed161;
 float weaponGravity161;
 void ResetHammerGravity161(){
   hammerGravityRamp161=airHammerUsed161=false;weaponGravity161=0;
 }
 float SimpleGravity161(float normal,float dt){
   if(!hammerGravityRamp161)return MoveData133.Air[8+hammerStep].gravity*Unit;
   // MeleeWeaponHammer.GravityMultiplierRange (0, .25), increase speed 2.
   weaponGravity161=Mathf.Lerp(weaponGravity161,.25f,2f*dt);
   return normal*weaponGravity161;
 }
 // MeleeComboMoveHammerSimple.ExitMove writes the use time on exit.
 // A visual tail is not an active move and must not refresh the stamp.
 void ExitHammer166(){
   if(skill!=Skill.Smash||hammerStep<0||hammerExited166)return;
   hammerExited166=true;
   if(hero==null||hero.cState==null||hero.cState.onGround)return;
   // ExitComboMove +106 and PerformComboMove +2a6 check contact on
   // exit, including weapons that started on the floor.
   airHammerUsed161=true;
   if(HorizontalHammer133&&!applyHammer133)history133.Exit(8+hammerStep);
 }
 void StartHammer(int step,int v,bool air){
   bool chained=HorizontalHammer133&&hammerStep>=0&&!airMotionEnd160&&air&&v==0&&step==hammerStep+1;
   ExitHammer166();
   // MeleeWeaponHammer resets the multiplier in OnEndCombo / OnBeginCombo.
   if(!chained)weaponGravity161=0;
   if(!air)ResetHammerGravity161();
   else if(v==0){
     // This is an airborne weapon lifetime, independent of the combo index.
     // A repeated first swing after its tail sees the same gravity state.
     hammerGravityRamp161=airHammerUsed161;
     airHammerUsed161=true;
   }else hammerGravityRamp161=false;
   ClearClash140();
   hammerExited166=false;slamHit=hammerBraked=false;
   BeginMeleeMotion160();
   skill=Skill.Smash;castTime=hold=0;hammerClock=0;
   touchedSpike80=false;castAir=air;hammerStep=step;hammerDown=v<0;hammerUp=v>0;
   diving83=air&&hammerDown&&Plunge83;
   hammer=hammerUp?(air?skyHammerUp:groundHammerUp):hammerDown?lowHammer:(air?airSmash[step]:groundSmash[step]);
   PrepareHammerAudio();groundBurst=hammerHitFloor166=false;cutShots100.Clear();
   applyHammer133=air&&v>=0;
   RegisterMove135(HammerId135(air,v,step),1f);
   prep=air?(step>0?.15f:0):step==0&&v==0?Data135.HammerPrep:0;
   if(v<0&&air){
     // MeleeComboMoveHammerStomp.EnterStartState clears both axes.
     rb.velocity=Vector2.zero;
     slamCommitted158=false;shortDrop=StompContact158(Wisp.ShortSlam*Unit);
     prep=shortDrop?Data135.SlamShortStart:Data135.SlamStart;
     lumina.Effect(4532,Center,sign,1f,-1000,shortDrop?.32f:.008f);
   }
   castReleased=skillFired=hammerQueued=false;gearFade=1;smashed.Clear();hammerTrail.Clear();
   SetFace(sign);wallFace=0;grip=glide=ceiling=leap=hero.cState.jumping=false;
 }
 void QueueHammer(){
   if(hammer==null||hammerStep==2||hammerDown&&castAir||!CanHammer(Vertical,!hero.cState.onGround))return;
   if(HammerGate135(Data135.Gate.Queue)){
     hammerQueued=true;hammerDirection=Vertical;
   }
 }
 // MeleeComboMoveHammerSimple.EnterMove resets m_desiredBlendValue.
 // UpdateBlend drives oriHammerAttackBlend (17736) to zero. The A/B
 // blend nodes at zero are the Idle clips, even with horizontal input.
 string HammerBody161(){
   if(hammer==airSmash[0])return "HammerAirAttackA_Idle";
   if(hammer==airSmash[1])return "HammerAirAttackB_Idle";
   return hammer.body;
 }
 bool GroundForward161{get{return skill==Skill.Smash&&!castAir&&!hammerUp&&!hammerDown;}}
 // The visual crossfade advances on the same animation update which
 // publishes the first delta. Both forward timelines use a 0.1 s fade.
 static float HammerWeight161(float elapsed,float dt){
   return Mathf.Clamp01((elapsed+dt)/.1f);
 }
 void HammerDrive160(Vector3 shift,float dt,bool ground,ref float x){
   int component=hammerUp?(castAir?19478:19223):hammerDown?19606:castAir?
       MoveData133.Air[8+hammerStep].id:hammerStep==0?19254:hammerStep==1?19531:19344;
   if(castAir||GroundForward161||GroundSlam166){
     float sampled=hammerClock+(prep>0?dt:0);
     shift=AirMeleeMotion160(shift,castReleased&&Data135.Reached144(sampled,hammer.length,true));
     if(airMotionEnd160){if(HorizontalHammer133)ExitHammer166();return;}
   }
   rootSpeed=shift.z*Data135.RootHorizontal(component)*Unit/dt*sign;
   rootSpeed=LimitStep71(rootSpeed,dt,ground?0:x,ref hammerBraked);
   x=(ground?0:x)+rootSpeed;
   SampleMotion133(shift,hammerGravityRamp161?0:Data135.RootVertical(component));
 }
 void HammerTick(float dt,ref float x,ref float y,ref bool ground){
   SetFace(sign);
   if(hammerDown&&castAir){
    if(!castReleased&&ground){
     castReleased=true;castTime=0;castEnd=shortDrop?Data135.SlamShortLand:Data135.SlamLand;
     // Cover the landing animation and the first 0.4s of free movement.
     // Deflects still allows spike, acid and void hazard handling.
     if(diving83)shieldUntil=Mathf.Max(shieldUntil,Time.time+castEnd+.4f);
     var at=Center+Vector2.down*.48f;
     Area(at,4.3f*Size85,Wisp.HammerSlam,Skill.Smash,smashed);
     ReleaseSound("cast");GroundImpact(at,true);
    }
    if(castReleased){
      if(slamHit){
        if(ground){StopSkill();return;}
        ReboundStep(dt,ref y);return;
      }
      SetPose(shortDrop?"HammerAirSlamLandShort":"HammerAirSlamLandBounce",castTime,false,shortDrop?"HammerAirSlamLandShort":"HammerAirSlamLandBounce");
      gearFade=Mathf.Clamp01((castEnd-castTime)*6);
      if(castTime>=castEnd)StopSkill();return;
    }
    if(castTime<prep){
     // UpdateStartState also clears the local velocity integrated this step.
     // Do not pin the transform or affect Land, rebound or a legal cancel.
     x=y=0;
     SetPose(shortDrop?"HammerAirSlamAttackShortv2":"HammerAirSlamAttack",castTime,false,shortDrop?"HammerAirSlamAttackShort":"HammerAirSlamAttack");
     return;
    }
    if(!slamCommitted158){
     // OnStartAnimationEnd +0xa4/+0x213 selects Land (3) or Fall (2).
     // Only EnterFallState +0xe9 raises the air-limit event. Use a
     // movement latch, independent of whether audio happens to be playing.
     slamCommitted158=true;fallStart134=Center.y;
     if(!shortDrop&&!StompContact158(rb.velocity.magnitude*Data135.SmashPredictionTime))
       RestoreAirLimits158();
     hammerSwung=true;Cue("oriHammerAttackStompFallingLoop",.34f,"cast");
    }
    if(Physics134.Fallen(fallStart134,Center.y)>40*Unit){StopSkill();return;}
    SetPose("HammerAirSlamFallingLoop",castTime-prep,true,"HammerAirSlamFallingLoop",(castTime-prep)%.25f);
    hammerClock=castTime-prep;x=0;y=Physics134.Stomp(Wisp.StompSpeed*Unit);
    if(diving83)shieldUntil=Mathf.Max(shieldUntil,Time.time+dt*2);
    if(ContactSlam(dt,ref y))return;
    lumina.Burst(Center,3,Tint(skill),3,.34f);return;
   }
   // EnterMove applies platform settings before starting either timeline.
   if(applyHammer133&&!ground){
     int id=hammerUp?11:8+hammerStep;
     MoveData133.Air[id].Apply(ref x,ref y,Unit,history133.Enter(id));applyHammer133=false;
   }
   if(prep>0&&!castReleased){
     if(!Data135.Reached144(castTime-dt,prep,true)){
       string start=!castAir?"HammerGroundAttackStart":hammerStep==1?"HammerAirAttackBStart":"HammerAirAttackCStart";
       SetPose(start,castTime,false,start);
       var delta=rig.RootAt(start,castTime)-rig.RootAt(start,Mathf.Max(0,castTime-dt));
       float weight=HammerWeight161(castTime,dt);
       if(Data135.Reached144(castTime,prep,true))weight*=1-Mathf.Clamp01(dt/.1f);
       HammerDrive160(delta*weight,dt,ground,ref x);
       return;
     }
     // Wind-up is independent of button release.
     castReleased=true;castTime=prep;
   }
   castReleased=true;hammerClock=castTime-prep;SwingAudio();castEnd=prep+hammer.length+.20f;
   float bodyClock=hammer==skyHammerUp?hammerClock*Data135.AirHammerUpperRate:hammerClock;
   if(!groundBurst&&(hammer==groundSmash[2]||hammer==lowHammer)&&hammerClock>=hammer.length-.027f){
     groundBurst=true;
     var p=Center+Forward*(hammer==lowHammer?3.1f:3.62f)*Size85;
     GroundImpact(p-Forward*.16f,false);
   }
   if(GroundSlam166&&Data135.Reached144(hammerClock,hammer.length,true)
      &&!Data135.Reached144(hammerClock-dt,hammer.length,true))
     hammerHitFloor166=HammerSurface166(Center+Forward*(3.1f*Size85-.16f));
   if(hammerQueued&&hammerStep!=2&&HammerGate135(Data135.Gate.Attack)&&CanHammer(hammerDirection,!ground)){
     if(Horizontal!=0)sign=Horizontal;
     int next=!hammerUp&&!hammerDown&&hammerDirection==0&&hammerStep<2&&castAir==!ground?hammerStep+1:0;
     StartHammer(next,hammerDirection,!ground);return;
   }
   if(hammerClock>=hammer.length){
     if(GroundSlam166){
       castEnd=hammer.length+(hammerHitFloor166?56:39)/60f;
       bool move=Horizontal!=0&&(hammerHitFloor166?HammerGate135(Data135.Gate.Analog):
          hammerClock-hammer.length>=12/60f&&hammerClock-hammer.length<21/60f);
       if(castTime>=castEnd||move){StopSkill();return;}
     }else if(hammer.tail==null||castTime>=castEnd||Horizontal!=0&&hammerClock>hammer.length+.10f){StopSkill();return;}
     // Drain published motion while the visual tail starts. A new
     // action resets the samples, so a cancelled weapon cannot push it.
     if((castAir||GroundForward161||GroundSlam166)&&!airMotionEnd160)HammerDrive160(Vector3.zero,dt,ground,ref x);
     bool last=hammer==skyHammerUp||hammer==airSmash[0];
     SetPose(hammer.tail,hammerClock-hammer.length,false,last?hammer.weapon:hammer.tail,last?hammer.length*(hammer==skyHammerUp?Data135.AirHammerUpperRate:1):-1);
     gearFade=Mathf.Clamp01((castEnd-castTime)*6);return;
   }
   float t=hammerClock;
   // AnimationPlayer 20070 + 19926 both fit 63-frame clips to the 51-frame window.
   float weaponClock=hammer==groundHammerUp?Mathf.Max(0,t-14/60f):bodyClock;
   string body=HammerBody161();
   SetPose(body,bodyClock,false,hammer.weapon,weaponClock);
   // A prepared strike follows a separate wind-up. Its first
   // animation interval starts at the transition, with the hit clock at 0.
   float sample=bodyClock+(prep>0?dt:0);
   var shift=rig.RootAt(body,sample)-rig.RootAt(body,Mathf.Max(0,sample-dt*(hammer==skyHammerUp?Data135.AirHammerUpperRate:1)));
   if(!hammerUp&&!hammerDown)shift*=HammerWeight161(sample,dt);
   HammerDrive160(shift,dt,ground,ref x);
   if(t<hammer.start||t>=hammer.end)return;
   var point=Center+Size85*(hammerUp?new Vector2(sign*.34f,2.7f):new Vector2(sign*2.45f,hammerDown?-.38f:.22f));
   bool heavy=hammer==groundSmash[2]||hammerDown;
   if(shots.Count>0&&Has(44))CutShots100(point,Vector2.zero,(heavy?4.25f:2.87f)*Size85*tune138[Tune138.HammerRange],true);
   if(!skillFired){
     OpenClash140(true,hammerUp,false,sign,hammerStep==1,1f);
     int fx=hammerUp?(castAir?4:3):hammerDown?9:castAir?5+hammerStep:hammerStep;
     lumina.SmashTrail(fx,Center,sign);
     Shake(heavy?.14f:.079f,.15f);
     if(!heavy&&!lumina.MoonOn)Pulse(point,2.15f,.25f,Skill.Smash,11);skillFired=true;
   }
   int n=Area(Center,2f*Size85,hammer.power,Skill.Smash,smashed);
   n+=Area(point,(heavy?4.25f:2.87f)*Size85,hammer.power,Skill.Smash,smashed);
   if(gearVisible&&(head-Center).sqrMagnitude<45)
      n+=Area(head,1.7f*Size85,hammer.power,Skill.Smash,smashed);
   if(n>0)shieldUntil=Mathf.Max(shieldUntil,Time.time+.2f);
 }
}
}
