using System;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // A per-process choice. No swaps of dlls, save folders or configuration files.
 static class Entry137 {
   internal static readonly bool motion=Array.IndexOf(Environment.GetCommandLineArgs(),"-ori-motion137")>=0;
 }
 internal static bool Native137{get{return Entry137.motion;}}
 bool StartWithDouble137{get{return Growth81&&(Native137||progress81.earlyDouble137);}}
 void RememberDouble137(GrowthSave81 d){
   if(Growth81&&Native137)d.earlyDouble137=true;
 }
 int WallIntent137(int side,int v,bool floor,float speed){
   int intent=Motion133.Wall(axis,side,v,floor,speed);
   if(side!=0&&!floor&&axis*side>=0&&(speed<=0||grip)&&Has(39))return 2;
   return intent;
 }
}
}
