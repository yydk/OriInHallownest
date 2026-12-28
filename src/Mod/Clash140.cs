using UnityEngine;
using HutongGames.PlayMaker;

namespace OriHall {
public partial class Bridge {
 // NailSlash.FixedUpdate enables Clash Tink at step 1 and disables it at 5.
 // Count physics ticks, not rendered frames or elapsed real time during hitstop.
 const int ClashTicks140=4;
 PolygonCollider2D clash140;
 int remaining140;
 bool hammerClash140;
 FsmFloat direction140;
 float priorDirection140,attackAngle140;
 Vector3 priorScale140;
 bool waitingForRecover140;
 HeroController parrier140;
 int parrySword140;

 void InstallClash140(){
   On.HeroController.NailParry+=Parried140;
   On.HeroController.NailParryRecover+=Recover140;
 }
 void RemoveClash140(){
   ClearClash140();
   On.HeroController.NailParry-=Parried140;
   On.HeroController.NailParryRecover-=Recover140;
 }
 void ClearClash140(){
   CloseClash140();
   waitingForRecover140=false;parrier140=null;parrySword140=0;
 }
 void CloseClash140(){
   // A real Knight attack owns its own collider and direction.
   if(clash140){
     bool knightOwns=hero&&hero.cState!=null&&hero.cState.attacking;
     if(!knightOwns)clash140.enabled=false;
     clash140.transform.localScale=priorScale140;
     if(!knightOwns&&direction140!=null&&direction140.Value==attackAngle140)direction140.Value=priorDirection140;
   }
   direction140=null;clash140=null;remaining140=0;
 }
 void StepClash140(){
   if(remaining140==0)return;
   if(--remaining140==0||!isActiveAndEnabled||!enabledOri||!ready||!clash140||!clash140.enabled||
      !hero||hero.cState==null||hero.cState.dead||hero.cState.transitioning||
      hero.cState.attacking||(hammerClash140?skill!=Skill.Smash:swing==null))CloseClash140();
 }
 // Only the passive Tinker polygon. The enemy's Trigger2dEventLayer reads
 // direction from its parent. Never start a Knight swing or a second damage hit.
 void OpenClash140(bool heavy,bool up,bool down,int face,bool alternate,float reach){
   CloseClash140();
   if(!isActiveAndEnabled||!hero||!enabledOri||!ready||hero.cState==null||hero.cState.attacking||hero.cState.dead||hero.cState.transitioning)return;
   NailSlash slash=up?hero.upSlash:down?hero.downSlash:alternate?hero.alternateSlash:hero.normalSlash;
   if(!slash||!slash.gameObject.activeInHierarchy)return;
   var child=slash.transform.Find("Clash Tink");
   if(!child||child.gameObject.layer!=16||!child.gameObject.activeInHierarchy)return;
   var shape=child.GetComponent<PolygonCollider2D>();
   if(!shape||shape.enabled||!shape.isTrigger)return;
   var f=FSMUtility.LocateFSM(slash.gameObject,"damages_enemy");
   var direction=f?f.FsmVariables.FindFsmFloat("direction"):null;
   if(direction==null)return;
   var scale=slash.transform.localScale;
   if(Mathf.Abs(scale.x)<.001f||Mathf.Abs(scale.y)<.001f)return;
   priorScale140=child.localScale;
   direction140=direction;priorDirection140=direction.Value;
   attackAngle140=up?90f:down?270f:face>0?0f:180f;
   direction.Value=attackAngle140;
   // A previous Knight swing may already have scaled the parent for reach charms.
   // Scale the passive child only. Do not change the slash renderer or damage shape.
   var normal=slash.scale;
   if(Mathf.Abs(normal.x)>.001f&&Mathf.Abs(normal.y)>.001f)
     child.localScale=Vector3.Scale(priorScale140,new Vector3(reach*normal.x/scale.x,reach*normal.y/scale.y,1));
   clash140=shape;hammerClash140=heavy;remaining140=ClashTicks140;
   shape.enabled=true;
 }
 // Receive success only from the enemy FSM. Leave i-frames, hitstop, recoil,
 // sound and sparks to the game's own NailParry and direction branches.
 void Parried140(On.HeroController.orig_NailParry orig,HeroController h){
   orig(h);
   if(h!=hero||!clash140||!clash140.enabled||remaining140<=0)return;
   parrySword140=hammerClash140||swing==null?0:SwordData135(false);
   waitingForRecover140=parrySword140!=0;
   parrier140=waitingForRecover140?h:null;
   Note("Native parry "+(hammerClash140?"hammer":"sword")+" direction="+attackAngle140+" step="+(ClashTicks140+1-remaining140));
 }
 void Recover140(On.HeroController.orig_NailParryRecover orig,HeroController h){
   orig(h);
   if(!waitingForRecover140||h!=parrier140||h!=hero)return;
   int source=parrySword140;
   waitingForRecover140=false;parrier140=null;parrySword140=0;
   if(!isActiveAndEnabled||!enabledOri||!ready||h.cState==null||h.cState.dead||h.cState.transitioning)return;
   // The native callback resets the nail cooldown. Do the equivalent for
   // this swing only, preserving an input queued during the freeze.
   // 145/146 use per-source cooldowns. Only retire clocks registered by
   // the successful sword. Never clear a hammer clock or the input buffer.
   if(source==0||swing!=null&&SwordData135(false)!=source)return;
   for(int i=moveClocks135.Count-1;i>=0;i--)
     if(moveClocks135[i].source==source)moveClocks135.RemoveAt(i);
   linkAt=0;
   if(swing!=null){
     bool buffered=queued;
     EndSword(false);
     queued=buffered;
   }
 }
 // The enemy's blade must not also be treated as its owner's body via
 // GetComponentInParent<HealthManager>. Deflected projectiles are separate.
 static bool EnemyBlade140(Collider2D c){
   return c.gameObject.layer==22&&c.isTrigger&&!c.GetComponent<HealthManager>()&&
     c.GetComponentInParent<HealthManager>()!=null;
 }
}
}