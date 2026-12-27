using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // One clue per skill, using the persistent skill ID rather than the wheel position.
 // Movement skills and world abilities have their own non-bindable row.
 const string Strong91="与强敌的战斗能帮你恢复这份力量。";
 const string FeatherHint91="在某个鹿角虫车站的长椅旁。";
 const string WingsHint91="古老盆地深处，有一双失落的翅膀。";
 string ShardClue93(int id){
   switch(id){
     case 2:return WingsHint91;
     case 8:case 18:return "小镇里，找找那位矮小的商人。";
     case 32:return "小镇商人的旧钥匙落在矿山里。";
     case 28:return "回到旅途起点，越过尖刺。";
     case 22:return "十字路的护符店里，藏着蓝色的心。";
     case 46:return "到下水道里，循着吸虫的叫声找。";
     case 35:return "在苍绿小径，探一探长满荆棘的岔路。";
     case 36:return "去十字路的土丘深处，拜访萨满。";
     case 14:return "王国边境的地下，名匠已沉睡许久。";
     case 1:return "灵魂圣所的高处，藏有密室。";
     case 34:return "在水晶矿山，穿过狭窄的激光通道。";
     case 43:return "找到所有的幼虫，再去见它们的父亲。";
     case 39:return "在真菌荒地取得螳螂爪。";
     case 44:return "在安息之地，留意墓碑间的隐室。";
     default:return "十字路的东南角，有人在卖护符。";
   }
 }
 static readonly string[] trail81={
   "", "与城中圣所的强敌交战，恢复力量。",
   "十字路上，去拜访山丘里的萨满。",
   "苍绿深处，一位师父以画笔为伴。",
   "呼啸的悬崖上，藏着师父的居所。",
   "在村落深处，向王座上的强敌挑战。",
   "雾气弥漫的峡谷里，寻找一座土冢。",
   "小镇的商人有件照亮黑暗的宝物。",
   "王国边陲的荒地里，有位隐居的师父。",
   "",FeatherHint91,"矿山深处，水晶仍有心跳。",Strong91
 };
 static readonly string[] follow91={"城中圣所的强敌能帮你恢复力量。","向三位师父学齐各自的绝技。","向三位师父学齐各自的绝技。","在王国最深处，试着向上呼喊。","向三位师父学齐各自的绝技。"};
 static readonly string[] travel91={"二段跳","猛击","冲刺","攀爬与蹬墙","滑翔","三段跳","暗影冲刺","梦之钉","梦之门","伊思玛的眼泪"};
 static readonly string[] labels91={"空格","右键","Ctrl","贴墙","Shift","碎片","暗影","Y","方向＋Y","涉水"};
 static readonly string[] paths91={
   Strong91,Strong91,Strong91,"到真菌丛生的村落里找找。",FeatherHint91,WingsHint91,
   "深渊彼岸，有一座盛满黑暗的喷泉。","安息之地，一场梦在等你。",
   "带着梦境精华，回去拜访先知。","水道尽头，芬芳的林地藏在酸池后。"
 };
 static readonly string[] usage91={
   "跳起后，在空中再按一次空格。","靠近目标，按住右键瞄准，松开弹射。",
   "按 Ctrl 或鼠标中键，可在空中使用。","贴墙按上攀爬，按空格蹬墙。装备「吸力」可自动吸附。",
   "按住 Shift 滑翔，也可在起跳前按住。","在长椅装备碎片后，再次按空格。",
   "冲刺时可穿过敌人和暗影门。","按住 Y 蓄力，松开向前挥击。",
   "按住 S 和 Y 设门，W 和 Y 传送。","可以安全地游过酸液。"
 };
 bool TravelKnown91(int i){
   var p=PlayerData.instance;
   switch(i){
     case 0:return Double91;
     case 1:return CanUse81(12);
     case 2:return Learned81(Hornet81);
     case 3:return Learned81(Wall81);
     case 4:return Learned81(Feather81);
     case 5:return Found81(2);
     case 6:return p.hasShadowDash;
     case 7:return p.hasDreamNail;
     case 8:return p.hasDreamGate;
     case 9:return p.hasAcidArmour;
     default:return false;
   }
 }
 string Next91(int i){
   return "强化线索　"+(Growth81?follow91[i]:plusSource81[i]);
 }
 string GearTip91(int id,int i){
   return !CanUse81(id)?"未解锁　"+trail81[id]:Upgraded(id)?"已强化":Next91(i);
 }
 string ExtraHint91(int n){
   if(!Growth81)return null;
   if(n==2&&!Piercing83)return "强化线索　城中有一扇精致的锁。";
   if(n==1&&!Plunge83)return "强化线索　水晶深处的古老土冢。";
   int k=System.Array.IndexOf(upgradeSkills,n);
   return k>=0&&!Upgraded(n)?Next91(k):null;
 }
 Vector2 GuidePos91(int j){
   return new Vector2(DisplayWidth*.5f+(j-4.5f)*Dim*.113f,Screen.height*.86f);
 }
 int guide91=-1;
 int GuideIndex91(Vector2 pointer){
   if(Growth81)for(int j=0;j<labels91.Length;j++){
     var d=pointer-GuidePos91(j);
     if(Mathf.Abs(d.x)<Dim*.0565f&&Mathf.Abs(d.y)<Dim*.038f)return j;
   }
   return -1;
 }
 void DrawTravel91(){
   if(!Growth81)return;
   for(int j=0;j<labels91.Length;j++){
     bool have=TravelKnown91(j),sel=guide91==j;
     var at=GuidePos91(j);
     Color c=sel?Color.white:have?sky:dimText;
     if(sel)RectMark(icons[17],at.x-.086f*Dim,at.y-.049f*Dim,.172f*Dim,.098f*Dim,new Color(.18f,.67f,1,.48f));
     Word(at,TravelLabel93(j),Dim*Mathf.Min(.020f,.112f/TravelLabel93(j).Length),c);
     if(!have)Mark(gemTex[772],at-Vector2.up*Dim*.028f,Dim*.026f,sel?Color.white:dimText);
     else Mark(disk,at-Vector2.up*Dim*.025f,Dim*.006f,sky);
   }
 }
 void Clue91(Vector2 center,int id,bool travel){
   float s=Dim;
   bool known=travel&&TravelKnown91(id);
   if(!known)Mark(gemTex[772],center-Vector2.up*s*.105f,s*.081f,pearl);
   Word(center-Vector2.up*s*.021f,known?travel91[id]:"未解锁",s*.036f,Color.white);
   string line=!travel?trail81[id]:!known?paths91[id]:
     id==6&&!AllowsShade87(PlayerData.instance)?"装备虚空之心可再次使用。":
     id==5&&Has(2)?"已装备，空中可以再跳两次。":Template93(usage91[id]);
   Word(center+Vector2.up*s*.052f,line,s*Mathf.Min(.022f,.389f/line.Length),sky);
   if(known)Word(center+Vector2.up*s*.118f,id==5?"精灵碎片":"无需装备到轮盘",s*.018f,dimText);
 }
}
}
