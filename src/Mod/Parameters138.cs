using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;

namespace OriHall {
// Shared with the standalone settings editor. Only the second launcher uses Ori.*.
internal enum Tune138 {MovementScale,TurnInertia,GroundSpeed,AirSpeed,JumpPower,AirJumpPower,WallJumpPower,GravityScale,DashDistance,ClimbSpeed,GlideFall,BashSpeed,LaunchSpeed,SwordGapMs,
 BashRange,SwordRange,HammerRange,LaunchRadius,ArrowRadius,StarRadius,SpikeRadius,BurstRadius,BlazeRadius,FlashRadius,FlapRange,SentryRange}
internal sealed class Option138 {
 internal readonly Tune138 id;
 internal readonly string title,hint;
 internal readonly float min,max,compat,ori;
 internal Option138(Tune138 key,string label,string detail,float low=.5f,float high=2f,float first=1f,float second=1f){
  id=key;title=label;hint=detail;min=low;max=high;compat=first;ori=second;
 }
 internal string Key(bool motion){return (motion?"Ori.":"")+id;}
 internal float Default(bool motion){return motion?ori:compat;}
 internal string Unit{get{return id==Tune138.SwordGapMs?"毫秒":"倍";}}
 internal string Format(float n){return n.ToString("0.######",CultureInfo.InvariantCulture);}
}
internal sealed class Parameters138 {
 internal static readonly Option138[] rows={
  new Option138(Tune138.MovementScale,"整体移动","统一调整跑动、冲刺及部分技能位移。与下方单项倍率相乘。",.65f,1.15f,.9f),
  new Option138(Tune138.TurnInertia,"转向惯性","较低的数值让转向更快。",.35f,1.5f,.75f),
  new Option138(Tune138.GroundSpeed,"地面跑速","地面普通移动的目标速度。"),
  new Option138(Tune138.AirSpeed,"空中移速","空中主动移动的水平目标速度。"),
  new Option138(Tune138.JumpPower,"一段跳起速","起跳时的竖直速度。跳高还受重力和按住时间影响。",.65f,1.5f),
  new Option138(Tune138.AirJumpPower,"空中跳起速","二段跳和额外空中跳的竖直速度。",.65f,1.5f),
  new Option138(Tune138.WallJumpPower,"蹬墙起速","蹬墙跳的竖直起速，水平距离也会随滞空时间变化。",.65f,1.5f),
  new Option138(Tune138.GravityScale,"基础重力","数值越大，下落越快。攻击和滑翔等动作仍有独立规则。",.6f,1.6f),
  new Option138(Tune138.DashDistance,"冲刺距离","调整地面与空中冲刺的位移，碰墙仍会中止。"),
  new Option138(Tune138.ClimbSpeed,"攀爬速度","沿墙上爬和下移的速度。"),
  new Option138(Tune138.GlideFall,"滑翔下落速度","较小的数值让羽毛滑翔下降更慢。"),
  new Option138(Tune138.BashSpeed,"猛击弹射速度","猛击选中目标后，自身弹出的速度。"),
  new Option138(Tune138.LaunchSpeed,"充能跳跃速度","调整炮弹跳发射时的速度。"),
  new Option138(Tune138.SwordGapMs,"地面普攻间隔","从出剑开始计时的最短连击间隔。动作自身的衔接窗口仍然有效。",0,500,60,0),
  new Option138(Tune138.BashRange,"猛击捕捉范围","调整敌人、可猛击投射物、灯笼等目标的搜索半径。仍需满足遮挡与目标条件。",.25f,3f),
  new Option138(Tune138.SwordRange,"光剑攻击范围","调整挥剑的攻击距离和判定宽度，包含偏转器判定。"),
  new Option138(Tune138.HammerRange,"灵锤攻击范围","调整挥锤、下砸和冲击波的伤害半径。"),
  new Option138(Tune138.LaunchRadius,"充能跳跃碰撞","炮弹跳沿途的攻击判定半径。"),
  new Option138(Tune138.ArrowRadius,"精灵弓判定","箭矢碰撞与蓄力箭爆炸的半径。"),
  new Option138(Tune138.StarRadius,"回旋镖判定","回旋镖飞行中的碰撞半径。"),
  new Option138(Tune138.SpikeRadius,"光矛判定","光矛飞行和爆炸的判定半径。"),
  new Option138(Tune138.BurstRadius,"火球爆炸范围","火球及碎片爆炸的伤害半径。"),
  new Option138(Tune138.BlazeRadius,"烈焰范围","点放与蓄满烈焰的伤害半径。"),
  new Option138(Tune138.FlashRadius,"闪光范围","闪光开启和持续伤害的作用半径。"),
  new Option138(Tune138.FlapRange,"扇动范围","羽毛扇动的搜索半径，扇形角度保持原样。"),
  new Option138(Tune138.SentryRange,"哨位索敌范围","哨位寻找目标的最大距离。")
 };
 readonly float[] values=new float[rows.Length];
 internal float this[Tune138 id]{get{return values[(int)id];}set{values[(int)id]=value;}}
 internal Parameters138(bool motion){
  foreach(var r in rows)this[r.id]=r.Default(motion);
 }
 internal static string KeyOf(string line){
  int split=line.IndexOf('='),comment=line.IndexOf('#');
  return split<0||comment>=0&&comment<split?"":line.Substring(0,split).Trim();
 }
 internal static Parameters138 Parse(string[] lines,bool motion){
  var result=new Parameters138(motion);
  var keys=new Dictionary<string,Option138>();
  foreach(var r in rows)keys.Add(r.Key(motion),r);
  foreach(var line in lines){
   var key=KeyOf(line);Option138 r;if(!keys.TryGetValue(key,out r))continue;
   string input=line.Substring(line.IndexOf('=')+1).Split(new[]{'#'})[0].Trim();float v;
   if(!float.TryParse(input,NumberStyles.Float,CultureInfo.InvariantCulture,out v)||float.IsNaN(v)||float.IsInfinity(v))
    throw new InvalidDataException("tuning.txt 中的数值无效  "+key);
   result[r.id]=Math.Max(r.min,Math.Min(r.max,v));
  }
  return result;
 }
}
}
