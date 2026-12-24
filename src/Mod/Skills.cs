using System;
using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 static readonly string[] bowAngles={"Minus90","Minus45","0","Plus45","Plus90"};
 static readonly string[] starAngles={"Neg90","Neg45","","45","90"};
 float flyTime;
 bool rapidBow,rapidStarted;
 float rapidNext;
 int AngleIndex{get{return Mathf.Clamp(2+Mathf.RoundToInt(Mathf.Asin(Mathf.Clamp(aim.y,-1,1))*Mathf.Rad2Deg/45f),0,4);}}
 Vector2 Forward{get{return new Vector2(sign,0);}}
 bool RootedBlaze{get{return skill==Skill.Blaze&&!castReleased;}}
 // The four original movement modifiers act before acceleration and again
 // when assigning velocity. Do not consume aim axes or defer a dash.
 static bool PlantsFeet(Skill s){
   return s==Skill.Blaze||s==Skill.Burst||s==Skill.Sentry||s==Skill.Heal||s==Skill.Flap;
 }
 bool CastLock{get{
   return RootedBlaze||skill==Skill.Burst&&!castReleased||skill==Skill.Heal||
          skill==Skill.Sentry&&!skillFired||skill==Skill.Flap&&!castAir;
 }}
 float healStrike;
 void UseSlot(int slot){
   Skill s=slots[slot];
   if(!CanUse81((int)s)||s==Skill.Heal&&DreamFocus89)return;
   if(s==Skill.Star&&starPlus&&CountSkill(s)>0){
     foreach(var star in shots)if(star.alive&&star.kind==Skill.Star&&!star.returning){
       if(star.stopStar){star.spinTarget=null;ReturnStar(star);}
       else{star.stopStar=true;star.v=Vector2.zero;}
     }
     return;
   }
   if(s==Skill.Burst&&ExplodeEarlier())return;
   // The target selection lock has already ended here. A bow tap on the
   // release frame must survive even if released before the next fixed step.
   bool bowBash96=s==Skill.Arc&&flight>0&&flightType==Skill.Bash;
   bool mobile86=bowBash96||InFlightCharge86(s);
   if(s==Skill.Edge||Time.time<cool[(int)s]||dashTime>.12f&&!PlantsFeet(s)&&!mobile86)return;
   if(flight>0){
     if(!mobile86)return;
     if(!bowBash96&&flightTotal-flight+.0001f<startAir86){earlySlot86=slot;return;}
   }
   if(s==Skill.Smash&&!CanHammer(Vertical,!hero.cState.onGround))return;
   if(s==Skill.Smash&&skill==s){QueueHammer();return;}
   if(s==Skill.Flash&&flash){CloseGlow();return;}
   if(s==Skill.Burst&&CountSkill(s)>=Wisp.MaxBombs)return;
   if(s==Skill.Star&&CountSkill(s)>=Wisp.MaxStars)return;
   if(s==Skill.Sentry&&CountSkill(s)>=Wisp.SentryLimit)return;
   if(s==Skill.Launch&&launchUsed&&!hero.cState.onGround)return;
   if(s==Skill.Heal&&(Joni83||!Training&&FullHealth||!hero.cState.onGround))return;
   bool overlap=Release100(s)&&(queued||swing!=null&&frame<swing.first);
   if(skill!=Skill.None&&!MayUseSword()||swing!=null&&!overlap&&s!=Skill.Launch&&!mobile86&&!MayCancel)return;
   if(!CanSpend(SkillCost83(s))){Cue("oriChargeFlameNotEnoughEnergy_Play",.23f,null,.32f);LowMana95();return;}
   if(s==Skill.Launch){StartAim(s,null,slot);return;}
   StopSkill();if(!overlap)ClearCombat();landing=tailTime=turnTime=0;castAir=!hero.cState.onGround;
   if(mobile86){
     if(flight>0&&castAir){
       var velocity=bowBash96&&flight==flightTotal?flightDir*(Wisp.BashSpeed*.845f*bashScale71*TravelUnit):rb.velocity;
       // SeinBowAttack.AirMovementMultiplier, sharedassets1 #19428, +212.
       airCarry86=Vector2.ClampMagnitude(velocity*(bowBash96?.25f:.45f),13f);
       airCarry86.y=Mathf.Clamp(airCarry86.y,-3.5f,6f);
       flight=0;airLock=0;rb.velocity=airCarry86;
     }
     flight=0;bounceClock=0;clamber=wallGrace=dashExit=0;ceiling=grip=false;
     dashBuf=jumpBuf=0;
   }
   castTime=hold=0;castReleased=skillFired=false;skill=s;skillSlot=slot;
   glory83=(s==Skill.Burst||s==Skill.Arc||s==Skill.Blaze&&blazePlus)&&Charm83(26);
   rapidBow=s==Skill.Arc&&Has(14);rapidStarted=false;
   rapidNext=.08f;
   aim=Opening93(s);sign=aim.x<0?-1:1;
   if(s==Skill.Smash||s==Skill.Flap||s==Skill.Heal||s==Skill.Blaze||s==Skill.Flash||s==Skill.Sentry){
    sign=Horizontal!=0?Horizontal:hero.cState.facingRight?1:-1;aim=Forward;
   }
   if(wallFace!=0)sign=-wallFace;
   SetFace(sign);glide=false;dashTime=dashAge=0;
   if(s==Skill.Smash){StartHammer(0,Vertical,castAir);return;}
   if(PlantsFeet(s)){
     bool keepWall=s==Skill.Burst&&wallFace!=0;
     dashExit=wallGrace=wallExit=clamber=airLock=bounceClock=glideExit=0;
     lipSide=nearSide=0;if(!keepWall){wallFace=0;grip=false;}
     ceiling=dashBump=false;jumpBuf=dashBuf=0;
     if(CastLock){leap=hero.cState.jumping=false;
       if(!castAir||s!=Skill.Burst&&s!=Skill.Blaze&&s!=Skill.Sentry)rb.velocity=Vector2.zero;
     }
   }
   PrepareAudio(s);
   if(s==Skill.Burst&&castAir)BeginRelease(Wisp.ThrowDelay,.40f);
   if(s==Skill.Heal){healStrike=-10;StartFocus83();}
   if(s==Skill.Star){BeginRelease(Wisp.StarDelay,castAir?.53f:.34f);}
   if(s==Skill.Flap)BeginRelease(20/60f,44/60f);
   if(s==Skill.Flash||s==Skill.Sentry)BeginRelease(17f/60f,castAir?.68f:.43f);
   if(s==Skill.Spike){flyTime=0;if(!castAir)LeaveFloor();leap=hero.cState.jumping=false;}
 }
 void BeginRelease(float fire,float length){
   if(skill==Skill.Burst)QuickGrenade93();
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
   if(flight>0){FlightTick(dt,ref x,ref y,ref ground);return;}
   if(skill==Skill.None||Aiming)return;
   castTime+=dt;
   if(skill==Skill.Smash){HammerTick(dt,ref x,ref y,ref ground);return;}
   bool down=Held(skillSlot);
   if(skill==Skill.Heal){
    if(!ground||!down||Joni83||!Training&&FullHealth&&castTime-healStrike>=rig.Duration("Heal")){StopSkill();return;}
    x=MoveFocus83();
    if(!healLoop&&castTime>=Wisp.HealStart){healLoop=true;Cue("meditateSpellLoop",.145f,"cast");}
    if(castTime+.00001f>=healNext&&(Training||!FullHealth)){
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
     if(skill!=Skill.Blaze){aim=Track93(dt);
       sign=aim.x<0?-1:1;if(wallFace!=0)sign=-wallFace;}
     if(rapidBow&&skill==Skill.Arc){
       // Glory gives every volley the fully charged projectile and cost.
       // Never substitute a cheaper arrow or fire an extra one on release.
       if(!down&&rapidStarted){
         BeginRelease(0,.14f);releasePower=0;skillFired=true;
       }else if(castTime+.00001f>=rapidNext||!down){
         releasePower=glory83?Wisp.SteadyDelay:0;
         if(!EmitSkill()){StopSkill();return;}
         rapidStarted=true;
         rapidNext+=Wisp.BowCooldown;
         hold=0;
         if(!down){BeginRelease(0,.20f);releasePower=glory83?Wisp.SteadyDelay:0;skillFired=true;}
       }
     }else ChargeAudio(oldHold,oldFace);
     if(skill==Skill.Arc&&!rapidBow&&(!down||castTime>9f))BeginRelease(Mathf.Max(0,.08f-hold),castAir?.27f:.35f);
     if(skill==Skill.Burst&&(!ground||!down||castTime>8)){
       if(!ground){hold=0;castAir=true;}
       BeginRelease(Wisp.ThrowDelay,castAir?.4f:.32f);
     }
     if(skill==Skill.Spike&&castTime>=(castAir?Tuning.SpearHold:Wisp.SpikeCharge))BeginRelease(0,Wisp.SpikeEnd+Wisp.SpikeImpact);
     if(skill==Skill.Blaze&&(!blazePlus||!down||hold>=FullBlaze)){
       if(glory83&&blazePlus&&CanSpend(Wisp.FullBlazeCost))hold=FullBlaze;
       bool full=blazePlus&&hold>=FullBlaze&&CanSpend(Wisp.FullBlazeCost);
       BeginRelease(full?0:17f/60f,(castAir?.68f:.43f)-(full?17f/60f:0));
     }
   }
   SetFace(sign);
   if(castReleased&&!skillFired&&castTime>=releaseAt){
      skillFired=true;if(!EmitSkill()){StopSkill();return;}
   }
   switch(skill){
    case Skill.Arc:
     BowPose();
     if(!castReleased){
       if(ground)x=Mathf.MoveTowards(x,0,72*dt);
       else {x=Mathf.Clamp(x,-3.3f,3.3f);y=Mathf.Max(y,-4f);}
     }else if(releasePower>=Wisp.SteadyDelay&&castTime<.11f)
       x+=GuardDrive86(Vector2.left*(aim.x*dt*38),new Vector2(x,y),dt).x;
     break;
    case Skill.Burst:
     BombPose();
     if(!castReleased)x=y=0;
     break;
    case Skill.Star:
     if(catching){SetPose("ChakramCatch",castTime);break;}
     // SeinChakramSpell links two BlendAnimations, each with five angles.
     float angle=Mathf.Asin(Mathf.Clamp(aim.y,-1,1))*Mathf.Rad2Deg/45f+2;
     int slot=Mathf.Clamp(Mathf.FloorToInt(angle),0,3);
     string throwName=castAir?"ChakramThrowAir":"ChakramThrow";
     SetPose(throwName+starAngles[slot],castTime);
     pose2=throwName+starAngles[slot+1];aimMix=angle-slot;
     if(!ground&&castTime<.1f)y=Mathf.Max(y,-2);break;
    case Skill.Spike:
     flyTime+=dt;
     if(!castReleased){
       if(castAir){
         x=Mathf.MoveTowards(x,0,60*dt);y=Mathf.Lerp(-.26f,-2.35f,Mathf.Pow(flyTime/Tuning.SpearHold,3f));
       }else if(flyTime<Wisp.SpikeBack){
         ground=false;wasGround=false;
         float t=flyTime/Wisp.SpikeBack;
         var step86=GuardDrive86(new Vector2(-sign*Tuning.SpearJump*.82f*(1-.75f*t),Tuning.SpearJump*(1-t)),Vector2.zero,dt);
         x=step86.x;y=step86.y;
       }
       else{x=0;y=0;}
       SetPose(!castAir&&flyTime<Wisp.SpikeBack?"SpiritSpearJump":"SpiritSpearAttack",castAir?flyTime*.82f:flyTime<Wisp.SpikeBack?flyTime:flyTime-Wisp.SpikeBack);
     }else{
       if(castTime<.115f){
         var kick86=GuardDrive86(new Vector2(-aim.x*5,castAir?Mathf.Min(0,-aim.y*3):-aim.y*3),Vector2.zero,dt);
         x=kick86.x;y=kick86.y;
       }
       SetPose(castTime<.16f?"SpiritSpearAttack":"SpiritSpearResolveToFall",castTime<.16f?.38f+castTime:castTime-.16f);
     }break;
    case Skill.Flap:
     SetPose(castAir?"LeafAir":"Leaf",castTime);
     if(ground)x=0;
     else if(y<0)y=castTime<castEnd?Wisp.FlapFall*y:Mathf.Max(Wisp.FlapExit,y);
     break;
    case Skill.Blaze:
    case Skill.Flash:
    case Skill.Sentry:
     if(!castReleased)SetPose("Glow",castTime,true);
     else {
       // Charged fire starts at the detonation key instead of replaying
       // the 17-frame anticipation after the charge has finished.
       float phase=skill==Skill.Blaze&&releaseAt==0?17f/60f:0;
       SetPose(castAir?"GlowQuickReleaseAir":"GlowQuickRelease",castTime+phase);
     }
     if(RootedBlaze){
       x=0;
       // Keep normal upward motion until the apex. Limit only the fall.
       y=ground?0:Mathf.Max(-2.5f,y);break;
     }
     if(Casting100&&swing==null){
       float from=Mathf.Max(0,castTime-dt);
       Root100(pose,from,castTime,ref y,ref ground,dt);
     }
     if(skill==Skill.Blaze&&castReleased&&releaseAt==0)break;
     if(!ground&&castTime<.30f)x=Mathf.MoveTowards(x,Mathf.Clamp(x,-5,5),50*dt);
     if(ground)x=Mathf.MoveTowards(x,0,dt*60);
     break;
   }
   Coast86(dt,ground,ref x,ref y);
   if(castReleased&&castTime>=castEnd)StopSkill();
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
   bool full=skill==Skill.Arc?rapidBow&&glory83||releasePower>=Wisp.SteadyDelay&&CanSpend(FullArrowCost89):skill==Skill.Blaze?blazePlus&&releasePower>=FullBlaze&&CanSpend(Wisp.FullBlazeCost):skill==Skill.Burst&&releasePower>=Wisp.BombCharge;
   float cost=full&&skill==Skill.Arc?FullArrowCost89:full&&skill==Skill.Blaze?Wisp.FullBlazeCost:SkillCost83(skill);
   if(!Spend(cost))return false;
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
     float speed=full?Wisp.ChargedSpeed:rapidBow||releasePower<=PullEnd?
       Wisp.ArrowMin+ArrowVariation(Source62.SpeedDeviation):
       Mathf.Lerp(Wisp.ArrowMin,Wisp.ArrowMax,(releasePower-PullEnd)/(Source62.AimSeconds+Source62.AimCriticalSeconds));
     var v=speed*Unit;
     if(assist94&&Live93(lock93)&&ClearLine(origin,lock93.bounds.center,lock93)){
       var velocity=Arrow93((Vector2)lock93.bounds.center-origin,v);
       if(velocity.sqrMagnitude>0){aim=velocity.normalized;v=velocity.magnitude;}
     }
     ReminderDone88("Fireball","DOWN");FireBow(origin,aim,v,full);
     // ReleaseArrow resets m_currentAutoTarget after all additional arrows.
     lock93=null;wait=Wisp.BowCooldown;break;
   case Skill.Spike:
     var spear=NewShot(skill,origin,Vector2.ClampMagnitude(SpikeVector93(),Wisp.SpikeRange*Unit)/Wisp.SpikeFlight,Wisp.Spike,Wisp.SpikeFlight);
     spear.explosive=spearPlus;Shake(.19f,.17f);Pad(0);Pulse(origin,1.76f,.19f,skill,12);spear.radius=.46f*Size85;wait=Wisp.SpikeSettle;break;
   case Skill.Star:
     var star=NewShot(skill,origin,aim*Wisp.StarSpeed*Unit,Wisp.Star1,3.3f);star.slot=skillSlot;star.radius=.51f*Size85;wait=Wisp.StarCooldown;break;
   case Skill.Burst:
     var bomb=NewShot(skill,origin,BombVelocity(releasePower),full?Wisp.ChargedBurst:Wisp.Burst,4f);
     bomb.fractures=Has(46);bomb.gravity=Wisp.BombGravity*Unit;bomb.charged=full;bomb.radius=.34f*Size85;wait=Wisp.BombCooldown;break;
   case Skill.Blaze:
     KickAt(origin,full?3:2,full?1.25f:1);Pad(full?2:1);
     float range=Wisp.BlazeRange*Unit*(full?1.5f:1);
     RangeBurst(full?6238:6637,origin,full?.46f:.77f,full?.64f:.68f,full?.50f:.43f);
     Pulse(origin,range,.55f,skill,45);
     int burned=Area(origin,range,full?Wisp.FullBlaze:Wisp.Blaze,skill,null);
     // The flame shock reaches the full radius without taking the gameplay clock.
     Shrine101();wait=full?1.35f:.65f;break;
   case Skill.Flash:
     KickAt(origin,.85f);Pad(0);flash=true;flashOn=Time.time;Pulse(origin,FlashReach,.43f,skill,22);
     openingHits.Clear();openingFlash=true;pulseAt=Time.time+Wisp.GlowRate;wait=Wisp.GlowLock;break;
   case Skill.Flap:Wind(origin,Forward);wait=.4f;break;
   case Skill.Sentry:
     int rank=CountSkill(Skill.Sentry);
     Vector2 at=origin+Size85*new Vector2(sign*(rank==0?1.22f:rank==1?-1.35f:.02f),rank==2?3.65f:2.51f);RaycastHit2D ceilingHit;blade.ClipToTerrain(origin,ref at,out ceilingHit);
     Shot turret=NewShot(skill,Vector2.Lerp(origin,at,.87f),Vector2.zero,0,Wisp.SentryLife);
     turret.offset=turret.p;turret.next=.08f;
     RangeBurst(2612,turret.p,.88f,.24f);
     Pulse(at,1.9f,.28f,skill,12);wait=Wisp.MultiDelay;break;
   }
   cool[(int)skill]=Time.time+wait;
   return true;
 }
 bool glory83;
 // Preserve the source Wisp constant. For the mod, a drawn arrow costs two taps.
 const float FullArrowCost89=2*Wisp.ArrowCost;
 float SkillCost83(Skill type){
   if(type==Skill.Arc&&Has(14)&&Charm83(26))return FullArrowCost89;
   return costs[(int)type];
 }
 Vector2 BombVelocity(float t){if(assist94&&skill==Skill.Burst&&Live93(lock93))return Grenade93((Vector2)lock93.bounds.center-Center);return aim*Mathf.Lerp(Wisp.AimLow,Wisp.AimHigh,glory83?1:t/Wisp.BombCharge)*Unit;}
}
}
