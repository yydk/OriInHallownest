using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // A sequence of short reversals used to restart the turn, braking and idle
 // clips faster than they could blend in. Keep a continuous step cycle while
 // inputs alternate. Attack direction and motor input still change immediately.
 int gaitSide71,look71;
 float directionAt71=-10,crossAt71=-10,rapidUntil71=-10,heldSide71;
 bool Rapid71{get{return Time.time<rapidUntil71;}}
 void GroundInput71(bool ground){
   if(!ground||swing!=null||dashTime>0||skill!=Skill.None||spell133!=null||crouch||wallFace!=0){
     gaitSide71=look71=0;rapidUntil71=directionAt71=crossAt71=-10;return;
   }
   float now=Time.time;
   if(axis==0){if(now-crossAt71>.12f)rapidUntil71=-10;return;}
   crossAt71=now;
   if(axis!=gaitSide71){
     if(gaitSide71!=0&&now-directionAt71<rig.Duration("RunTurn")+.06f){
       rapidUntil71=now+.26f;turnTime=0;
     }
     gaitSide71=axis;directionAt71=now;heldSide71=0;
   }
   heldSide71+=Time.fixedDeltaTime;
   if(!Rapid71||look71==0||heldSide71>=.075f&&axis*rb.velocity.x>0)look71=axis;
 }
 string gaitNext134;float gaitWeight134;
 void GroundPose71(float speed,ref string key,ref float rate,ref bool loop,ref float clock,ref bool face){
   bool busy=Rapid71;
   if(busy&&look71!=0)face=look71>0;
   float normalized=Mathf.Clamp01(speed/(MaxSpeed*TravelUnit*Stride83));
   float w;
   int hi=Blend134.Nodes(MoonData134.Speed,normalized,false,out w,MoonData134.Remap);
   var list=MoonData134.Gait;
   key=list[Mathf.Max(0,hi-1)];loop=true;
   gaitWeight134=hi>0?w:0;gaitNext134=list[hi];
   // WalkSlow is absent in this host mesh. Retain its phase on Walk.
   float duration=Mathf.Lerp(rig.Duration(key),rig.Duration(gaitNext134),w);
   rate=rig.Duration(key)/Mathf.Max(duration,.001f);
   if(hi<2)rate*=Mathf.Clamp(normalized/.22f,.35f,1);
   if(w>=1){key=gaitNext134;gaitWeight134=0;rate=hi<2?rate:1;}
   if(rig.Current!=key&&MoonData134.Group(rig.Current)=="#move"&&!rig.WaitingTarget145){
     // Draw resets age on a clip change. Keep the phase AND consume this step.
     clock=Mathf.Repeat(rig.CycleTime,1)*rig.Duration(key);
     clock+=Time.deltaTime*rate;
   }
 }
 // Bench motion is rendered relative to the real seat. Never move the player's
 // physics body or change input lock, saving, or the bench's own state machine.
 bool hop71;
 float seatTime71;
 float SeatLift71(){
   if(!hop71||seatTime71>=.49f)return benchLift70;
   float t=Mathf.Clamp01(seatTime71/.49f);
   return Mathf.Lerp(-.16f,benchLift70,t)+.81f*4*t*(1-t);
 }
 void RestPose71(ref string key,ref float clock,ref bool loop){
   float t=seatTime71;
   if(hop71&&t<.47f){key="JumpIdle";clock=rig.Duration(key)*Mathf.Lerp(.06f,.92f,t/.47f);}
   else if(hop71&&t<.78f){key="FallToCrouch";clock=t-.47f;}
   else if(hop71&&t<6.8f){
     key="Crouch";loop=true;
     // Stay in the low, breathing portion of the native crouch cycle.
     clock=rig.Duration(key)*(.225f+.128f*Mathf.Sin((t-.78f)*1.85f));
   }
   else{key="OriSleepLoop";loop=true;}
 }
 bool swordBrake71,shroomStep71;
 static bool Spike71(Collider2D c){
   if(c==null)return false;
   var dmg=c.GetComponent<DamageHero>();
   return dmg!=null&&dmg.isActiveAndEnabled&&dmg.hazardType==2&&dmg.damageDealt>0;
 }
 // NailSlash checks the struck collider itself. DamageHero also marks
 // thorns that hurt on contact but cannot support a downward strike.
 static bool CanBounceOnHazard(Collider2D c){
   var layer=(GlobalEnums.PhysLayers)c.gameObject.layer;
   if(layer!=GlobalEnums.PhysLayers.ENEMIES&&layer!=GlobalEnums.PhysLayers.HERO_ATTACK&&
      layer!=GlobalEnums.PhysLayers.INTERACTIVE_OBJECT)return false;
   var no=c.GetComponent<NonBouncer>();
   return no==null||!no.active;
 }
 static bool HardBounce81(Collider2D c){
   return CanBounceOnHazard(c)&&c.GetComponentInParent<HealthManager>()==null&&
          (Spike71(c)||HardSurface81(c));
 }
 bool Aerial71(Move m){
   return !hero.cState.onGround||m==airUp||m==poke||m==juggle||airMotion!=null;
 }
 void Refresh71(string source){
   if(hitEnemy)return;
   ResetMovement100();
   hitEnemy=true;
 }
 void SpikeCut71(Collider2D c,Move m,Bounds b,Vector2 foot){
   var closest=c.ClosestPoint(b.center);
   if(trailIndex!=4&&trailIndex!=6&&(closest.x-foot.x)*swordFace<-.54f)return;
   if(!ClearLine(b.center,closest,c)||!struck.Add(c.GetInstanceID()))return;
   bool canBounce=CanBounceOnHazard(c);
   if(canBounce||HardSurface81(c))SpikeSound80(c,closest);
   if(NailListener81(c)){
     float angle=m==poke?270f:m==upper||m==airUp?90f:swordFace>0?0f:180f;
     NailContact81(c,closest,angle,SwordDamage81(1));
   }
   if(!canBounce||!Aerial71(m))return;
   Refresh71("spikes");
   ContactResponse135(m);
 }
}
}
