using System;
using System.IO;
using UnityEngine;

namespace OriHall {
public partial class Bridge {
 DamageOptions81 damage81=new DamageOptions81();
 bool ReloadDamage81(){
   try{
     string path=Path.Combine(PublicRuntime.Folder,DamageOptions81.FileName);
     DamageOptions81 next=File.Exists(path)?DamageOptions81.Parse(File.ReadAllText(path)):new DamageOptions81();
     damage81=next;
     Note("Damage settings loaded, adjusted "+damage81.Changed);
     return true;
   }catch(Exception e){Note("damage.txt "+e.Message);return false;}
 }
 void ReloadSettings81(){
   bool movement=ReloadFeel(),damage=ReloadDamage81();
   int ranges=0,moves=0;
   foreach(var r in Parameters138.rows)if(tune138[r.id]!=r.Default(Native137)){
     if((int)r.id>=(int)Tune138.BashRange)ranges++;else moves++;
   }
   string travel=movement?"移动 "+Mathf.RoundToInt(travelScale*100)+"%  惯性 "+Mathf.RoundToInt(turnInertia89*100)+"%  剑 +"+Mathf.RoundToInt(linkDelay*1000)+" ms":"手感读取失败";
   string numbers=damage?(damage81.Changed==0?"伤害 · 基准":"伤害 · 已调 "+damage81.Changed+" 项"):"伤害读取失败，沿用上次";
   if(movement&&(ranges>0||moves>0))travel="移动与连击 "+moves+" 项   判定 "+ranges+" 项";
   Tip(travel+"   "+numbers);
 }
 // The channel must be chosen before bonuses. In particular, a boosted
 // splash hit is still a splash even if it exceeds the direct hit power.
 Hit81 Channel81(Skill s,bool tick,float raw){
   switch(s){
    case Skill.Smash:
      if(raw==Wisp.StompWave)return Hit81.HammerWave;
      if(raw==Wisp.HammerC)return Hit81.HammerLast;
      if(hammerDown)return Hit81.HammerSlam;
      return hammerUp?Hit81.HammerUp:Hit81.Hammer;
    case Skill.Arc:return Hit81.Arrow;
    case Skill.Spike:return raw==Wisp.Spike?Hit81.Spear:Hit81.SpearSplash;
    case Skill.Star:return raw==Wisp.Star1?Hit81.StarFirst:Hit81.StarRest;
    case Skill.Burst:return raw==Wisp.ChargedBurst?Hit81.GrenadeFull:raw==Wisp.Burst?Hit81.Grenade:Hit81.Fragment;
    case Skill.Blaze:
      // Each running damage component retains its source power.
      if(tick)return raw==Wisp.Fire?Hit81.GrenadeFire:Hit81.FlameFire;
      return raw==Wisp.FullBlaze?Hit81.FlameFull:Hit81.Flame;
    case Skill.Flash:return !tick?Hit81.Flash:raw==Wisp.GlowTick?Hit81.FlashTick:Hit81.Thorn;
    case Skill.Sentry:return Hit81.Turret;
    case Skill.Launch:return Hit81.Launch;
    case Skill.Bash:return Hit81.Bash;
    default:return Hit81.Sword;
   }
 }
 int Nail84{get{return damage81.Nail(LockNail105?0:PlayerData.instance.nailSmithUpgrades);}}
 float Value84(Hit81 key){return damage81.Value(key);}
 float Ratio84(Hit81 key){return damage81.Ratio(key);}
 float Add84(Hit81 key){return 1+Ratio84(key);}
 float Strength87{get{return Charm83(25)?Add84(Hit81.Strength):1;}}
 int SkillDamage81(Skill s,float damage,bool tick,float raw,Hit81? kind=null,HealthManager target=null){
   // Direct bash has fixed damage. A returned enemy projectile keeps its
   // own damage channel, including the normal reflection rules.
   if(Knight105&&s==Skill.Bash&&kind!=Hit81.ReturnShot)return Has(32)?(rank[32]==0?2:5):1;
   bool melee=s==Skill.Smash||s==Skill.Edge;
   bool magic=s==Skill.Arc||s==Skill.Spike||s==Skill.Star||s==Skill.Burst||s==Skill.Blaze||
     s==Skill.Flash&&kind!=Hit81.Thorn&&(!tick||raw==Wisp.GlowTick)||s==Skill.Sentry;
   float bonus=melee?Strength87:magic&&Charm83(19)?Add84(Hit81.Shaman):1;
   // Preserve pre-0.8.7 float ordering for old files. Do not roll crit or
   // apply on-hit shard bonuses to an independently scheduled burn tick.
   if(target!=null&&!tick){
     if(damage81.stacking==0)damage*=AttackFactor(target);
     else{damage*=AttackFactor(target,bonus);bonus=1;}
   }
   float amount=s==Skill.Blaze&&!tick
     ?damage81.BlazePower86(damage,raw==Wisp.FullBlaze,MaxRoute105||PlayerData.instance.screamLevel>=2)
     :damage81.Power(kind??Channel81(s,tick,raw),melee?Nail84:5,damage);
   return Mathf.Max(1,Mathf.RoundToInt(amount*bonus));
 }
 int SwordDamage81(float attack,HealthManager target=null){
   float bonus=Strength87;
   if(target!=null){
     if(damage81.stacking==0)attack*=AttackFactor(target);
     else{attack*=AttackFactor(target,bonus);bonus=1;}
   }
   Hit81 key=swing==upper||swing==airUp?Hit81.SwordUp:swing==poke?Hit81.SwordDown:swing==low?Hit81.SwordLow:Hit81.Sword;
   return Mathf.Max(1,Mathf.RoundToInt(damage81.Power(key,Nail84,Wisp.BaseDamage*attack*bonus)));
 }
}
}
