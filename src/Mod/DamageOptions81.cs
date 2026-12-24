// Compiled into both the game and the standalone editor. Keep this file independent of Unity.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace OriHall {
internal enum Hit81 {
 Sword, SwordUp, SwordDown, SwordLow, Hammer, HammerLast, HammerUp, HammerSlam, HammerWave,
 Arrow, Spear, SpearSplash, StarFirst, StarRest,
 Grenade, GrenadeFull, Fragment, GrenadeFire, Flame, FlameFull, FlameFire,
 Flash, FlashTick, Turret, Launch, Bash, ReturnShot, Thorn,
 Nail0, Nail1, Nail2, Nail3, Nail4, Strength, Shaman, Fury, Elegy, Sharp, Twister, BlazePlus, BlazeCharged, LastStand, Threshold, Vital1, Vital2, Vital3, Reckless1, Reckless2, Reckless3, Crit1, Crit2, CritAmp, Surge1, Surge2, Wing, Scatter, ArcNext, ArcRest, ShardBomb, Bash1, Bash2, Briar1, Briar2, Overload, MeleeGain, Catcher, Eater, Catalyst1, Catalyst2, KillGain, Grub, King, DreamGain, DreamBoost, Overflow
}
internal sealed class DamageRow81 {
 internal readonly Hit81 id;
 internal readonly string group,title,description;
 internal readonly float factor;
 internal readonly float[] samples;
 internal readonly string unit="%";
 internal readonly int places=1,initial=100,max=1000,min=1;
 internal bool Direct{get{return id>=Hit81.Nail0;}}
 internal DamageRow81(Hit81 key,string family,string name,string hint,float value,string suffix,int limit):this(key,family,name,hint,1,value){
   unit=suffix;
   places=suffix=="格"?100000:suffix=="%"?1000:1;
   initial=(int)Math.Round(value*places);
   max=limit*places;min=suffix=="点"?1:0;
 }
 internal string Input(int v){return ((decimal)v/places).ToString("0.#####",CultureInfo.InvariantCulture);}
 internal bool Read(string s,out int v){
   decimal n;v=0;
   if(!decimal.TryParse(s.Trim(),NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out n)||n>max/(decimal)places||n<0)return false;
   n*=places;
   if(n!=decimal.Truncate(n))return false;
   v=(int)n;return v>=min&&v<=max;
 }
 internal DamageRow81(Hit81 key,string family,string name,string hint,float scale,params float[] examples){
   id=key;group=family;title=name;description=hint;factor=scale;samples=examples;
 }
 internal float Power(int nail,float power,int percent){
   float normal=((id<=Hit81.HammerWave?nail:5)*power/Wisp.BaseDamage)*factor;
   return percent==100?normal:normal*(percent*.01f);
 }
 internal string Preview(int nail,int percent,DamageOptions81 config=null){
   if(Direct)return Input(percent)+unit;
   if(id==Hit81.Flame||id==Hit81.FlameFull){
     var profile=config??new DamageOptions81();
     if(config==null)profile.percent[(int)id]=percent;
     bool full=id==Hit81.FlameFull;
     float raw=full?Wisp.FullBlaze:Wisp.Blaze;
     int before=Math.Max(1,(int)Math.Round(profile.BlazePower86(raw,full,false),MidpointRounding.ToEven));
     int after=Math.Max(1,(int)Math.Round(profile.BlazePower86(raw,full,true),MidpointRounding.ToEven));
     return before.ToString(CultureInfo.InvariantCulture)+" / "+after.ToString(CultureInfo.InvariantCulture);
   }
   string[] texts=new string[samples.Length];
   for(int i=0;i<texts.Length;i++){
     float power=samples[i];
     if(config!=null){
       if(id==Hit81.Arrow&&i==2)power=5*Wisp.Arrow*config.Ratio(Hit81.Scatter);
       if(id==Hit81.Fragment)power=Wisp.Burst*config.Ratio(Hit81.ShardBomb);
       if(id==Hit81.Bash&&i>0)power=config.Ratio(i==1?Hit81.Bash1:Hit81.Bash2);
       if(id==Hit81.Thorn)power=Math.Max(i==0?2:6,10*config.Ratio(i==0?Hit81.Briar1:Hit81.Briar2));
     }
     int value=power<=0?0:Math.Max(1,(int)Math.Round(Power(nail,power,percent),MidpointRounding.ToEven));
     texts[i]=value.ToString(CultureInfo.InvariantCulture);
   }
   return string.Join(" / ",texts);
 }
}

internal sealed class DamageOptions81 {
 internal const string Header="OriDamage84",FileName="damage.txt",NotesFolder="伤害记录";
 // Native WotW raw powers share a single conversion. Only melee tracks smith upgrades.
 internal static readonly DamageRow81[] rows={
  new DamageRow81(Hit81.Sword,"近战","光剑 · 平砍","地面和空中连段",1,Wisp.BaseDamage),
  new DamageRow81(Hit81.SwordUp,"近战","光剑 · 上挑","地面和空中上挑",1,Wisp.BaseDamage),
  new DamageRow81(Hit81.SwordDown,"近战","光剑 · 下刺","空中下劈",1,Wisp.BaseDamage),
  new DamageRow81(Hit81.SwordLow,"近战","光剑 · 蹲刺","蹲下时低位突刺",1,Wisp.BaseDamage),
  new DamageRow81(Hit81.Hammer,"近战","猛锤 · 普通","地面前两锤和空中连段",1,Wisp.HammerA),
  new DamageRow81(Hit81.HammerLast,"近战","猛锤 · 终结","仅地面第三锤",1,Wisp.HammerC),
  new DamageRow81(Hit81.HammerUp,"近战","猛锤 · 上挑","地面和空中上挑",1,Wisp.HammerUp),
  new DamageRow81(Hit81.HammerSlam,"近战","猛锤 · 下砸","地面下锤和空中砸落",1,Wisp.HammerSlam),
  new DamageRow81(Hit81.HammerWave,"近战","猛锤 · 冲击波","二级锤落地后的两侧波",1,Wisp.StompWave),
  new DamageRow81(Hit81.Arrow,"远程","精灵之弓","点射 / 蓄满 / 普通五箭全中，电弧同步",1,Wisp.Arrow,Wisp.ChargedArrow,Wisp.Arrow*2.5f),
  new DamageRow81(Hit81.Spear,"远程","光矛 · 直击","第一名敌人",1,Wisp.Spike),
  new DamageRow81(Hit81.SpearSplash,"远程","光矛 · 爆炸","二级光矛波及的其他敌人",1,Wisp.Spike*.45f),
  new DamageRow81(Hit81.StarFirst,"远程","回旋星 · 首击","第一次命中",1,Wisp.Star1),
  new DamageRow81(Hit81.StarRest,"远程","回旋星 · 连击","第二 / 第三 / 后续各击",1,Wisp.Star2,Wisp.Star3,Wisp.Star4),
  new DamageRow81(Hit81.Grenade,"火焰","光之爆裂 · 点投","未蓄满的母球",1,Wisp.Burst),
  new DamageRow81(Hit81.GrenadeFull,"火焰","光之爆裂 · 蓄满","蓄满的母球",1,Wisp.ChargedBurst),
  new DamageRow81(Hit81.Fragment,"火焰","光之爆裂 · 分裂","每枚小火球",1,Wisp.Burst*.6f),
  new DamageRow81(Hit81.GrenadeFire,"火焰","光之爆裂 · 灼烧","引燃后每跳",1,Wisp.Fire),
  new DamageRow81(Hit81.Flame,"火焰","烈焰 · 点放","黑吼前 / 后，前期满蓄随此项",1,Wisp.Blaze),
  new DamageRow81(Hit81.FlameFull,"火焰","烈焰 · 蓄满","黑吼前 / 后，此项只调后者",1,Wisp.FullBlaze),
  new DamageRow81(Hit81.FlameFire,"火焰","烈焰 · 灼烧","引燃后每跳",1,Wisp.Burn),
  new DamageRow81(Hit81.Flash,"其他","闪光 · 启动","开启时的第一击",1,Wisp.Glow),
  new DamageRow81(Hit81.FlashTick,"其他","闪光 · 持续","光圈内每秒",1,Wisp.GlowTick),
  new DamageRow81(Hit81.Turret,"其他","哨兵","每发追踪弹",1,Wisp.ShotDamage),
  new DamageRow81(Hit81.Launch,"其他","炮弹跳跃","撞到敌人时",1,Wisp.LaunchDamage),
  new DamageRow81(Hit81.Bash,"其他","猛击 · 本体","普通 / 超级Ⅰ / 超级Ⅱ",1,1,2,5),
  new DamageRow81(Hit81.ReturnShot,"其他","反弹敌弹","猛击、偏转器或拍打打回的飞弹",1,Wisp.BaseDamage*Wisp.Reflect),
  new DamageRow81(Hit81.Thorn,"其他","肉中刺","损失一格面具，Ⅰ / Ⅱ",1,2.5f,6),
  new DamageRow81(Hit81.Nail0,"骨钉","初始骨钉","初始光剑基础伤害",5f,"点",200),
  new DamageRow81(Hit81.Nail1,"骨钉","锋利的骨钉","第一次锻造",9f,"点",200),
  new DamageRow81(Hit81.Nail2,"骨钉","开刃的骨钉","第二次锻造",13f,"点",200),
  new DamageRow81(Hit81.Nail3,"骨钉","螺纹骨钉","第三次锻造",17f,"点",200),
  new DamageRow81(Hit81.Nail4,"骨钉","纯粹骨钉","第四次锻造",21f,"点",200),
  new DamageRow81(Hit81.Strength,"护符","易碎或坚固力量","光剑与猛锤额外增伤",50f,"%",2000),
  new DamageRow81(Hit81.Shaman,"护符","萨满之石","进攻法术额外增伤",50f,"%",2000),
  new DamageRow81(Hit81.Fury,"护符","亡者之怒","低血增伤，可与背水叠加",75f,"%",2000),
  new DamageRow81(Hit81.Elegy,"护符","蜕变挽歌","剑气占当前剑伤比例",50f,"%",2000),
  new DamageRow81(Hit81.Sharp,"护符","锋利之影","黑冲占骨钉基础伤害比例",100f,"%",2000),
  new DamageRow81(Hit81.Twister,"护符","法术扭曲者","能量消耗降低，与超载相乘",27.273f,"%",100),
  new DamageRow81(Hit81.BlazePlus,"剧情","深渊尖啸·点放","强化后的点放伤害倍率",200f,"%",2000),
  new DamageRow81(Hit81.BlazeCharged,"剧情","深渊尖啸·满蓄","强化后的满蓄倍率，默认80点",800f,"%",2000),
  new DamageRow81(Hit81.LastStand,"碎片","背水一战","低血增伤",20f,"%",2000),
  new DamageRow81(Hit81.Threshold,"碎片","低血阈值","亡者之怒与背水共用，至少一血",15f,"%",100),
  new DamageRow81(Hit81.Vital1,"碎片","生命之力Ⅰ","半血以上增伤",10f,"%",2000),
  new DamageRow81(Hit81.Vital2,"碎片","生命之力Ⅱ","半血以上增伤",20f,"%",2000),
  new DamageRow81(Hit81.Vital3,"碎片","生命之力Ⅲ","半血以上增伤",30f,"%",2000),
  new DamageRow81(Hit81.Reckless1,"碎片","鲁莽Ⅰ","额外增伤，不改承伤",15f,"%",2000),
  new DamageRow81(Hit81.Reckless2,"碎片","鲁莽Ⅱ","额外增伤，不改承伤",25f,"%",2000),
  new DamageRow81(Hit81.Reckless3,"碎片","鲁莽Ⅲ","额外增伤，不改承伤",35f,"%",2000),
  new DamageRow81(Hit81.Crit1,"碎片","巧劲Ⅰ","暴击概率",10f,"%",100),
  new DamageRow81(Hit81.Crit2,"碎片","巧劲Ⅱ","暴击概率",20f,"%",100),
  new DamageRow81(Hit81.CritAmp,"碎片","巧劲·暴击增伤","两级共用，触发时额外伤害",50f,"%",2000),
  new DamageRow81(Hit81.Surge1,"碎片","精灵澎湃Ⅰ","3000吉欧时增伤上限",15f,"%",2000),
  new DamageRow81(Hit81.Surge2,"碎片","精灵澎湃Ⅱ","6000吉欧时增伤上限",30f,"%",2000),
  new DamageRow81(Hit81.Wing,"碎片","剪羽","对浮空目标额外增伤",100f,"%",2000),
  new DamageRow81(Hit81.Scatter,"碎片","散射","每支箭的伤害占比",50f,"%",2000),
  new DamageRow81(Hit81.ArcNext,"碎片","电弧·第二击","对第二目标伤害占比",75f,"%",2000),
  new DamageRow81(Hit81.ArcRest,"碎片","电弧·后续","其余跳转伤害占比",50f,"%",2000),
  new DamageRow81(Hit81.ShardBomb,"碎片","分裂","每枚小火球占点投伤害比例",60f,"%",2000),
  new DamageRow81(Hit81.Bash1,"碎片","超级猛击Ⅰ","相对基础猛击",200f,"%",2000),
  new DamageRow81(Hit81.Bash2,"碎片","超级猛击Ⅱ","相对基础猛击",500f,"%",2000),
  new DamageRow81(Hit81.Briar1,"碎片","肉中刺Ⅰ","每失一血按10点乘该比例，保底2",25f,"%",2000),
  new DamageRow81(Hit81.Briar2,"碎片","肉中刺Ⅱ","每失一血按10点乘该比例，保底6",50f,"%",2000),
  new DamageRow81(Hit81.Overload,"碎片","超载","能耗降低，不改双倍承伤",50f,"%",100),
  new DamageRow81(Hit81.MeleeGain,"回能","近战命中","剑或锤单次有效命中",0.33333f,"格",50),
  new DamageRow81(Hit81.Catcher,"回能","灵魂捕手","每次近战额外回复",0.09091f,"格",50),
  new DamageRow81(Hit81.Eater,"回能","噬魂者","每次近战额外回复",0.24242f,"格",50),
  new DamageRow81(Hit81.Catalyst1,"回能","催化Ⅰ","每次近战额外回复",0.6f,"格",50),
  new DamageRow81(Hit81.Catalyst2,"回能","催化Ⅱ","每次近战额外回复",1.5f,"格",50),
  new DamageRow81(Hit81.KillGain,"回能","能量收割","击败普通敌人",0.5f,"格",50),
  new DamageRow81(Hit81.Grub,"回能","幼虫之歌","实际受到伤害时",0.5f,"格",50),
  new DamageRow81(Hit81.King,"回能","国王之魂","每两秒自动回复",0.12121f,"格",50),
  new DamageRow81(Hit81.DreamGain,"回能","梦之钉","可回魂目标，未装舞梦者",1f,"格",50),
  new DamageRow81(Hit81.DreamBoost,"回能","舞梦者","装备时的梦钉总回复",2f,"格",50),
  new DamageRow81(Hit81.Overflow,"回能","充盈","过量治疗每一血转为能量",1f,"格",50)
 };
 internal readonly int[] percent=new int[rows.Length];
 internal string note="";
 internal static readonly string[] Modes87={"全乘算","全加算","常规加算，暴击独立"};
 internal int stacking=2;
 internal DamageOptions81(){
   for(int i=0;i<rows.Length;i++){
     if((int)rows[i].id!=i)throw new InvalidDataException("伤害项目次序无效");
     percent[i]=rows[i].initial;
   }
 }
 internal int Changed{
   get{int count=0;for(int i=0;i<percent.Length;i++)if(percent[i]!=rows[i].initial)count++;return count;}
 }
 internal float Value(Hit81 id){int i=(int)id;return percent[i]/(float)rows[i].places;}
 internal float Ratio(Hit81 id){return Value(id)/100f;}
 internal int Nail(int level){return percent[(int)Hit81.Nail0+Math.Min(4,Math.Max(0,level))];}
 internal float Power(Hit81 id,int nail,float power){
   int n=(int)id;
   return rows[n].Power(nail,power,percent[n]);
 }
 // Direct explosions only. The caller has already folded in the target's
 // shard modifiers. Scale before rounding, leaving burn ticks independent.
 internal float BlazePower86(float damage,bool charged,bool abyss){
   if(!abyss)return Power(Hit81.Flame,5,charged?damage*(2f*Wisp.Blaze/Wisp.FullBlaze):damage);
   return Power(charged?Hit81.FlameFull:Hit81.Flame,5,damage)*Ratio(charged?Hit81.BlazeCharged:Hit81.BlazePlus);
 }
 internal static DamageOptions81 Parse(string text){
   DamageOptions81 data=new DamageOptions81();
   bool[] seen=new bool[rows.Length];
   // Files from 0.8.6 and earlier used multiplicative bonuses.
   data.stacking=0;
   bool legacy,hasMode=false;
   using(StringReader reader=new StringReader(text)){
     string marker=reader.ReadLine();legacy=marker=="OriDamage81";
     if(!legacy&&marker!=Header)throw new InvalidDataException("无法识别伤害记录版本");
     string line;
     while((line=reader.ReadLine())!=null){
       if(line.StartsWith("# 备注 "))data.note=line.Substring(5);
       int comment=line.IndexOf('#');
       line=(comment<0?line:line.Substring(0,comment)).Trim();
       if(line.Length==0)continue;
       string[] pair=line.Split('=');
       if(pair[0].Trim()=="Stacking"){
         int mode;
         if(legacy||hasMode||pair.Length!=2||!int.TryParse(pair[1].Trim(),out mode)||mode<0||mode>=Modes87.Length)
           throw new InvalidDataException("增伤规则无效或重复");
         data.stacking=mode;hasMode=true;continue;
       }
       int index=Array.FindIndex(rows,r=>r.id.ToString()==pair[0].Trim()),value;
       if(pair.Length!=2||index<0||seen[index]||
          !rows[index].Read(pair[1],out value))throw new InvalidDataException("无效、重复或超出范围的伤害项目 "+pair[0]);
       if(legacy){
         float[] old={1,1,1,1,.8f,.8f,.8f,.8f,.8f,.8f,1.12f,1.12f,1.16f,1.16f,1.2f,1.2f,1.2f,.8f,1.6f,1.6f,.8f,.8f,1,.8f,.8f,1,1,1};
         if(index>=old.Length)throw new InvalidDataException("旧记录包含未知项目");
         value=Math.Max(1,Math.Min(1000,(int)Math.Round(value*old[index])));
       }
       data.percent[index]=value;seen[index]=true;
     }
   }
   for(int i=0;i<(legacy?(int)Hit81.Nail0:seen.Length);i++)if(!seen[i])throw new InvalidDataException("缺少项目 "+rows[i].title);
   return data;
 }
 internal string Report(DateTime now){
   var b=new StringBuilder();
   b.AppendLine(Header).AppendLine("# 奥日伤害设置　"+now.ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture));
   b.AppendLine("# 备注 "+note.Replace('\n',' ').Replace('\r',' ').Trim());
   b.AppendLine("# 0.8.7。烈焰点放和蓄满按黑吼前 / 后显示，黑吼前满蓄跟随点放。技能填倍率百分数，骨钉填点数，回能填格数，增伤填百分数。");
   b.AppendLine("Stacking="+stacking+"  # 增伤规则　"+Modes87[stacking]);
   b.AppendLine("# 本次偏离基准 "+Changed+" 项");
   foreach(var r in rows){
     int value=percent[(int)r.id];
     if(value!=r.initial)b.AppendLine("# "+r.title+"　"+r.Preview(5,r.initial)+" → "+r.Preview(Nail(0),value,this));
   }
   b.AppendLine();
   foreach(var r in rows)b.AppendLine(r.id+"="+r.Input(percent[(int)r.id])+"  # "+r.title+" ("+r.unit+")");
   return b.ToString();
 }
}
}
