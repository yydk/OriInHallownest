using System;
namespace OriHall {
 // Small independent state records. An air-limit reset and touching ground
 // are different events in MeleeComboMove. Never infer either from a timer.
 internal struct AirHistory133 {
   int applied;
   bool boosted,poked;
   internal bool Enter(int key){
     int mask=1<<key;
     bool enter=(applied&mask)==0;applied|=mask;return enter;
   }
   // The active move may span an air-limit reset. Its exit is newer
   // than that reset, just as lastTimeUsed is written by ExitMove.
   internal void Exit(int key){applied|=1<<key;}
   internal bool Boost(){if(boosted)return false;boosted=true;return true;}
   internal bool Poke(){if(poked)return false;poked=true;return true;}
   // Land is a contact event, not an air-limit refresh. Upward boosts and
   // the other moves' velocity records have independent lifetimes.
   internal void LandOnWall155(){poked=false;}
   internal void Refresh(){applied=0;}
 }
 internal static class Motion133 {
   // SeinLogicCycle permits the glide state on ascent. Only its gravity
   // modifier is gated by falling speed. Jump (230) runs after Glide (180).
   internal static bool AllowsJump(long flags,int zones){
     return (flags&0x244c131L)==0&&(zones&9)==0;
   }
   internal static float JumpClock(bool active,bool previousFloor,float t,float dt){
     if(!active)return t;
     if(t>0)t-=dt;
     return previousFloor?Source62.Grace:t;
   }
   internal static bool CanJump(bool active,float vy,float remaining,bool ceiling,bool restricted){
     return active&&vy<=.0001f&&remaining>0&&!ceiling&&!restricted;
   }
   internal static float GlideGravity(bool performing,float vy,float gravity){
     return performing&&vy<0?gravity*Source62.GlideGravity:gravity;
   }
   // CharacterJumpSustain consumes only the speed that the initiating jump
   // registered. A late air jump does not create a fresh release budget.
   internal static float Sustain(float y,bool held,float unit,float dt,ref float remaining,float gravity=-1){
     if(y<=0){remaining=0;return y;}
     if(!held&&remaining>0){
       y=Physics134.Release(y,ref remaining,Source62.ShortBrake*unit*dt);
     }
     remaining=Math.Max(0,remaining-(gravity<0?Source62.Gravity*unit:gravity)*dt);
     return y;
   }
   internal static float SpearFactor(float time){return 1-Math.Min(1,Math.Max(0,time/Wisp.SpikeCharge));}
   internal static float Jump(bool extra,float unit,float dt){
     float speed=extra?Source62.DoubleStrength:(float)Math.Sqrt(Physics134.JumpSquared(Source62.JumpHeight,Source62.Gravity));
     return unit*(speed+.5f*Source62.Gravity*dt);
   }
   internal static bool Cross(float oldFrame,float frame,int at){
     return (at==0?oldFrame==0:oldFrame+.00001f<at)&&frame+.00001f>=at;
   }
   internal static int Wall(int axis,int side,int v,bool floor,float vy){
     if(side==0||axis*side<0)return 0;
     if(v>0||!floor&&v<0&&axis==side)return 2;
     return !floor&&axis==side&&vy<=0?1:0;
   }
   internal static float Slide(float y,float unit,float dt){
     return Math.Max(-Physics134.WallCap(80,12)*unit,y-Physics134.WallGravity(Source62.Gravity,.5f)*unit*dt);
   }
   internal static bool Near(float dx,float dy,float drive,float unit){
     float d2=dx*dx+dy*dy;
     return drive*dx>0&&d2<=6.25f*unit*unit&&dx*dx>=.49f*d2;
   }
   internal static bool HammerCancel(bool air,int step,bool up,float clock){
     return Data135.Open(Bridge.HammerTimeline135(air,step,up),Data135.Gate.Movement,clock);
   }
 }
 public partial class Bridge {
   AirHistory133 history133;
   float sustain133;
   bool pokeFirst133,applyHammer133;
   bool HorizontalHammer133{get{return skill==Skill.Smash&&castAir&&!hammerUp&&!hammerDown;}}
   bool HammerCancel133{get{return skill==Skill.Smash&&HammerGate135(Data135.Gate.Movement);}}
   void ResetMotion133(){
     terrainSides155=0;
     history133=new AirHistory133();sustain133=0;pokeFirst133=applyHammer133=slowAirAim133=spentAirAim133=false;
   }
 }
}
