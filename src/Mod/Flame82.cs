using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // SeinGrenadeAttack 18146, ChargedHandGrenade -> spiritGrenadeCharge 5666.
 // Both particle tracks (15920 and 15806) share a 75-frame, 60 Hz bake.
 // Keep the original build-up. Fade frames 55..74 into 35..54, so that
 // frame 54 advances to 55 at the wrap without restarting either emitter.
 static float FlameFrames82(float age,out int from,out int to){
   float frame=age*60f;
   if(frame<55f){from=to=(int)frame;return 0;}
   float pos=(frame-55f)%20f;
   from=55+(int)pos;to=from-20;
   float t=pos/20f;
   return t*t*(3-2*t);
 }
 void DrawHeldFlame82(float[] data,ref int index,Vector2 hand,float age,float size,float alpha){
   int a,b;
   float mix=FlameFrames82(age,out a,out b);
   // RangedDraw shares a bounded queue with other attacks. A full-strength
   // dominant sample is preferable to dropping half the flame on a busy frame.
   if(index+2*SpiritLight.HitFloats>SpiritLight.HitEnd){
     if(mix>.5f)a=b;
     mix=0;
   }
   // Sample the centre of each frame. Moon45 truncates (age * 60).
   RangedDraw(data,ref index,5666,hand,(a+.5f)/60f,size,0,alpha*(1-mix));
   if(mix>0)RangedDraw(data,ref index,5666,hand,(b+.5f)/60f,size,0,alpha*mix);
 }
}
}
