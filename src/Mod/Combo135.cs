using System.Collections.Generic;
namespace OriHall {
public partial class Bridge {
 // Only register clocks for an actual EnterMove. The rule target and the
 // source component can differ. Each clock waits for its own source to finish.
 struct MoveClock135 {
   public int source,target;
   public float left;
   public bool landing;
 }
 readonly List<MoveClock135> moveClocks135=new List<MoveClock135>(16);
 void PutClock135(int source,int target,float duration,bool landing){
   if(duration<=0)return;
   var add=new MoveClock135{source=source,target=target,left=duration,landing=landing};
   for(int i=0;i<moveClocks135.Count;i++){
     var old=moveClocks135[i];
     if(old.source==source&&old.target==target){moveClocks135[i]=add;return;}
   }
   moveClocks135.Add(add);
 }
 void RegisterMove135(int component,float ratio){
   int target;float delay;bool landing;
   float self=Data135.Cooldown(component,out target,out delay,out landing);
   PutClock135(component,component,self*ratio,false);
   if(target>0)PutClock135(component,target,delay*ratio,landing);
 }
 bool OnCooldown135(int component){
   for(int i=0;i<moveClocks135.Count;i++)
     if(moveClocks135[i].target==component)return true;
   return false;
 }
 static int HammerId135(bool air,int up,int step){
   if(up<0)return air?19347:19606;
   if(up>0)return air?19478:19223;
   return air?(step==0?19548:step==1?19285:19319):(step==0?19254:step==1?19531:19344);
 }
 internal static bool Expired135(ref float remaining,float dt,bool finished,bool landingRule,bool reset){
   if(finished)remaining-=dt;
   return remaining<=0||landingRule&&reset;
 }
 void UpdateClocks135(float dt,bool landed){
   if(moveClocks135.Count==0)return;
   bool reset=landed||(States135()&Data135.ClearLandingRules)!=0;
   int activeSword=swing==null||frame>=swing.end?0:SwordData135(false);
   int activeHammer=0;
   if(skill==Skill.Smash&&hammer!=null&&hammerStep>=0&&
       (castTime<prep+hammer.length||hammerDown&&castAir&&!castReleased))
     activeHammer=HammerId135(castAir,hammerUp?1:hammerDown?-1:0,hammerStep);
   for(int i=moveClocks135.Count-1;i>=0;i--){
     var c=moveClocks135[i];
     if(Expired135(ref c.left,dt,c.source!=activeSword&&c.source!=activeHammer,c.landing,reset))
       moveClocks135.RemoveAt(i);
     else moveClocks135[i]=c;
   }
 }
 // Resolve the requested component before committing an interruption.
 int NextSword135(bool ground,out int index){
   index=-1;
   if(queuedDir>0)return ground?19297:19191;
   if(queuedDir<0)return ground?19906:22314;
   bool advance=swing!=null&&chain>=0&&chain+1<5&&
     (ground?swing==groundChain[chain]:swing==airChain[chain]||swing==juggle);
   if(direction144==2)advance=false;
   index=advance?chain+1:0;
   if(!ground&&(swing==upper||swing==airUp)&&direction144!=2&&!OnCooldown135(19435))return 19435;
   // Chained transition fails its own CanExecute/cooldown before fallback.
   if(advance&&OnCooldown135((ground?groundComponents135:airComponents135)[index]))index=0;
   return (ground?groundComponents135:airComponents135)[index];
 }
}
}
