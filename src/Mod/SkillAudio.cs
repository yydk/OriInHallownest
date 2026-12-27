using UnityEngine;
namespace OriHall {
public partial class Bridge {
 bool soundedCharge,hammerSwung,hitSurface,healLoop;
 void PrepareAudio(Skill s){
   soundedCharge=healLoop=false;
   switch(s){
    case Skill.Arc:Cue("oriBowDraw",.32f,"cast");break;
    case Skill.Spike:
     if(!castAir)Cue("oriSpearJump",.29f);
     Cue("oriSpearCharge",.39f,"cast");break;
    case Skill.Burst:Cue("oriGrenadeAimStart_Play",.26f,"cast");break;
    case Skill.Blaze:Cue("blazeSpellChargeUp",.38f,"cast");break;
    case Skill.Heal:Cue("meditateSpellCharge",.33f,"cast");break;
   }
 }
 void ChargeAudio(float old,int oldFace){
   if(skill==Skill.Arc){
     if(old<.20f&&hold>=.20f)Cue("oriBowDraw.loop",.115f,"cast");
     if(!soundedCharge&&hold>=Wisp.SteadyDelay&&CanSpend(FullArrowCost89)){
       soundedCharge=true;Cue("oriBowDrawCharged",.28f);
     }
   }else if(skill==Skill.Burst){
     if(old<Wisp.QuickThrow&&hold>=Wisp.QuickThrow)Cue("oriGrenadeAimingLoop",.14f,"cast");
     if(oldFace!=sign&&hold>=Wisp.QuickThrow)Cue("oriGrenadeAimDirectionSwitch_Play",.17f,null,.15f);
   }
 }
 void CancelAudio(){
   if(skill==Skill.None)return;
   ReleaseSound("cast");
   if(!enabledOri||!ready||hero==null||!hero.gameObject.activeInHierarchy||hero.cState.dead||hero.cState.transitioning)return;
   if(skill==Skill.Heal)Cue(healLoop?"meditateSpellRelease":"meditateSpellChargeStop",.21f);
   if(skill==Skill.Burst&&!skillFired&&hold>Wisp.QuickThrow)Cue("oriGrenadeAimStop_Play",.17f);
 }
 void FireAudio(bool full,Skill provider=Skill.None){
   ReleaseSound("cast");
   switch(provider==Skill.None?skill:provider){
    case Skill.Arc:
     Cue(full?"oriBowLooseCharged":"oriBowLoose",full?.46f:.38f);
     Cue("oriBowArrowFly",.18f);break;
    case Skill.Spike:Cue("oriSpearRelease",.54f);break;
    case Skill.Star:Cue("oriWeaponChakramThrow",.4f);break;
    case Skill.Burst:Cue("oriGrenadeThrow_Play",.42f);break;
    case Skill.Blaze:Cue(full?"blaseSpellChargedExplode":"blazeSpellInitializeEffectOri",full?.58f:.43f);break;
    case Skill.Flash:Cue("quickGlowExplosionStart",.40f);Cue("quickGlowExplosionStart.loop",.095f,"glow",0);break;
    case Skill.Sentry:Cue("spiritSentrySpawn",.35f);break;
    case Skill.Flap:Cue("oriLeafWind_Play",.48f);break;
   }
 }
 void PrepareHammerAudio(){
   hammerSwung=false;ReleaseSound("cast");
   if(hammerDown&&castAir)Cue("oriHammerAttackStompBegin",.39f,"cast");
   else if(hammerUp)Cue("oriHammerAttackUpwardSwipePrepare",.4f,"cast");
   else if(hammerStep==0)Cue("oriHammerAttackPrepare",.34f,"cast");
 }
 void SwingAudio(){
   if(hammerSwung)return;
   // Ground and aerial uppercuts have different MoonTimeline sound markers.
   float at=hammerUp?(castAir?.36564f:.38257f):
     hammerDown?.16667f:castAir&&hammerStep==0?.38146f:0;
   if(hammerClock<at)return;
   hammerSwung=true;ReleaseSound("cast");
   string name=hammerUp?"oriHammerAttackUpwardSwipe":
     hammerDown||castAir&&hammerStep!=1||!castAir&&hammerStep==1?"oriHammerAttackRoundhouse":
     hammerStep==2?"oriHammerAttackCharge":"oriHammerAttackBasic";
   Cue(name,.50f);
 }
 void StrikeAudio(Vector2 point,Skill s,bool tick){
   if(tick){if(s==Skill.Flash)AtSound("glowHitSmallEffect",point,.19f,.18f);return;}
   switch(s){
    case Skill.Smash:AtSound("oriHammerHit",point,.54f,.115f);break;
    case Skill.Star:AtSound("oriWeaponChakramHit",point,.35f);break;
    case Skill.Burst:case Skill.Blaze:AtSound("blazeSpellEffectStartEnemy",point,.235f,.13f);break;
    case Skill.Flash:AtSound("glowHitEffect",point,.28f,.13f);break;
    case Skill.Launch:AtSound("oriUpgradedBashEnd_Play",point,.33f,.115f);break;
    case Skill.Bash:if(flight>0||!Aiming)AtSound("oriBashEnd_Play",point,.33f,.14f);break;
   }
 }
 void ShotAudio(Shot a){
   switch(a.kind){
    case Skill.Arc:AtSound(a.hits>0?"oriBowArrowHit":a.touched.Count>0?"oriBowArrowHit.oriHitBlocked":"oriBowArrowHit.oriHitSurface",a.p,.4f);break;
    case Skill.Spike:AtSound("oriSpearImpact",a.p,a.explosive?.67f:.54f);break;
    case Skill.Sentry:AtSound(a.bolt?"spiritSentryProjectileImpact":"spiritSentryEndExplo",a.p,a.bolt?.225f:.32f);break;
    case Skill.Burst:AtSound(a.fractures||a.charged||a.redirected?"spiritGrenadeExplosionLarge":"spiritGrenadeExplosionSmall",a.p,a.fragment?.32f:.52f);break;
   }
 }
}
}
