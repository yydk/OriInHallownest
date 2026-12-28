using System;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Only the compatibility profile uses the Knight's estimated apex.
 // The common combo dispatcher has already applied this step's gravity.
 float JumpVelocity146(HeroController h,float dt,bool air,float gravity){
   float lift=Mathf.Sqrt(2*Gravity*KnightApex84(h,dt,air)/JumpUnit85);
   if(air)lift=Mathf.Max(Source62.DoubleStrength+.6f,lift);
   return lift*1.025f*JumpUnit85*tune138[air?Tune138.AirJumpPower:Tune138.JumpPower]-gravity*dt*.5f;
 }
 float KnightApex84(HeroController h,float dt,bool wings){
   float dv=-Physics2D.gravity.y*h.DEFAULT_GRAVITY*dt;
   float v=h.JUMP_SPEED*(wings?1.1f:1)-dv;
   if(dv<=0||v<=0)return Source62.JumpHeight*JumpUnit85;
   int more=Mathf.FloorToInt(v/dv);
   int steps=wings?h.DOUBLE_JUMP_STEPS-3:h.JUMP_STEPS+1;
   return dt*((steps+more)*v-dv*more*(more+1)*.5f);
 }

 // Compatibility uses one path length for the two native dash phases.
 // Split it using the initial clips. A later change of end clip consumes
 // only the remaining share. The local speed is still tracked for cancels.
 float startRatio146,startSpan146,endSpan146;
 float DashSpan146(bool end){
   float len=end?DashEnd144:DashStart144;
   return DashRoot146(len,end)-DashRoot146(0,end);
 }
 void BeginDash146(){
   startSpan146=DashSpan146(false);
   endSpan146=DashSpan146(true);
   float length=Mathf.Abs(startSpan146)+Mathf.Abs(endSpan146);
   startRatio146=length>.0001f?Mathf.Abs(startSpan146)/length:1f;
 }
 float TravelDash146(float next,float duration,float dt){
   float span=endingDash135?endSpan146:startSpan146;
   float part=endingDash135?1f-startRatio146:startRatio146;
   float step=Mathf.Abs(span)>.0001f?(RootPos144(next)-RootPos144(dashAge))/span:(next-dashAge)/duration;
   float distance=(dashInAir?Source62.AirDash:Source62.GroundDash)*DashUnit85*travelScale*tune138[Tune138.DashDistance];
   return dashFace*(distance*part)*step/dt;
 }
}
}
