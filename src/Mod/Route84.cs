using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace OriHall {
public partial class Bridge {
 sealed class Reward84 {
   internal string key; internal Func<PlayerData,bool> has;
   internal Reward84(string name,Func<PlayerData,bool> test){key=name;has=test;}
 }
 static readonly Reward84[] routes84={
   new Reward84("flare84",p=>p.hasLantern),
   new Reward84("fireballLevel",p=>p.fireballLevel>0),
   new Reward84("hasDash",Victory91),
   new Reward84("hasWalljump",p=>p.hasWalljump),

   new Reward84("bomb84",p=>p.defeatedMantisLords),
   new Reward84("quakeLevel",p=>p.quakeLevel>0),
   new Reward84("screamLevel",p=>p.screamLevel>0),
   new Reward84("screamLevel2",p=>p.screamLevel>=2),
   new Reward84("fireballLevel2",p=>p.fireballLevel>=2),
   new Reward84("quakeLevel2",p=>p.quakeLevel>=2),
   new Reward84("hasSuperDash",p=>p.hasSuperDash),
   new Reward84("hasDoubleJump",p=>p.hasDoubleJump),
   new Reward84("hasCyclone",p=>p.hasCyclone),
   new Reward84("hasUpwardSlash",p=>p.hasUpwardSlash),
   new Reward84("hasDashSlash",p=>p.hasDashSlash),
   new Reward84("trinity84",p=>p.hasCyclone&&p.hasUpwardSlash&&p.hasDashSlash)
 };
 sealed class Pair84 {
   public int charm,gem;public string name,flag;
   public Pair84(int c,int g,string title){charm=c;gem=g;name=title;flag="gotCharm_"+c;}
 }
 // Only unique, permanent charms. Fragile, repair and unbreakable states do not grant items.
 static readonly Pair84[] pairs84={
   new Pair84(1,8,"蜂群集结"),new Pair84(4,18,"坚硬外壳"),new Pair84(6,28,"亡者之怒"),
   new Pair84(8,22,"生命血之心"),new Pair84(9,22,"生命血核心"),new Pair84(11,46,"吸虫之巢"),
   new Pair84(12,35,"苦痛荆棘"),new Pair84(15,32,"沉重之击"),new Pair84(20,36,"灵魂捕手"),
   new Pair84(21,36,"噬魂者"),new Pair84(32,14,"快速劈砍"),new Pair84(33,1,"法术扭曲者"),
   new Pair84(34,34,"深度聚集"),new Pair84(35,43,"蜕变挽歌"),new Pair84(38,44,"梦之盾")
 };
 void SetupGifts84(){
   // Portable installs bind the hooks on the title screen, before a route
   // is chosen. Both routes use Ori's icons and localized ability names.
   if(!Growth81&&!portable102)return;
   gifts81["hasDash"]=new Gift81("Dash",12,"二段跳、猛击与冲刺","与强敌的战斗让你恢复了不少能力。","空中再按空格跳跃，按住右键猛击，按 Ctrl 冲刺。");
   gifts81["fireballLevel"]=new Gift81("Fireball",2,"精灵之弓","按住技能键瞄准，松开射出灵箭。","按住 Q 并按左键、E 或 R 更换技能。");
   gifts81["flare84"]=new Gift81(null,7,"闪光","点亮周围的黑暗，灼伤附近敌人。","持续消耗能量，再次使用即可熄灭。");
   gifts81["feather84"]=new Gift81(null,10,"羽毛","在空中按住 Shift 滑翔。","装备拍打后，挥动羽毛吹开敌人和飞弹。");
   gifts81["hasWalljump"]=new Gift81("Walljump",0,"攀爬与蹬墙","贴墙按上攀爬，按空格蹬墙。","获得精灵碎片「吸力」，装备后可自动吸附墙面。");
   gifts81["bomb84"]=new Gift81(null,5,"光之爆裂","按住瞄准，松开掷出火球。","在地面蓄力，提升火球的威力。");
   gifts81["quakeLevel"]=new Gift81("Quake",1,"精灵之锤","在空中按住 S 和猛锤向下重砸。","砸中地面时，冲击波向两侧扩散。");
   gifts81["hasSuperDash"]=new Gift81("Super Dash",11,"炮弹跳跃","按住技能键瞄准，松开高速飞出。","借助金色光点和猛击穿过水晶长廊。");
   gifts81["screamLevel"]=new Gift81("Scream",6,"烈焰","释放烈焰，点燃身边的敌人。","在深渊找回更强大的火焰。");
   gifts81["screamLevel2"]=new Gift81("Scream 2",6,"烈焰 Ⅱ","烈焰伤害提高，按住技能键可以蓄力。","蓄满后引燃更大范围内的敌人。");
   gifts81["hasCyclone"]=new Gift81("NA Cyclone",4,"精灵之星","投出回旋飞行的星刃。","可在来回途中连续命中目标。");
   gifts81["hasDashSlash"]=new Gift81("NA GSlash",3,"光矛","按住技能键瞄准，松开掷出光矛。","直接命中可造成强力一击。");
   gifts81["hasUpwardSlash"]=new Gift81("NA Dash",8,"哨兵","召唤蝴蝶，以弧形飞弹追击敌人。","可同时召唤多只哨兵。");
   gifts81["trinity84"]=new Gift81(null,4,"三位师父的传承","精灵之星、光矛和哨兵一同得到强化。","星刃可驻留，光矛命中后爆炸，哨兵射击更快。");
 }
 string Prefix84(string key,Gift81 g){
   if(repeatGift105)return "";
   if(key=="quakeLevel")return "获得能力";
   return key.EndsWith("2")||key=="trinity84"?"能力升级":"恢复能力";
 }
 float nextPairs84;
 void RouteTick84(PlayerData p){
   if(!enabledOri)return;
   if(Victory91(p))progress81.bash=true;
   // The Wings unlock a shard only. Their native card and flag need not
   // arrive in the same frame, so de-duplicate both paths with shown81.
   if(p.fireballLevel>0&&!progress81.bowBound){progress81.bowBound=true;int idx=Array.IndexOf(slots,Skill.None);if(idx>=0&&Array.IndexOf(slots,Skill.Arc)<0)slots[idx]=Skill.Arc;}
   foreach(var r in routes84)if(!shown81.Contains(r.key)&&r.has(p)){
     Acquire81(r.key);
   }
   if(progress81.slots<Capacity81){
     progress81.slots=Capacity81;Tip("获得碎片槽　"+Capacity81+" / 8");
   }
 }
 long seenPairs115;
 static long KnownPairs115(PlayerData p){
   long seen=0;
   foreach(var pair in pairs84)if(p.GetBool(pair.flag))seen|=1L<<pair.gem;
   return seen;
 }
 void CollectPairs93(PlayerData p){
   if(p.hasDoubleJump)WingsReward105();
   if(Seeker105)return;
   if(Time.unscaledTime<nextPairs84&&!writing70)return;
   nextPairs84=Time.unscaledTime+.16f;
   if(MaxRoute105){
     // Full mode already owns all gems. Notify on the linked pickup only.
     // The mask is seeded from live charm flags on load, never from equipment.
     foreach(var pair in pairs84){
       long flag=1L<<pair.gem;
       if((seenPairs115&flag)!=0||!p.GetBool(pair.flag))continue;
       seenPairs115|=flag;
       ShardPickup88(pair.gem);
       Note("pair115 full notice "+pair.charm+" + "+pair.gem);
     }
     return;
   }
   foreach(var pair in pairs84)if(!Found81(pair.gem)&&p.GetBool(pair.flag)){
     progress81.shards|=1L<<pair.gem;
     ShardPickup88(pair.gem);
     Note("pair84 "+pair.charm+" + "+pair.gem);
   }
 }

}
}
