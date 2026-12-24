using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // The vanilla TinkEffect spawns this sound + spark after it calls Recoil.
 // Ori owns the sword's direction, rebound and knockback. Keep just the
 // contact effect and suppress the native duplicate for our own blade.
 GameObject spikeTink80;
 bool touchedSpike80;
 void SpikeTrigger80(On.TinkEffect.orig_OnTriggerEnter2D orig,TinkEffect t,Collider2D other){
   if(enabledOri&&ready&&other!=null&&other.GetComponent<NailPulse81>()!=null){
     // Keep switches listening for TINK events. The native callback includes
     // knight recoil and a second spark, both handled by Ori at contact.
     if(t.fsm!=null&&t.sendDirectionalFSMEvents){
       var vars=other.GetComponent<PlayMakerFSM>().FsmVariables;
       int dir=DirectionUtils.GetCardinalDirection(vars.FindFsmFloat("direction").Value);
       t.fsm.SendEvent(dir==0?"TINK RIGHT":dir==1?"TINK UP":dir==2?"TINK LEFT":"TINK DOWN");
     }
     if(t.fsm!=null&&t.sendFSMEvent)t.fsm.SendEvent(t.FSMEvent);
     return;
   }
   orig(t,other);
 }
 void SpikeSound80(Collider2D c,Vector2 contact){
   if(touchedSpike80)return;
   var tink=c.GetComponentInParent<TinkEffect>();
   if(tink!=null&&tink.blockEffect!=null)spikeTink80=tink.blockEffect;
   if(spikeTink80==null){
     foreach(var t in Resources.FindObjectsOfTypeAll<TinkEffect>()){
       if(t.blockEffect==null)continue;
       var d=t.GetComponent<DamageHero>();
       if(d!=null&&d.hazardType==2||t.blockEffect.name=="Block Hit v2"){spikeTink80=t.blockEffect;break;}
     }
   }
   touchedSpike80=true;
   if(spikeTink80==null){AtSound("oriSwordHit.oriHitSurface",contact,.35f,.07f);return;}
   Vector2 normal=Center-contact;
   var obj=spikeTink80.Spawn(new Vector3(contact.x,contact.y,.002f),Quaternion.Euler(0,0,Mathf.Atan2(-normal.y,-normal.x)*Mathf.Rad2Deg));
   if(obj==null)return;
   var s=obj.GetComponent<AudioSource>();
   if(s!=null){
     s.pitch=Random.Range(.85f,1.15f);
     if(!s.isPlaying&&s.clip!=null)s.Play();
   }
 }
}
}
