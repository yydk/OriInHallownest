using System;
using UnityEngine;
using InControl;
namespace OriHall {
public partial class Bridge {
 int choice93,step93;
 float repeat93;
 bool guides93;
 int PrevDir93(int dir){
   bool held=dir!=0&&dir==step93;
   step93=dir;
   if(dir==0||held&&Time.unscaledTime<repeat93)return 0;
   repeat93=Time.unscaledTime+(held?.14f:.34f);
   return dir;
 }
 int Radial93(){
   if(PadMode93){
     var axis=Direction93(true);
     if(axis.sqrMagnitude>.25f){
       guides93=false;
       choice93=Array.IndexOf(wheelOrder,SectorAt(new Vector2(axis.x,-axis.y)));
     }
   }
   int h=PadMode93?(PadButton93(InputControlType.DPadRight,false)?1:PadButton93(InputControlType.DPadLeft,false)?-1:0):Horizontal;
   int v=PadMode93?(PadButton93(InputControlType.DPadUp,false)?1:PadButton93(InputControlType.DPadDown,false)?-1:0):Vertical;
   int d=PrevDir93(h!=0?h:v*2);
   if(Math.Abs(d)==2&&Growth81){guides93=d<0;choice93=0;}
   else if(d!=0){
     int n=guides93?10:wheelOrder.Length;
     choice93=(choice93+(d>0?1:-1)+n)%n;
   }
   guide91=guides93?choice93:-1;
   return guides93?-1:wheelOrder[choice93];
 }
 void NavigateStore93(){
   int d=PrevDir93(Horizontal!=0?Horizontal:-Vertical*2);if(d==0)return;
   int columns=6;
   int count=0,at=0;
   foreach(var g in catalog)if(!Reserved(g.id)){if(shopSel84==g.id)at=count;count++;}
   if(count==0)return;
   // 27 shards leave a half-full final row. Wrap inside the same column,
   // skipping empty positions so that down and up are inverses.
   int next;
   if(Math.Abs(d)==1)next=(at+d+count)%count;
   else{
     next=at+(d>0?columns:-columns);
     if(next>=count)next=at%columns;
     else if(next<0)next=at+((count-at-1)/columns)*columns;
   }
   foreach(var g in catalog)if(!Reserved(g.id)&&next--==0){shopSel84=g.id;break;}
 }
 string TravelLabel93(int i){
   switch(i){
     case 0:return Label93(4);
     case 1:return Label93(8);
     case 2:return Label93(9);
     case 4:return Label93(10);
     case 7:return Label93(12);
     case 8:return "方向＋"+Label93(12);
     default:return labels91[i];
   }
 }
 // Only local tutorial templates contain these tokens. Never run substitutions
 // on dialogue, external strings, or a binding that has already been expanded.
 string Template93(string line){
   return System.Text.RegularExpressions.Regex.Replace(line,@"Ctrl 或鼠标中键|Ctrl|Shift|空格|右键|左键|[WSEQRY]",m=>{
     switch(m.Value){
       case "空格":return Label93(4);case "左键":return Label93(5);case "右键":return Label93(8);
       case "W":return Label93(2);case "S":return Label93(3);case "E":return Label93(6);
       case "R":return Label93(7);case "Q":return Label93(11);case "Y":return Label93(12);
       case "Shift":return Label93(10);default:return Label93(9);
     }
   });
 }
}
}
