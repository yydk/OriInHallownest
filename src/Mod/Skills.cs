using System;
using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 static readonly string[] bowAngles={"Minus90","Minus45","0","Plus45","Plus90"};
 static readonly string[] starAngles={"Neg90","Neg45","","45","90"};
 float flyTime,refundable144,flapElapsed144;
 bool flapActive144;
 bool prepaid144;
 float starRecovery144;
 bool spearCharging144;
 float spearChargeTime144,spearExitTime144;
 int spearStage144;
 // The spell can be Ready while the combo handler still owns its move.
 // CanBeInterruptedBy(MovementAbility) queries IsStatePerforming.
 bool spearReady159;
 bool SpearExit144(float dt,bool ground,ref float x,ref float y){
   // StateTime is reset on each ChangeState, even for the zero-duration shot.
   // The velocity curve uses the sum of the configured prior durations.
   if(castTime==0){
     spearStage144=3;spearExitTime144=0;
     Vector2 drift=GuardDrive86(new Vector2(Physics134.Spear(aimSpeed135.x,1),Physics134.Spear(aimSpeed135.y,1)),Vector2.zero,dt);
     x=drift.x;y=drift.y;return false;
   }
   spearExitTime144+=dt;
   float offset=spearStage144>=4?Data135.SpikeShootSpearDuration:0;
   if(spearStage144==5)offset+=Data135.SpikeImpactDuration;
   x=0;y=SourceCurves.At(MoveData133.SpearExit,(offset+spearExitTime144)/Data135.SpikeEndDuration)*Unit;
   if(spearStage144==5)return ground||spearExitTime144>Data135.SpikeEndDuration-Data135.SpikeImpactDuration-Data135.SpikeShootSpearDuration;
   if(spearExitTime144>(spearStage144==3?Data135.SpikeShootSpearDuration:Data135.SpikeImpactDuration)){
     spearExitTime144=0;spearStage144++;
   }
   return false;
 }
 // State entry and projectile creation are separate events. Never debit
 // twice. Leave HK's life-in-lieu-of-energy option on the actual throw.
 void PayOnEntry144(Skill s){
   float amount=SkillCost83(s),before=energy;
   if(s==Skill.Burst){
     cool[(int)s]=Time.time+Data135.BurstThrowCooldown;
     if(energy<amount*CostFactor&&!Training)return;
   }
   prepaid144=Spend(amount);
   if(s==Skill.Burst){
     refundable144=Training?0:Mathf.Max(0,before-energy);
   }
 }
 Vector2 spearGoal133;
 bool spentAirAim133,slowAirAim133;
 float SpikeBack133{get{return castAir?0:Wisp.SpikeBack;}}
 float SpikePhase133{get{return Mathf.Clamp01((castTime-SpikeBack133)/Wisp.SpikeCharge);}}
 void StartSpike133(){
   flyTime=0;leap=hero.cState.jumping=false;
   if(castAir)return;
   float angle=Tuning.SpearAngle*Mathf.Deg2Rad;
   var offset=new Vector2(-sign*Mathf.Cos(angle),Mathf.Sin(angle))*Tuning.SpearLength*Unit;
   Vector2 dest=Center+offset;RaycastHit2D hit;
   if(blade.ClipToTerrain(Center,ref dest,out hit)){
     float distance=Mathf.Max(0,Vector2.Distance(Center,dest)-2*Unit);
     dest=Center+offset.normalized*distance;
   }
   spearGoal133=dest;
   LeaveFloor();
 }
 bool rapidBow,rapidStarted,groundGrenade134;
 float rapidNext;
 int AngleIndex{get{return Mathf.Clamp(2+Mathf.RoundToInt(Mathf.Asin(Mathf.Clamp(aim.y,-1,1))*Mathf.Rad2Deg/45f),0,4);}}
 Vector2 Forward{get{return new Vector2(sign,0);}}
 // The four original movement modifiers act before acceleration and again
 // when assigning velocity. Do not consume aim axes or defer a dash.
 static bool PlantsFeet(Skill s){
   return s==Skill.Blaze||s==Skill.Burst||s==Skill.Sentry||s==Skill.Heal||s==Skill.Flap;
 }
 bool CastLock{get{
   return RootedBlaze||skill==Skill.Burst&&!castReleased||skill==Skill.Heal||
          spell133!=null&&spell133.kind==Skill.Sentry&&!spell133.fired||skill==Skill.Flap&&!castAir;
 }}
 float healStrike;
 void UseSlot(int slot,bool fromCombo=false){
   Skill s=slots[slot];
   if(!CanUse81((int)s)||s==Skill.Heal&&DreamFocus89)return;
   if(s==Skill.Star&&starPlus&&CountSkill(s)>0){
     // UseSlot receives the press edge. Preserve it until the next physics step.
     foreach(var star in shots)if(star.alive&&star.kind==Skill.Star&&!star.spun134){
       star.slot=slot;star.spinEdge134=true;
     }
     return;
   }
   if(s==Skill.Burst&&skill!=Skill.Burst&&ExplodeEarlier())return;
   if(s==Skill.Flap&&flapActive144)return;
   if(s==Skill.Edge||Time.time<cool[(int)s]||(States135()&Block135(s))!=0)return;
   if(s==Skill.Smash&&!CanHammer(Vertical,!hero.cState.onGround))return;
   if(s==Skill.Smash&&skill==s){
     // Interpret this edge when the combo provider runs. Jump/wall jump
     // may end the current move earlier in the very same fixed update.
     if(HammerGate135(Data135.Gate.Queue))QueueHammer();
     else if(HammerGate135(Data135.Gate.Movement))pendingMelee142=slot;
     return;
   }
   if(s==Skill.Flash&&flash){CloseGlow();return;}
   if(s==Skill.Burst&&CountSkill(s)>=Wisp.MaxBombs)return;
   if(s==Skill.Star&&CountSkill(s)>=Wisp.MaxStars)return;
   if(s==Skill.Sentry&&CountSkill(s)>=Wisp.SentryLimit)return;
   if(s==Skill.Launch&&launchUsed&&!hero.cState.onGround)return;
   if(s==Skill.Heal&&(Joni83||!Training&&FullHealth||!hero.cState.onGround))return;
   // The three spell controllers subscribe to root motion independently.
   // They never grant an attack or movement cancel to a different provider.
   if(Spell133(s)){
     if(spell133!=null&&(!spell133.fired||spell133.kind==s&&s==Skill.Blaze))return;
     if(!CanSpend(SkillCost83(s))){Cue("oriChargeFlameNotEnoughEnergy_Play",.23f,null,.32f);LowMana95();return;}
     OpenSpell133(s,slot);
     return;
   }
   if(s==Skill.Launch ? !CanAim142() : !AttackAllowed135)return;
   if(!CanSpend(SkillCost83(s))){Cue("oriChargeFlameNotEnoughEnergy_Play",.23f,null,.32f);LowMana95();return;}
   if(s==Skill.Launch){StartAim(s,null,slot,fromCombo);return;}
   Vector2 incoming=PlatformVelocity135();
   StopSkill();ClearCombat();landing=tailTime=turnTime=0;castAir=!hero.cState.onGround;
   InterruptDash135();flight=0;
   if(castAir&&(s==Skill.Arc||s==Skill.Spike||s==Skill.Burst)){
     aimSpeed135=incoming;rootSpeed=driveY100=0;rb.velocity=incoming;
   }
   castTime=hold=0;castReleased=skillFired=false;skill=s;skillSlot=slot;
   glory83=(s==Skill.Burst||s==Skill.Arc)&&Charm83(26);
   rapidBow=s==Skill.Arc&&Has(14);rapidStarted=false;
   rapidNext=BowDraw135;
   aim=Opening93(s);sign=aim.x<0?-1:1;
   if(s==Skill.Smash||s==Skill.Flap||s==Skill.Heal){
    sign=Horizontal!=0?Horizontal:hero.cState.facingRight?1:-1;aim=Forward;
   }
   if(wallFace!=0)sign=-wallFace;
   flapFromGlide134=s==Skill.Flap&&openedGlide134&&castAir&&rb.velocity.y>0;
   SetFace(sign);openedGlide134=glide=false;
   if(s==Skill.Smash){StartHammer(0,Vertical,castAir);return;}
   if(PlantsFeet(s)){
     bool keepWall=s==Skill.Burst&&wallFace!=0;grenadeAtWall135=keepWall;
     dashExit=wallGrace=wallExit=clamber=airLock=bounceClock=glideExit=0;
     lipSide=nearSide=0;if(!keepWall){wallFace=0;grip=false;}
     ceiling=dashBump=false;dashBuf=0;
     // Grenade and JumpHandler read the same press at different cycle slots.
     if(s!=Skill.Burst)jumpBuf=0;
     if(CastLock){leap=hero.cState.jumping=false;
       if(!castAir||s!=Skill.Burst&&s!=Skill.Arc&&s!=Skill.Spike)rb.velocity=Vector2.zero;
     }
   }
   if(s==Skill.Spike||s==Skill.Star||s==Skill.Burst)PayOnEntry144(s);
   PrepareAudio(s);
   if(s==Skill.Arc){
     slowBow134=castAir&&!spentBow134;
     if(slowBow134){
       var v=aimSpeed135;
       v.y=Physics134.Aim(v.y,Wisp.BowAir);rb.velocity=v;
     }
   }
   if(s==Skill.Burst){
     grenadeStrength134=glory83?Wisp.AimHigh:Wisp.AimLow;
     groundGrenade134=!castAir;
   }
   if(s==Skill.Burst&&castAir){
     if(!Held(slot))BeginRelease(Data135.BurstProjectileSpawnDelay,GrenadeEnd135);
     else {
       slowAirAim133=!spentAirAim133;
       if(slowAirAim133){
         aimSpeed135.y=Physics134.Aim(aimSpeed135.y,GrenadeAim134);rb.velocity=aimSpeed135;
       }
       spentAirAim133=true;
     }
   }
   if(s==Skill.Heal){healStrike=-10;StartFocus83();}
   if(s==Skill.Star){
     float delay=castAir?Data135.StarAirShotDelay:Data135.StarGroundShotDelay;
     BeginRelease(delay,delay+(castAir?Data135.StarAirPostShotDelay:Data135.StarGroundPostShotDelay));
     if(castAir){
       var velocity=rb.velocity;velocity.y=Mathf.Max(Data135.StarMinAirVerticalVelocity*Unit,velocity.y*Data135.StarAirY);
       rb.velocity=velocity;leap=hero.cState.jumping=false;
     }
   }
   if(s==Skill.Flap){
     // AnimationEnd releases the vertical speed. UpdateAttack exits separately.
     flapActive144=true;flapElapsed144=0;
     BeginRelease(20/60f,44/60f);
   }
   if(s==Skill.Spike){spearReady159=false;spearCharging144=castAir;spearChargeTime144=0;StartSpike133();}
 }
 void BeginRelease(float fire,float length){
   if(skill==Skill.Burst)QuickGrenade93();
   if(skill==Skill.Arc&&castAir)spentBow134=true;
   castTime=0;castEnd=length;releaseAt=fire;castReleased=true;releasePower=hold;skillFired=false;
   if(glory83&&skill==Skill.Burst)releasePower=Mathf.Max(releasePower,Wisp.BombCharge);
   if(glory83&&skill==Skill.Arc&&!rapidBow&&CanSpend(FullArrowCost89))
     releasePower=Mathf.Max(releasePower,Wisp.SteadyDelay);
   if(skill==Skill.Arc&&!rapidBow&&releasePower>=Wisp.SteadyDelay&&!CanSpend(FullArrowCost89)){
     // Keep the existing affordable shot. Do not show a charged release
     // when a normal arrow is all the current energy can pay for.
     releasePower=Wisp.SteadyDelay-.001f;
     if(CanSpend(Wisp.ArrowCost))Tip("蓄力能量不足，射出普通箭",2);
   }
 }
 void SetPose(string key,float time,bool loop=false,string item=null,float itemTime=-1){
   pose2=null;aimMix=0;pose=key;poseTime=Mathf.Max(0,time);poseLoop=loop;tool=item;toolIndex=skill==Skill.Smash?0:1;
   toolTime=itemTime<0?poseTime:itemTime;
 }
 void KitMotion(float dt,ref float x,ref float y,ref bool ground){
   if(flight>0){
     if(flightType==Skill.Launch&&skill==Skill.Smash)TickMelee142(dt,ref x,ref y,ref ground);
     FlightTick(dt,ref x,ref y,ref ground);return;
   }
   if(skill==Skill.None||Aiming)return;
   castTime+=dt;
   if(skill==Skill.Smash){HammerTick(dt,ref x,ref y,ref ground);return;}
   bool down=Held(skillSlot);
   if(skill==Skill.Heal){
    if(!ground||!down||Joni83||!Training&&FullHealth&&castTime-healStrike>=rig.Duration("Heal")){StopSkill();return;}
    x=MoveFocus83();
    if(!healLoop&&castTime>=Wisp.HealStart){healLoop=true;Cue("meditateSpellLoop",.145f,"cast");}
    if(FocusEvent134(dt)&&(Training||!FullHealth)){
      if(!Spend(Wisp.HealCost)){StopSkill();return;}
      CompleteFocus83();healStrike=castTime;Cue("meditateComplete",.43f);
      // MeditateSpell.HealAnimation and HealEndEffect fire together.
      RangeBurst(5636,Center,JumpUnit85,Source62.HealEffectLife);Pulse(Center,2.85f,.5f,skill,24);
    }
    float strikeTime=castTime-healStrike;
    if(crouch)SetPose(x!=0?"CrouchWalk":"Crouch",castTime,true);
    else if(strikeTime<rig.Duration("Heal"))SetPose("Heal",strikeTime);
    else if(castTime<Wisp.HealStart)SetPose("IdleToHeal",castTime);
    else SetPose("HealLoop",castTime-Wisp.HealStart,true);
    return;
   }
   if(!castReleased){
     float oldHold=hold;int oldFace=sign;
     if(down)hold+=skill==Skill.Arc?dt/BowTime:dt;
     if(down&&skill==Skill.Burst)grenadeStrength134=GrenadeStep134(grenadeStrength134,Wisp.AimLow,Wisp.AimHigh,Wisp.BombCharge,dt);
     {aim=Track93(dt);
       sign=aim.x<0?-1:1;if(wallFace!=0)sign=-wallFace;}
     if(skill==Skill.Arc){
       if(!rapidBow)ChargeAudio(oldHold,oldFace);
       float t=castTime/BowTime;
       if(t>=BowDraw135){
         float aimTime=t-BowDraw135;
         if(rapidBow){
           if(!down&&rapidStarted){
             // The preceding release has already paid and emitted its arrow.
             float recovery=t-(rapidNext-Data135.ArcRapidFireCooldown);
             BeginRelease(0,BowLoose135(false));skillFired=true;castTime=recovery;
           }else if((rapidStarted?t>rapidNext:t>=rapidNext)||!down){
             releasePower=glory83?Wisp.SteadyDelay:0;
             if(!EmitSkill()){StopSkill();return;}
             rapidStarted=true;
             rapidNext=t+Data135.ArcRapidFireCooldown;hold=0;
             if(!down){BeginRelease(0,BowLoose135(false));skillFired=true;}
           }
         }else if(!down||aimTime>Data135.ArcAimDuration+Data135.ArcAimDurationCritical){
           hold=aimTime;
           BeginRelease(0,BowLoose135((glory83||aimTime>=Wisp.SteadyDelay)&&CanSpend(FullArrowCost89)));
         }
       }
     }else ChargeAudio(oldHold,oldFace);
     if(skill==Skill.Burst&&(!down||!castAir&&!ground||castAir&&ground)){
       // Aiming time, launch speed and the grounded charge check are distinct.
       // An airborne release must not re-enter the quick-throw assist window.
       groundGrenade134=ground&&!castAir;
       castAir=!ground;
       BeginRelease(Data135.BurstProjectileSpawnDelay,GrenadeEnd135);
     }
     if(skill==Skill.Spike){
       if(!spearCharging144&&castTime>=Wisp.SpikeBack){spearCharging144=true;spearChargeTime144=0;}
       else if(spearCharging144)spearChargeTime144+=dt;
       if(spearChargeTime144>Wisp.SpikeCharge)BeginRelease(0,Wisp.SpikeEnd);
     }
   }
   SetFace(sign);
   if(castReleased&&!skillFired&&castTime>=releaseAt){
      if(skill==Skill.Star)starRecovery144=0;
      skillFired=true;if(!EmitSkill()){if(skill==Skill.Star)queued=false;StopSkill();return;}
   }
   switch(skill){
    case Skill.Arc:
     BowPose();
     if(!castReleased){
       if(ground)x=Mathf.MoveTowards(x,0,72*dt);
     }else if(releasePower>=Wisp.SteadyDelay&&castTime<.11f)
       x+=GuardDrive86(Vector2.left*(aim.x*dt*38),new Vector2(x,y),dt).x;
     break;
    case Skill.Burst:
     BombPose();
     if(!castReleased&&!castAir){
       x=Mathf.MoveTowards(x,0,GroundBrake134*Unit*dt);y=0;
     }
     break;
    case Skill.Star:
     if(catching){SetPose("ChakramCatch",castTime);break;}
     // SeinChakramSpell links two BlendAnimations, each with five angles.
     float angle=Mathf.Asin(Mathf.Clamp(aim.y,-1,1))*Mathf.Rad2Deg/45f+2;
     int slot=Mathf.Clamp(Mathf.FloorToInt(angle),0,3);
     string throwName=castAir?"ChakramThrowAir":"ChakramThrow";
     SetPose(throwName+starAngles[slot],castTime);
     pose2=throwName+starAngles[slot+1];aimMix=angle-slot;
     break;
    case Skill.Spike:
     flyTime+=dt;
     if(!castReleased){
       if(flyTime+.000001f>SpikeBack133){
         float phase=spearChargeTime144/Wisp.SpikeCharge;
         Vector2 drift=GuardDrive86(new Vector2(Physics134.Spear(aimSpeed135.x,phase),Physics134.Spear(aimSpeed135.y,phase)),Vector2.zero,dt);
         x=drift.x;y=drift.y;
       }else{
         ground=wasGround=false;
         Vector2 retreat=Vector2.ClampMagnitude((spearGoal133-Center)/(dt*Tuning.SpearJump),MoveData133.SpearLimit*Unit);
         aimSpeed135=GuardDrive86(retreat,Vector2.zero,dt);
         x=aimSpeed135.x;y=aimSpeed135.y;
       }
       SetPose(flyTime<SpikeBack133?"SpiritSpearJump":"SpiritSpearAttack",flyTime<SpikeBack133?flyTime:flyTime-SpikeBack133);
     }else{
       if(spearReady159){StopSkill();return;}
       if(SpearExit144(dt,ground,ref x,ref y)){spearReady159=true;return;}
       SetPose(castTime<.16f?"SpiritSpearAttack":"SpiritSpearResolveToFall",castTime<.16f?.38f+castTime:castTime-.16f);
     }break;
    case Skill.Flap:
     SetPose(castAir?"LeafAir":"Leaf",castTime);
     if(ground)x=0;
     else if(castTime>=castEnd&&!ceiling&&wallFace==0)y=Wisp.FlapExit*Unit;
     break;
   }
   if(skill==Skill.Star&&castReleased&&!catching){
     if(skillFired&&starRecovery144>=(ground?Data135.StarGroundPostShotDelay:Data135.StarAirPostShotDelay))StopSkill();
     else if(skillFired)starRecovery144+=dt;
   }else if(castReleased&&castTime>=castEnd&&skill!=Skill.Spike)StopSkill();
 }
 // Draw straight into the authored charging clip. The weapon, hands and
 // charge-light use one clock, including the fraction between physics ticks.
 const float PullEnd=13/60f;
 static float BowChargeTime(float t,bool air){
    return Mathf.Clamp01((t-PullEnd)/(Wisp.SteadyDelay-PullEnd))*(air?22f:26f)/60f;
 }
 void BowPose(float extra=0){
   float pitch=Mathf.Clamp(2+Mathf.Asin(Mathf.Clamp(aim.y,-1,1))*Mathf.Rad2Deg/45f,0,4);
   int lo=Mathf.Min(3,(int)pitch);
   string angle=bowAngles[castReleased?AngleIndex:lo],s=castAir?"BowBair":"BowB";
   if(castReleased){
     bool full=releasePower>=Wisp.SteadyDelay;
     if(castAir)SetPose(s+(full?"ChargeLooseToIdle":"LooseToIdle")+angle,castTime,false,s+(full?"ChargeLooseToIdle":"LooseToIdle0"));
     else SetPose(s+(full?(AngleIndex<2?"chargeLooseToIdle":"drawChargeLooseToIdle"):"looseToIdle")+angle,castTime,false,s+(full?"drawChargeLooseToIdle":"looseToIdle"));
   }else{
     float now=hold+extra;
     if(!rapidBow&&!CanSpend(FullArrowCost89))now=Mathf.Min(now,PullEnd-.001f);
     if(rapidBow){
       // Briefly release and recover the string at the same aim angle.
       float phase=rapidStarted?Mathf.Clamp01((castTime+extra-rapidNext+Wisp.BowCooldown)/Wisp.BowCooldown):1;
       now=PullEnd*(rapidStarted?Mathf.SmoothStep(.41f,.99f,Mathf.Clamp01(phase*2.4f)):Mathf.Clamp01(now/.105f));
     }
     string action=now<PullEnd?"Draw":"DrawToCharge";
     float t=now<PullEnd?now*15/13:BowChargeTime(now,castAir);
     if(!castAir)action="d"+action.Substring(1);
     SetPose(s+action+angle,t,false,s+action+(castAir?"0":""));
     pose2=s+action+bowAngles[lo+1];aimMix=pitch-lo;
   }
 }
 void BombPose(){
    string dir=aim.y>.52f?"Vertical":aim.y<-.48f?"Down":"Horizontal";
    if(!castReleased){
     string k="Grenade"+(wallFace!=0?"Wall":castAir?"Air":"")+"Charge"+dir;
     if(wallFace!=0)SetPose(k,hold,true);
     else SetPose(hold<.15f?k+"Into":k,hold<.15f?hold:hold-.15f,true);
    }else if(wallFace!=0)SetPose("GrenadeWallThrow"+(dir=="Vertical"?"Up":dir),castTime);
    else if(castAir)SetPose("GrenadeAirThrow"+dir,castTime);
    else if(castTime<.15f)SetPose((dir=="Vertical"?"Grenade":"grenade")+"Throw"+dir,castTime);
    else SetPose("grenadeThrow"+dir+"ToIdle",castTime-.15f);
 }
 bool EmitSkill(){
   bool full=skill==Skill.Arc?rapidBow&&glory83||releasePower>=Wisp.SteadyDelay&&CanSpend(FullArrowCost89):skill==Skill.Burst&&(glory83||groundGrenade134&&Mathf.Approximately(grenadeStrength134,Wisp.AimHigh));
   float cost=full&&skill==Skill.Arc?FullArrowCost89:SkillCost83(skill);
   if(!prepaid144&&!Spend(cost))return false;
   prepaid144=false;refundable144=0;
   var origin=Center;float wait=0;
   if(skill==Skill.Spike&&SpikeVector93().sqrMagnitude>0)aim=SpikeVector93().normalized;
   FireAudio(full);
   if(OriginalLight(skill)){
     if(skill==Skill.Spike)RangeBurst(3550,origin,.87f,.14f,.67f,Angle44(aim)-Turn90);
   }else lumina.Burst(origin+aim*.42f,9,Tint(skill),4,.26f);
   switch(skill){
   case Skill.Arc:
     // ExitDrawState samples once. HandleShootingAdditionalArrows reuses the
     // main arrow's speed, even when there is no central arrow. UpdateAimState
     // interpolates with AimDuration + AimDurationCritical on a longer hold.
     float speed=full?Wisp.ChargedSpeed:rapidBow||releasePower<=0?
       Wisp.ArrowMin+ArrowVariation(Source62.SpeedDeviation):
       DrawSpeed134(releasePower,Wisp.ArrowMin,Wisp.ArrowMax,Source62.AimSeconds,Source62.AimCriticalSeconds);
     var v=speed*Unit;
     if(assist94&&Live93(lock93)&&ClearLine(origin,lock93.bounds.center,lock93)){
       var velocity=Arrow93((Vector2)lock93.bounds.center-origin,v);
       if(velocity.sqrMagnitude>0){aim=velocity.normalized;v=velocity.magnitude;}
     }
     ReminderDone88("Fireball","DOWN");FireBow(origin,aim,v,full);
     // ReleaseArrow resets m_currentAutoTarget after all additional arrows.
     lock93=null;wait=0;break;
   case Skill.Spike:
     var spear=NewShot(skill,origin,Vector2.ClampMagnitude(SpikeVector93(),Wisp.SpikeRange*Unit)/Wisp.SpikeFlight,Wisp.Spike,Wisp.SpikeFlight);
     spear.explosive=spearPlus;Shake(.19f,.17f);Pad(0);Pulse(origin,1.76f,.19f,skill,12);spear.radius=.46f*Size85*tune138[Tune138.SpikeRadius];wait=Wisp.SpikeSettle;break;
   case Skill.Star:
     var star=NewShot(skill,origin,aim*Wisp.StarSpeed*Unit,Wisp.Star1,3.3f);star.slot=skillSlot;star.upgraded134=starPlus;star.radius=.51f*Size85*tune138[Tune138.StarRadius];wait=Data135.StarCoolDownTime;break;
   case Skill.Burst:
     var bomb=NewShot(skill,origin,BombVelocity(),full?Wisp.ChargedBurst:Wisp.Burst,4f);
     bomb.fractures=Has(46);bomb.gravity=Wisp.BombGravity*Unit;bomb.charged=full;bomb.radius=.34f*Size85;wait=Mathf.Max(0,cool[(int)skill]-Time.time);break;
   case Skill.Flap:
     Wind(origin,Forward);
     // LeafAttackCooldown is counted from EnterAttack, not deployment.
     wait=Mathf.Max(0,Data135.FlapLeafAttackCooldown-castTime);break;
   }
   cool[(int)skill]=Time.time+wait;
   return true;
 }
 bool glory83,spentBow134,slowBow134;
 const float GrenadeAim134=.25f,AirBrake134=20,GroundBrake134=45;
 void SpawnSentry133(Vector2 origin,int face){
   int rank=CountSkill(Skill.Sentry);
   Vector2 at=origin+Size85*new Vector2(face*(rank==0?1.22f:rank==1?-1.35f:.02f),rank==2?3.65f:2.51f);
   RaycastHit2D ceilingHit;blade.ClipToTerrain(origin,ref at,out ceilingHit);
   Shot turret=NewShot(Skill.Sentry,Vector2.Lerp(origin,at,.87f),Vector2.zero,0,Wisp.SentryLife);
   turret.offset=turret.p;turret.next=.08f;
   RangeBurst(2612,turret.p,.88f,.24f);
   Pulse(at,1.9f,.28f,Skill.Sentry,12);
 }
 // Preserve the source Wisp constant. For the mod, a drawn arrow costs two taps.
 const float FullArrowCost89=2*Wisp.ArrowCost;
 float SkillCost83(Skill type){
   if(type==Skill.Arc&&Has(14)&&Charm83(26))return FullArrowCost89;
   return costs[(int)type];
 }
 Vector2 BombVelocity(){if(assist94&&skill==Skill.Burst&&Live93(lock93))return Grenade93((Vector2)lock93.bounds.center-Center);return aim*(glory83?Wisp.AimHigh:Mathf.Max(Wisp.AimLow,grenadeStrength134))*Unit;}
}
}
