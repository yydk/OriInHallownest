using UnityEngine;
using System.Collections;
namespace OriHall {
public partial class Bridge {
 // The pooled boss add is the spawner itself. Only Activate gives it
 // a hurtbox, enables contact damage and begins Chase. ZERO HP plays
 // a special death and recycles the very same health component.
 void Balloon102(On.SetDamageHeroAmount.orig_OnEnter orig,SetDamageHeroAmount a){
   if(enabledOri&&a.Owner&&a.Fsm!=null&&a.Fsm.Name=="Control"&&a.State.Name=="Activate"&&
      a.Owner.name.StartsWith("Parasite Balloon Spawner")&&a.damageDealt.Value>0){
     var h=a.Owner.GetComponent<HealthManager>();
     if(h&&h.hp<=0&&!h.isDead){
       h.hp=1;
     }
   }
   orig(a);
 }
 PlayMakerFSM spa102;
 void Spring102(On.HutongGames.PlayMaker.Actions.SendEventByName.orig_OnEnter orig,HutongGames.PlayMaker.Actions.SendEventByName a){
   if(enabledOri&&a.Owner&&a.Fsm!=null&&a.Fsm.Name=="Spa Region"&&a.State.Name=="Healing"&&a.sendEvent.Value=="START HEAL"){
     var f=FSMUtility.LocateFSM(a.Owner,"Spa Region");
     if(f&&spa102!=f){spa102=f;StartCoroutine(Recover102(f));}
   }
   orig(a);
 }
 IEnumerator Recover102(PlayMakerFSM f){
   float next=Time.time;
   // Native Heal HP still fills the underlying masks. Only supplement
   // capacity above those masks, so the same tick never heals twice.
   int previous=PlayerData.instance.health;
   while(enabledOri&&f&&f==spa102&&f.isActiveAndEnabled&&hero&&!hero.cState.dead&&!hero.cState.transitioning){
     string s=f.ActiveStateName;
     if(s!="Healing"&&s!="Heal Pause"&&s!="Stay")break;
     if(Time.time>=next&&!GameManager.instance.isPaused){
       var p=PlayerData.instance;
       if(previous>=BaseMasks&&p.health>=BaseMasks&&!FullHealth&&!Joni83)HealMask();
       previous=p.health;
       if(energy<pool){energy=Mathf.Min(pool,energy+1);energyFlash=Time.time+.24f;}
       next=Time.time+.7f;
     }
     yield return null;
   }
   if(spa102==f)spa102=null;
 }
}
}
