using System;
namespace OriHall {
 // ChakramProjectile #21980. SpinHoldMode is off, StayCloseToTarget is on.
 internal static class Chakram134 {
   internal static bool TrySpin(bool upgrade,bool spent,bool previous,bool held){
     return upgrade&&!spent&&held&&!previous;
   }
   internal static bool Contact(int state,bool upgrade,bool released){return state==1&&upgrade&&!released;}
   internal static int EndForward(float distance,float max,float hold){return distance<max?0:hold>0?2:4;}
   internal static float Remaining(float distance,float previous){return distance-previous;}
   internal static float StartSpeed(bool wall,float current,float start){return wall?0:Math.Max(current,start);}
   internal static float Follow(float range){return range>Wisp.StarNear?0:range>1?Wisp.FollowSpeed:range>.1f?2:0;}
   internal static bool Expire(ref float remaining,float dt){remaining-=dt;return remaining<=0;}
 }
}
