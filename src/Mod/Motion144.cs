using System;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Inputs here are the mapped horizontal gameplay axis. Do not reinterpret
 // the HK inventory, aiming controls or the compatibility controller.
 float runDelay144;
 bool touchedGround144;
 float RawAxis144(int keys) {
   if(!PadMode93)return keys;
   if(unfocused||setup93||Time.frameCount<=muteThrough93||wheel||Aiming||Key(KeyCode.Q))return 0;
   var d=Gamepad93();
   if(d==null)return 0;
   var bindings=Active93;
   float right=(blocked131&2)!=0?0:d[(InControl.InputControlType)bindings[1]].Value;
   float left=(blocked131&1)!=0?0:d[(InControl.InputControlType)bindings[0]].Value;
   return Mathf.Clamp(right-left,-1,1);
 }
 // #18260 InputCurve. The incoming tangent at .25 and outgoing tangent at .79
 // are infinite. Those two segments are held, not linear interpolation.
 static float RunCurve144(float x) {
   if(x<.25f)return 0;
   if(x>=.8f)return 1;
   if(x>=.79f)return .6f;
   float t0,t1,y0,y1,m0,m1;
   if(x<.55f){
     t0=.25f;t1=.55f;y0=.04f;y1=.2f;m0=m1=.5333333015441895f;
   }else{
     t0=.55f;t1=.79f;y0=.2f;y1=.6f;m0=1.6666667461395264f;m1=2.0833330154418945f;
   }
   double w=(double)t1-t0,r=((double)x-t0)/w;
   double a=2d*y0-2d*y1+((double)m0+m1)*w,b=-3d*y0+3d*y1-(2d*m0+m1)*w;
   return (float)(((a*r+b)*r+m0*w)*r+y0);
 }
 // SeinRun.HandleControllerInput +0x18f, +0x24f..0x447.
 // Only grounded input uses the run curve. The base in-air axis is ternary.
 internal static float RunInput144(float x,bool onFloor,float dt,ref float delay) {
   if(!onFloor)return x<-.4f?-1:x>.4f?1:0;
   float n=RunCurve144(Math.Abs(x));
   if(n==0)delay=1f/15;
   delay=Math.Max(0,delay-dt);
   return n>.6f||delay==0?(x<0?-n:n):0;
 }
 internal static int DashDirection144(float x,int facing) {
   return Math.Abs(x)<Data135.DashForwardStickThreshold?facing:x<0?-1:1;
 }
 // PlatformMovement.fallTime is reset only by floor contact. Loading a
 // scene in mid-air must not manufacture a just-left-floor interval.
 internal static bool GroundSet144(bool seen,float elapsed){return seen&&elapsed<.05f;}
 internal static bool AirDashSpent144(bool air,bool seen,float elapsed){
   return air&&(!seen||elapsed>=Source62.Grace);
 }
}
}
