using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // Share the real cooldown with HeroDash, including pauses, transfers and
 // F6. HeroController.Update owns its countdown and FlashShadowRecharge.
 static readonly FieldInfo shadeClock82=typeof(HeroController).GetField("shadowDashTimer",
   BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance);
 readonly HashSet<int> sharpHits82=new HashSet<int>();
 bool shadeActive82,sharpActive82;
 HeroController recharging82;
 AudioSource shadowSound82;
 float shadowFlash82=-100;

 void InstallShade82(){
   On.HealthManager.IsBlockingByDirection+=Cap90;
   On.HealthManager.Hit+=SharpHit82;
   On.SpriteFlash.FlashShadowRecharge+=ShadowReady82;
   On.HutongGames.PlayMaker.Actions.AudioPlay.OnEnter+=RechargeVoice82;
 }
 void ReleaseShade82(){
   StopShade82();
   On.HealthManager.IsBlockingByDirection-=Cap90;
   On.HealthManager.Hit-=SharpHit82;
   On.SpriteFlash.FlashShadowRecharge-=ShadowReady82;
   On.HutongGames.PlayMaker.Actions.AudioPlay.OnEnter-=RechargeVoice82;
 }
 static float RemainingShade82(HeroController h){
   return shadeClock82==null?float.PositiveInfinity:(float)shadeClock82.GetValue(h);
 }
 internal float ShadeTint82{
   get{
     if(shadeActive82)return 1f;
     // SpriteFlash.FlashShadowRecharge: .01 rise, .01 hold, .35 fall.
     float t=Time.time-shadowFlash82;
     if(t<0||t>=.37f)return 0;
     return .75f*Mathf.Clamp01(Mathf.Min(t/.01f,(.37f-t)/.35f));
   }
 }
 void ShadowVoice82(AudioClip clip,float volume){
   if(clip==null)return;
   if(shadowSound82==null){
     var go=new GameObject("Ori | Shade Cloak");
     go.transform.SetParent(transform,false);
     shadowSound82=go.AddComponent<AudioSource>();shadowSound82.playOnAwake=false;
     shadowSound82.spatialBlend=0;
   }
   var source=hero.GetComponent<AudioSource>();
   if(source!=null)shadowSound82.outputAudioMixerGroup=source.outputAudioMixerGroup;
   shadowSound82.PlayOneShot(clip,volume);
 }
 void RechargeVoice82(On.HutongGames.PlayMaker.Actions.AudioPlay.orig_OnEnter orig,HutongGames.PlayMaker.Actions.AudioPlay play){
   // Recharge Effect directs its one-shot to the muted Knight. Mirror only
   // that action with its authored clip, mixer and volume at the same frame.
   // The second sound is an animation event. It can fall one frame after
   // HeroController fires the ready flash and clears the cooldown.
   if(enabledOri&&ready&&hero!=null&&play.Owner==hero.shadowRechargePrefab){
     var go=play.Fsm.GetOwnerDefaultTarget(play.gameObject);
     var source=go!=null?go.GetComponent<AudioSource>():null;
     if(source!=null&&source.mute&&play.oneShotClip!=null)
       ShadowVoice82(play.oneShotClip.Value as AudioClip,play.volume.IsNone?1:play.volume.Value);
   }
   orig(play);
 }
 void ShadowReady82(On.SpriteFlash.orig_FlashShadowRecharge orig,SpriteFlash flash){
   if(hero!=null&&recharging82==hero&&flash.gameObject==hero.gameObject&&RemainingShade82(hero)<=0){
     recharging82=null;
     if(enabledOri&&ready)shadowFlash82=Time.time;
   }
   orig(flash);
 }
 bool StartShade82(HeroController h){
   if(!AllowsShade87(PlayerData.instance)||!PlayerData.instance.GetBool("hasShadowDash")||RemainingShade82(h)>0)return false;
   shadeClock82.SetValue(h,h.SHADOW_DASH_COOLDOWN);
   recharging82=h;shadeActive82=h.cState.shadowDashing=true;
   sharpHits82.Clear();
   // Set Sharp Shadow Damage already maintains the real nail damage on
   // this attack. Let damages_enemy deliver AttackTypes.SharpShadow.
   sharpActive82=Charm83(16)&&h.sharpShadowPrefab!=null;
   if(sharpActive82)h.sharpShadowPrefab.SetActive(true);
   ShadowVoice82(sharpActive82?h.sharpShadowClip:h.shadowDashClip,1);
   var p=h.transform.position;
   if(h.shadowdashBurstPrefab!=null){
     var burst=h.shadowdashBurstPrefab.Spawn(p+new Vector3(-dashFace*5.21f,-.58f,.00101f));
     if(burst!=null){
       Vector3 s=burst.transform.localScale;s.x=-dashFace*1.919591f;burst.transform.localScale=s;
     }
   }
   if(h.shadowRingPrefab!=null)h.shadowRingPrefab.Spawn(p);
   if(h.shadowRechargePrefab!=null){
     h.shadowRechargePrefab.SetActive(true);
     var f=FSMUtility.LocateFSM(h.shadowRechargePrefab,"Recharge Effect");
     if(f!=null)f.SendEvent("RESET");
   }
   ShadeParticles82(h,true);
   // 1.5.12620 uses a controller on the player, including inactive children.
   // Use the same clip and vibration settings as HeroController.HeroDash.
   var vibration=h.GetComponentInChildren<HeroVibrationController>(true);
   if(vibration)vibration.PlayShadowDash();
   return true;
 }
 static void ShadeParticles82(HeroController h,bool on){
   var obj=h.shadowdashParticlesPrefab;
   if(obj==null)return;
   var ps=obj.GetComponent<ParticleSystem>();
   if(ps!=null){var emission=ps.emission;emission.enabled=on;}
 }
 void StopShade82(){
   if(!shadeActive82)return;
   shadeActive82=false;
   if(hero!=null){
     if(hero.cState!=null)hero.cState.shadowDashing=false;
     if(sharpActive82&&hero.sharpShadowPrefab!=null)hero.sharpShadowPrefab.SetActive(false);
     ShadeParticles82(hero,false);
   }
   sharpActive82=false;
 }
 HealthManager capTarget90;
 bool Cap90(On.HealthManager.orig_IsBlockingByDirection orig,HealthManager victim,int dir,AttackTypes kind){
   if(capTarget90&&victim==capTarget90){
     var f=FSMUtility.LocateFSM(victim.gameObject,"Shroom Brawler");
     if(f&&f.isActiveAndEnabled){
       var state=f.ActiveStateName;
       if(state=="Smash Antic"||state=="Smashing")return true;
       if(state=="Idle"||state.StartsWith("Return")||state=="Bounce"||state=="Smash Recover"||state.StartsWith("Turn")||state.StartsWith("Spit")||state=="Set Wait Time"||state=="Change Movement")return false;
     }
   }
   return orig(victim,dir,kind);
 }
 void SharpHit82(On.HealthManager.orig_Hit orig,HealthManager victim,HitInstance hit){
   if(enabledOri&&Practice&&Ally95(victim))return;
   if(enabledOri&&Practice&&victim&&hit.Source&&(hit.Source==bladeSource||hit.Source==powerSource||hit.Source==beamSource83)&&victim.name.StartsWith("Mushroom Brawler")){
     var previous=capTarget90;capTarget90=victim;
     try{orig(victim,hit);}finally{capTarget90=previous;}
     return;
   }
   if(spar89&&victim==spar89){HitZote89(hit);return;}
   if(enabledOri&&Practice&&hit.DamageDealt>0&&RescueIntro89(victim)){
     int cap=victim.hp-1;
     if(cap<=0)return;
     if(hit.DamageDealt*hit.Multiplier>cap){hit.DamageDealt=cap;hit.Multiplier=1;}
   }
   if(!sharpActive82||hero==null||hit.Source!=hero.sharpShadowPrefab){orig(victim,hit);return;}
   // Multiple colliders on one body still represent one dash contact.
   // Respect the same dormant encounter exclusions as Ori's sword.
   if(!CombatActive80(victim)||!sharpHits82.Add(victim.GetInstanceID()))return;
   BeforeHit80(victim.gameObject);
   hit.DamageDealt=Mathf.Max(1,Mathf.RoundToInt(Nail84*Ratio84(Hit81.Sharp)));
   orig(victim,hit);
 }
}
}
