using System;
using UnityEngine;
namespace OriHall {
 internal struct Cycle134 {
   internal int next;
   internal long flags;
   internal void Refresh(long active){flags=active;}
   internal int Take(){
     while(next<52){
       int i=next++;
       if((flags&(1L<<i))!=0)return (i+1)*10;
     }
     return 0;
   }
 }
 internal static class Physics134 {
   internal static float Horizontal(float speed,float intent,float accel,float brake,float limit,float dt){
     float target=intent*limit,cap=Math.Abs(target),delta=Math.Sign(intent)*(accel*dt);
     if(delta>0&&speed<cap)speed=Math.Min(cap,speed+delta);
     else if(delta<0&&speed>-cap)speed=Math.Max(-cap,speed+delta);
     float step=brake*dt*(speed>0?1:-1);
     if(Math.Sign(target)!=Math.Sign(speed))cap=0;
     return speed>cap?Math.Max(cap,speed-step):speed< -cap?Math.Min(-cap,speed-step):speed;
   }
   internal static float Gravity(float y,float g,float max,float dt){
     return Math.Min(y,Math.Max(-max,y-g*dt));
   }
   internal static float Release(float y,ref float budget,float step){
     float change=Math.Min(budget,step);budget-=change;return y-change;
   }
   internal static float JumpSquared(float height,float gravity){return (height+height)*gravity;}
   internal static float Launch(float y,float boost,float speed){return speed+(1-y*y)*boost;}
   internal static float Recovery(float age,float duration,float start,float length){return (age-start*duration)/length;}
   internal static float Bash(float axis,float speed){return axis*speed;}
   internal static float Aim(float value,float multiplier){return value*multiplier;}
   internal static float ReturnSpeed(float speed,float dt,float gain,float cap){
     return speed<cap?Math.Min(cap,speed+dt*gain):speed;
   }
   internal static float DashClock(float t,float dt){return t>0?t-dt:t;}
   internal static float DashEnd(int dir,float speed){return dir*speed;}
   internal static float DashScale(float distance,float offset,float predicted){
     return Math.Max(0,(distance-offset)/predicted);
   }
   internal static float DashRoot(float velocity,float scale){return velocity*scale;}
   internal static float Deflect(float speed,float axis){return axis*Math.Max(15,speed);}
   internal static float Spear(float value,float phase){return value+(0-value)*Math.Min(1,Math.Max(0,phase));}
   internal static float WallGravity(float g,float multiplier){return g*multiplier;}
   internal static float WallCap(float cap,float max){return Math.Min(cap,max);}
   internal static float Scale(float value,float goal,float t){return value+(goal-value)*Math.Min(1,Math.Max(0,t));}
   internal static float SpinBrake(float speed,float dt,float brake){return Math.Max(0,speed-dt*brake);}
   internal static float Stomp(float speed){return -speed;}
   internal static float Anticipate(float speed,float time){return speed*time;}
   internal static float Fallen(float from,float y){return from-y;}
   internal static float Friction(float speed,float original,float unit,float force,float dt){
     if(speed==0||Math.Sign(speed)!=Math.Sign(original))return speed;
     float v=speed-(dt*force)*unit;
     return speed>0?Math.Max(0,v):Math.Min(0,v);
   }
 }
 internal static class Blend134 {
   internal static float Simple(float time,float length){
     return length<=0?1:Math.Min(1,Math.Max(0,time/length));
   }
   internal static float Source(int state,float time,float enter){
     return state==0?1:state==1?1-Simple(time,enter):0;
   }
   internal static float Target(int state,float time,float exit){
     return state==4?1:state==3?Simple(time,exit):0;
   }
   internal static int Nodes(float[] keys,float x,bool nearest,out float w,float[][] curves=null){
     w=1;if(x<=keys[0]||float.IsNaN(x))return 0;
     int hi=1;
     while(hi<keys.Length&&x>keys[hi])hi++;
     if(hi==keys.Length)return hi-1;
     float p=(x-keys[hi-1])/(keys[hi]-keys[hi-1]);
     if(curves!=null&&curves[hi-1]!=null)p=SourceCurves.At(curves[hi-1],p);
     if(nearest||p==0)return p<=.5f?hi-1:hi;
     w=p;return hi;
   }
 }
}
