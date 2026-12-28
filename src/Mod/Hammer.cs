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
 bool groundBurst;
 bool CanHammer(int v,bool air){
    int step=skill==Skill.Smash&&!hammerUp&&!hammerDown&&v==0&&castAir==air&&hammerStep>=0&&hammerStep<2?hammerStep+1:0;
    return !OnCooldown135(HammerId135(air,v,step));
 }
 readonly HashSet<int> smashed=new HashSet<int>();
 void StartHammer(int step,int v,bool air){
   ClearClash140();
   slamHit=hammerBraked=false;
   skill=Skill.Smash;castTime=hold=0;hammerClock=0;
   touchedSpike80=false;castAir=air;hammerStep=step;hammerDown=v<0;hammerUp=v>0;
   diving83=air&&hammerDown&&Plunge83;
   hammer=hammerUp?(air?skyHammerUp:groundHammerUp):hammerDown?lowHammer:(air?airSmash[step]:groundSmash[step]);
   PrepareHammerAudio();groundBurst=false;cutShots100.Clear();
   applyHammer133=air&&v>=0;
   RegisterMove135(HammerId135(air,v,step),1f);
   prep=air?(step>0?.15f:0):step==0&&v==0?Data135.HammerPrep:0;
   if(v<0&&air){
     // MeleeComboMoveHammerStomp.EnterStartState clears both axes.
     rb.velocity=Vector2.zero;
     shortDrop=Physics2D.Raycast(Center,Vector2.down,Wisp.ShortSlam*Unit,1<<8).collider!=null;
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
    if(!hammerSwung){fallStart134=Center.y;history133.Refresh();hammerSwung=true;Cue("oriHammerAttackStompFallingLoop",.34f,"cast");}
    if(Physics134.Fallen(fallStart134,Center.y)>40*Unit){StopSkill();return;}
    SetPose("HammerAirSlamFallingLoop",castTime-prep,true,"HammerAirSlamFallingLoop",(castTime-prep)%.25f);
    hammerClock=castTime-prep;x=0;y=Physics134.Stomp(Wisp.StompSpeed*Unit);
    if(diving83)shieldUntil=Mathf.Max(shieldUntil,Time.time+dt*2);
    if(ContactSlam(dt,ref y))return;
    lumina.Burst(Center,3,Tint(skill),3,.34f);return;
   }
   if(hammer==groundSmash[0]&&!castReleased){
    if(castTime<prep){SetPose("HammerGroundAttackStart",castTime,false,"HammerGroundAttackStart");return;}
    // GroundAttackStart is a wind-up, independent of button release.
    castReleased=true;castTime=prep;
   }else if(castTime<prep){
    var key=hammerStep==1?"HammerAirAttackBStart":"HammerAirAttackCStart";
    SetPose(key,castTime,false,key);return;
   }
   castReleased=true;hammerClock=castTime-prep;SwingAudio();castEnd=prep+hammer.length+.20f;
   float bodyClock=hammer==skyHammerUp?hammerClock*Data135.AirHammerUpperRate:hammerClock;
   if(!groundBurst&&(hammer==groundSmash[2]||hammer==lowHammer)&&hammerClock>=hammer.length-.027f){
     groundBurst=true;
     var p=Center+Forward*(hammer==lowHammer?3.1f:3.62f)*Size85;
     GroundImpact(p-Forward*.16f,false);
   }
   if(hammerQueued&&hammerStep!=2&&HammerGate135(Data135.Gate.Attack)&&CanHammer(hammerDirection,!ground)){
     if(Horizontal!=0)sign=Horizontal;
     int next=!hammerUp&&!hammerDown&&hammerDirection==0&&hammerStep<2&&castAir==!ground?hammerStep+1:0;
     StartHammer(next,hammerDirection,!ground);return;
   }
   if(hammerClock>=hammer.length){
     if(hammer.tail==null||castTime>=castEnd||Horizontal!=0&&hammerClock>hammer.length+.10f){StopSkill();return;}
     bool last=hammer==skyHammerUp||hammer==airSmash[0];
     SetPose(hammer.tail,hammerClock-hammer.length,false,last?hammer.weapon:hammer.tail,last?hammer.length*(hammer==skyHammerUp?Data135.AirHammerUpperRate:1):-1);
     gearFade=Mathf.Clamp01((castEnd-castTime)*6);return;
   }
   float t=hammerClock;
   // AnimationPlayer 20070 + 19926 both fit 63-frame clips to the 51-frame window.
   if(applyHammer133&&!ground){
     int id=hammerUp?11:8+hammerStep;
     MoveData133.Air[id].Apply(ref x,ref y,Unit,history133.Enter(id));applyHammer133=false;
   }
   float weaponClock=hammer==groundHammerUp?Mathf.Max(0,t-14/60f):bodyClock;
   SetPose(hammer.body,bodyClock,false,hammer.weapon,weaponClock);
   var shift=rig.RootAt(hammer.body,bodyClock)-rig.RootAt(hammer.body,Mathf.Max(0,bodyClock-dt*(hammer==skyHammerUp?Data135.AirHammerUpperRate:1)));
   int component=hammerUp?(castAir?19478:19223):hammerDown?19606:castAir?
       MoveData133.Air[8+hammerStep].id:hammerStep==0?19254:hammerStep==1?19531:19344;
   rootSpeed=shift.z*Data135.RootHorizontal(component)*Unit/dt*sign;
   rootSpeed=LimitStep71(rootSpeed,dt,ground?0:x,ref hammerBraked);
   x=(ground?0:x)+rootSpeed;
   SampleMotion133(shift,Data135.RootVertical(component));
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
