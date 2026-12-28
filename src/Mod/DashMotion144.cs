using System;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 bool dashBack144,restoreLocal144,finished144;
 float turnClock144,turnSign144,lastDashRoot144,localX144;
 static float Curve144(float[] p,float t) {
   int n=p.Length/4;
   if(t<=p[0])return p[1];
   int j=1;
   while(j<n&&t>=p[4*j])j++;
   if(j==n)return p[4*(n-1)+1];
   int i=j-1;
   double w=(double)p[4*j]-p[4*i],u=((double)t-p[4*i])/w;
   double y=p[4*i+1],z=p[4*j+1],a=p[4*i+3]*w,b=p[4*j+2]*w;
   return (float)((((2*(y-z)+a+b)*u+(3*(z-y)-2*a-b))*u+a)*u+y);
 }
 // Separate from visual turnTime. The elapsed time advances only while
 // SeinRun is active. Releasing the axis does not change its last sign.
 void ReadTurn144(float input){
   if(Math.Abs(input)<.1f)return;
   int sign144=Math.Sign(input);
   if(sign144!=turnSign144){turnSign144=sign144;turnClock144=0;}
 }
 static bool Backward144(float raw,float timer,bool wall){
   // #19529 BackdashEnabled is false only in the neutral-stick branch.
   return Math.Abs(raw)>=Data135.DashForwardStickThreshold&&(wall||timer>=0&&timer<.15f);
 }
 int DashFacing144 {get{return (int)(dashBack144?-dashFace:dashFace);}}
 float DashStart144 {get{return dashBack144?.283333420753479f:DashStart135;}}
 float DashEnd144 {get{return dashBack144?.208333432674408f:DashEnd135;}}
 void SelectEnd144(float horizontal) {
   if(Math.Abs(horizontal)>Data135.DashForwardStickThreshold&&horizontal*DashFacing144<0)
     dashBack144=!dashBack144;
   SetFace(DashFacing144);
 }
 // If the native setter is skipped the local body velocity survives. The
 // additional horizontal root velocity is consumed by one physics step.
 static float Exit144(float underlying,float input,bool forward,int face144,bool blocked,float unit){
   return forward&&!blocked&&Math.Abs(input)>.4f?face144*Data135.DashPostDashSpeed*unit:underlying;
 }
 bool WallAhead144(Bounds b,int dir) {
   return WallRay(b,dir,b.center.y)||WallRay(b,dir,b.min.y+.10f)||WallRay(b,dir,b.max.y-.13f);
 }
 // IsHittingWall uses the contact on the intended side and the sign
 // of the platform velocity. HK obtains side contacts via the existing rays.
 bool HitDashWall144(int dir,float local){
   return dir!=0&&dir*local>=0&&WallAhead144(hull.bounds,dir);
 }
 float Handoff144(float local,float input){
   return Exit144(local,input,!dashBack144,DashFacing144,
      !dashBack144&&Math.Abs(input)>.4f&&HitDashWall144(DashFacing144,local),TravelUnit);
 }
 // ClipAnimation #17233 / resources #23424. Playback and travel both
 // sample the same source time. The actual timeline duration does not change.
 float DashClipClock144(float age){
   return endingDash135&&!dashInAir?age*.8f:age;
 }
 float RootPos144(float age) {return DashRoot146(age,endingDash135);}
 float DashRoot146(float age,bool end) {
   if(end&&!dashInAir)age*=.8f;
   if(!dashBack144){
     string key=end?(dashInAir?"AirDashForwardEnd":"DashForwardEnd"):
                     (dashInAir?"AirDashForwardStart":"DashForwardStart");
     return rig.RootAt(key,age).z;
   }
   // The installer extracts the same root samples from the player's game.
   string backward=end?(dashInAir?"AirDashBackwardsEnd":"DashBackwardsEnd"):
                       (dashInAir?"AirDashBackwardsStart":"DashBackwardsStart");
   return rig.RootAt(backward,age).z;
 }
 float Drive144(float dt,float next) {
   float speed=DashFacing144*(RootPos144(next)-RootPos144(dashAge))/dt;
   if(Math.Abs(speed)>=.01f)lastDashRoot144=speed;
   return Physics134.DashRoot(lastDashRoot144*DashUnit85*travelScale*tune138[Tune138.DashDistance],1);
 }
}
}

