using System;
namespace OriHall {
 public partial class Bridge {
   float grenadeStrength134,healClock134;
   int healPhase134;
   // DamageReceiver caches serialized status components during Awake/Prewarm.
   // For HK's native actors there is no serialized Ori component to reset.
   static int FireSource134(int type){
     return type==57?1:type==15?2:-1;
   }
   static bool BurnStep134(ref float interval,ref float left,float period,float dt){
     interval-=dt;left-=dt;
     if(interval>=0)return false;
     interval=period;return true;
   }
   static bool AllowHit134(float elapsed,float threshold){return elapsed>=threshold;}
   static bool ExpireTurret134(float elapsed,float duration){return elapsed>duration;}
   static bool BurstWindow134(float elapsed,float duration,float wait){return elapsed<duration&&wait<=0;}
   static int BlazePath134(bool quickPress,bool upgradedPress,bool canQuick,bool canFull){
     if(quickPress)return canQuick?1:0;
     if(upgradedPress&&canFull)return 2;
     return upgradedPress&&canQuick?1:0;
   }
   static bool QuickWindow134(float elapsed,float limit){return elapsed<=limit;}
   static float GrenadeStep134(float current,float low,float high,float duration,float dt){
     float step=(high-low)/duration*dt;
     return Math.Abs(high-current)<=step?high:current+(current<high?step:-step);
   }
   static float DrawSpeed134(float elapsed,float from,float to,float duration,float critical){
     return from+(to-from)*Math.Max(0,Math.Min(1,elapsed/(duration+critical)));
   }
   static bool HealWindow134(int phase,float elapsed,float length){
     return phase==1?elapsed>=length:elapsed>length;
   }
   bool FocusEvent134(float dt){
     if(!nativeFocus134)return castTime+.00001f>=healNext;
     healClock134+=dt;
     float limit=healPhase134==0?Wisp.HealStart:healPhase134==1?Wisp.HealRepeat:Wisp.HealTime;
     if(!HealWindow134(healPhase134,healClock134,limit))return false;
     healClock134=0;
     if(healPhase134!=1){healPhase134=1;return false;}
     healPhase134=2;return true;
   }
   bool nativeFocus134;
   bool openedGlide134,flapFromGlide134;
   float wallDouble134,dashWall134;
   static float Climb134(float speed,int direction,float up,float down,float acceleration,float dt){
     float step=dt*acceleration;
     if(direction>0)return Math.Max(0,Math.Min(up,speed+step));
     if(direction<0)return Math.Min(0,Math.Max(-down,speed-step));
     return 0;
   }
   static float FlapGravity134(float gravity,float y,bool fromGlide){
     return gravity*(y>0?(fromGlide?Wisp.FlapGlide:Wisp.FlapRise):Wisp.FlapFall);
   }
   static float WallJumpLock134(float initial,float seconds){return Math.Max(initial,seconds);}
   static bool CanDouble134(int count,float remaining){return count>0&&remaining<=0;}
   static float AfterWall134(float y){return Math.Max(0,y);}
   static bool WantsGlide134(bool held,bool needsRelease,float timer){return held&&!needsRelease&&timer<=0;}
   static float TurretInterval134(bool burstEnd,float delay,float shortDelay,float rate){
     return burstEnd?delay/rate:shortDelay;
   }
   static float Drain134(float step,float rate){return step*rate;}
   // An adjustment replaces the movement settings for this step only.
   // The general movement process consumes them once, before release events.
   static void Settings134(Skill type,bool ground,float unit,ref float accel,ref float brake,ref float top){
     switch(type){
       case Skill.Flap:
         if(!ground){top*=Wisp.FlapSpeed;accel*=Wisp.FlapAccel;brake*=Wisp.FlapDecel;}
         break;
       case Skill.Star:
         accel=(ground?0:30)*unit;brake=(ground?30:10)*unit;top=(ground?0:8)*unit;break;
       case Skill.Blaze:
         // #21053 uses a SpeedSet (acceleration, deceleration, max speed).
         accel=ground?0:5*unit;brake=(ground?60:50)*unit;top=0;break;
       case Skill.Flash:
         accel=0;brake=50*unit;top=(ground?0:5)*unit;break;
       case Skill.Sentry:
         accel=0;brake=50*unit;top=5*unit;break;
       case Skill.Heal:
         if(ground)accel=top=0;
         break;
     }
   }
 }
}
