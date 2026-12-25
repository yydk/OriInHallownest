using System;
namespace OriHall {
 // No smoothing history or estimated velocity. Rebase the physics anchor
 // onto the already interpolated Transform followed by CameraTarget.
 internal static class MotionAxes125 {
  // Reject discontinuities as pairs rather than dragging just one of two axes.
  internal static bool Local(float x,float y){
   return x*x+y*y<=2.05f*2.05f;
  }
  // Bound the TOTAL extra visual offset diagonally as well as horizontally.
  // The already accepted walking path is normally inside this radius.
  internal static float Limit(float x,float y){
   const float max=.30f;
   float d=x*x+y*y;
   if(!(d<=2.05f*2.05f))return 0;
   return d<=max*max?1f:max/(float)Math.Sqrt(d);
  }
  internal static float Translate(float foot,float center,float body,float shown,float offset,
                                  float before,double phase,bool paired){
   float physicsCenter=body+offset;
   float drawCenter=shown+offset;
   if(!(Math.Abs(physicsCenter-center)<.42f&&Math.Abs(shown-body)<=2.05f))return foot;
   float x=shown;
   if(paired&&phase>=0&&phase<=1.001){
     float d=body-before;
     if(!(Math.Abs(d)<=2.05f))return foot;
     // When Unity returns a step endpoint instead, interpolate only the
     // last completed step. Never smooth an already interpolated sample.
     if(Math.Abs(shown-body)<.0001f || Math.Abs(shown-before)<.0001f)
       x=before+d*(float)Math.Min(1.0,phase);
   }
   if(x!=shown)drawCenter=x+offset;
   float correction=drawCenter-center;
   if(!(Math.Abs(correction)<=2.05f))return foot;
   // Preserve the original climb reach, clearance and sole-height offsets.
   return foot==center?drawCenter:foot+correction;
  }
 }
}