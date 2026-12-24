using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 sealed class Slam {
   public readonly string body,weapon,tail;
   public readonly float start,end,length,queue,link,power;
   public Slam(string name,int frames,int from,int to,int early,int next,float value,string resolve,string weaponName=null){
    body="Hammer"+name;weapon=weaponName==null?body:"Hammer"+weaponName;tail=resolve==null?null:"Hammer"+resolve;
    start=from/60f;end=to/60f;length=frames/60f;queue=early/60f;link=next/60f;power=value;
   }
 }
 // EnableColliders / AllowInputQueueing / AllowCancelByAttack on the 60 Hz timelines.
 static readonly Slam[] groundSmash={
  new Slam("GroundAttackA",44,11,22,14,39,Wisp.HammerA,"GroundResolveA"),
  new Slam("GroundAttackB",59,23,36,21,44,Wisp.HammerB,"GroundResolveB"),
  new Slam("GroundAttackC",40,34,45,38,45,Wisp.HammerC,"GroundResolveC")};
 static readonly Slam[] airSmash={
  new Slam("AirAttackA",59,28,39,32,51,Wisp.HammerAirA,"AirAttackResolveA"),
  new Slam("AirAttackB",49,17,31,21,41,Wisp.HammerAirB,"AirAttackResolveB"),
  new Slam("AirAttackC",49,22,36,38,46,Wisp.HammerAirC,"AirAttackResolveC")};
 static readonly Slam groundHammerUp=new Slam("UpperCutAttack",60,32,48,26,53,Wisp.HammerUp,"UpperCutResolve"),
  skyHammerUp=new Slam("AirUpperCut",51,30,40,30,45,Wisp.HammerAirUp,"AirUpperCutResolve"),
  lowHammer=new Slam("SlamAttack",44,35,44,28,44,Wisp.HammerSlam,"SlameResolve");
 Slam hammer;
 int hammerStep=-1,hammerDirection;
 bool hammerDown,hammerUp,hammerQueued,shortDrop;
 bool diving83;
 float prep,hammerClock,nextUpper,upperEntry;
 bool upperSpent,firstLift,groundBurst;
 bool liftedHammer;
 bool CanHammer(int v,bool air){
    return Time.time>=cool[(int)Skill.Smash]&&(!air||v<=0||Time.time>=nextUpper);
 }
 readonly HashSet<int> smashed=new HashSet<int>();
 void StartHammer(int step,int v,bool air){
   slamHit=hammerBraked=false;
   skill=Skill.Smash;castTime=hold=0;hammerClock=0;
   touchedSpike80=false;castAir=air;hammerStep=step;hammerDown=v<0;hammerUp=v>0;
   diving83=air&&hammerDown&&Plunge83;
   hammer=hammerUp?(air?skyHammerUp:groundHammerUp):hammerDown?lowHammer:(air?airSmash[step]:groundSmash[step]);
   PrepareHammerAudio();groundBurst=false;firstLift=false;liftedHammer=false;
   if(hammer==skyHammerUp){
     firstLift=!upperSpent;upperSpent=true;nextUpper=Time.time+Tuning.HammerUpWait;
   }
   prep=air?(step>0?.15f:0):step==0&&v==0?Wisp.Prepare:0;
   if(v<0&&air){
     shortDrop=Physics2D.Raycast(Center,Vector2.down,Wisp.ShortSlam*Size85,1<<8).collider!=null;
     prep=shortDrop?.20f:31/60f;
     lumina.Effect(4532,Center,sign,1f,-1000,shortDrop?.32f:.008f);
   }
   castReleased=skillFired=hammerQueued=false;gearFade=1;smashed.Clear();hammerTrail.Clear();
   SetFace(sign);wallFace=0;grip=glide=ceiling=leap=hero.cState.jumping=false;
 }
 void QueueHammer(){
   if(hammer==null||hammerStep==2||hammerDown&&castAir||!CanHammer(Vertical,!hero.cState.onGround))return;
   if(hammerClock>=hammer.queue-.065f){
     hammerQueued=true;hammerDirection=Vertical;
   }
 }
 void HammerTick(float dt,ref float x,ref float y,ref bool ground){
   SetFace(sign);
   if(hammerDown&&castAir){
    if(!castReleased&&ground){
     castReleased=true;castTime=0;castEnd=shortDrop?.53f:.58f;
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
     SetPose(shortDrop?"HammerAirSlamAttackShortv2":"HammerAirSlamAttack",castTime,false,shortDrop?"HammerAirSlamAttackShort":"HammerAirSlamAttack");
     x*=.65f;y=Mathf.Max(y,-1);return;
    }
    if(!hammerSwung){hammerSwung=true;Cue("oriHammerAttackStompFallingLoop",.34f,"cast");}
    SetPose("HammerAirSlamFallingLoop",castTime-prep,true,"HammerAirSlamFallingLoop",(castTime-prep)%.25f);
    hammerClock=castTime-prep;x=0;y=-Wisp.StompSpeed*Unit;
    if(diving83)shieldUntil=Mathf.Max(shieldUntil,Time.time+dt*2);
    if(ContactSlam(dt,ref y))return;
    lumina.Burst(Center,3,Tint(skill),3,.34f);return;
   }
   if(hammer==groundSmash[0]&&!castReleased){
    if(castTime<prep){SetPose("HammerGroundAttackStart",castTime,false,"HammerGroundAttackStart");x*=.7f;return;}
    // GroundAttackStart is a wind-up, independent of button release.
    castReleased=true;castTime=prep;
   }else if(castTime<prep){
    var key=hammerStep==1?"HammerAirAttackBStart":"HammerAirAttackCStart";
    SetPose(key,castTime,false,key);if(!ground)y=Mathf.Max(-3,y);return;
   }
   castReleased=true;hammerClock=castTime-prep;SwingAudio();castEnd=prep+hammer.length+.20f;
   if(!groundBurst&&(hammer==groundSmash[2]||hammer==lowHammer)&&hammerClock>=hammer.length-.027f){
     groundBurst=true;
     var p=Center+Forward*(hammer==lowHammer?3.1f:3.62f)*Size85;
     GroundImpact(p-Forward*.16f,false);
   }
   if(hammerQueued&&hammerStep!=2&&hammerClock>=hammer.link&&CanHammer(hammerDirection,!ground)){
     if(Horizontal!=0)sign=Horizontal;
     int next=!hammerUp&&!hammerDown&&hammerDirection==0&&hammerStep<2&&castAir==!ground?hammerStep+1:0;
     StartHammer(next,hammerDirection,!ground);return;
   }
   if(hammerClock>=hammer.length){
     if(hammer.tail==null||castTime>=castEnd||Horizontal!=0&&hammerClock>hammer.length+.10f){StopSkill();return;}
     bool last=hammer==skyHammerUp||hammer==airSmash[0];
     SetPose(hammer.tail,hammerClock-hammer.length,false,last?hammer.weapon:hammer.tail,last?hammer.length*(hammer==skyHammerUp?1.236f:1):-1);
     gearFade=Mathf.Clamp01((castEnd-castTime)*6);return;
   }
   float t=hammerClock;
   // AnimationPlayer 20070 + 19926 both fit 63-frame clips to the 51-frame window.
   float bodyClock=hammer==skyHammerUp?t*1.236f:t;
   float weaponClock=hammer==groundHammerUp?Mathf.Max(0,t-14/60f):bodyClock;
   SetPose(hammer.body,bodyClock,false,hammer.weapon,weaponClock);
   var shift=rig.RootAt(hammer.body,bodyClock)-rig.RootAt(hammer.body,Mathf.Max(0,bodyClock-dt*(hammer==skyHammerUp?1.236f:1)));
   rootSpeed=Mathf.Clamp(shift.z*Unit/dt,-14,18)*sign;
   rootSpeed=LimitStep71(rootSpeed,dt,ground?0:x*.86f,ref hammerBraked);
   x=(ground?0:x*.86f)+rootSpeed;
   if(!castAir&&!hammerDown&&!hammerUp){
     // Ground A/B/C have independent Y root curves. Feed the deltas to the
     // collider once, without accumulating extra lift from a jump, ledge or roof.
     if(!liftedHammer&&ground&&shift.y>.003f){
       liftedHammer=true;LeaveFloor();ground=wasGround=false;coyote=0;drop=peakDown=0;
     }
     if(liftedHammer&&!ground){
       float height=rig.RootAt(hammer.body,t).y-rig.RootAt(hammer.body,0).y;
       if(height>.002f||shift.y<-.002f){
         float vy=Mathf.Clamp(shift.y*Unit/dt,-27f,20f);
         y=vy>0?(Roof(hull.bounds)?0:GuardDrive86(Vector2.up*vy,new Vector2(x,0),dt).y):vy;
       }else liftedHammer=false;
     }
   }else if(hammer==skyHammerUp){
     // upwardSwipe 19478: no gravity during the swing, descending entry x0.3.
     // Keep the authored dip/rise on the rig. A second use does not reset fall.
     if(!ground&&firstLift){
       if(t<=dt+.001f)upperEntry=y<0?Mathf.Max(-3.2f,y*.30f):Mathf.Min(y,2.15f);
       if(t<hammer.end){
         float release=Mathf.Clamp01(t/hammer.start);
         y=Mathf.Lerp(upperEntry,-.38f,Mathf.SmoothStep(0,1,release));
         if(shift.y>0&&t>=hammer.start&&!Roof(hull.bounds))y+=Mathf.Min(1.65f,shift.y*Unit*.12f/dt);
         if(y>0&&Roof(hull.bounds))y=0;
       }else y=Mathf.Max(y,-.7f-(t-hammer.end)*35);
     }
   }else if(hammer==groundHammerUp&&t>.23f&&shift.y>.002f){
     if(ground)LeaveFloor();ground=wasGround=false;y=GuardDrive86(Vector2.up*Mathf.Min(16,shift.y*Unit/dt),new Vector2(x,0),dt).y;
   }else if(castAir&&!ground&&t<hammer.end){
     y=Mathf.Max(y,-3.8f);
     if(!hammerUp&&shift.y>.003f&&t>=hammer.start-.12f&&!Roof(hull.bounds))
       y=Mathf.Max(y,Mathf.Min(3.35f,shift.y*Unit*.46f/dt));
   }
   if(t<hammer.start||t>=hammer.end)return;
   var point=Center+Size85*(hammerUp?new Vector2(sign*.34f,2.7f):new Vector2(sign*2.45f,hammerDown?-.38f:.22f));
   bool heavy=hammer==groundSmash[2]||hammerDown;
   if(!skillFired){
     if(hammerStep==2)cool[(int)Skill.Smash]=Time.time+(hammer.length-t)+Tuning.HammerGap;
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
