using System;
using System.Collections.Generic;
using System.Reflection;
using MonoMod.Cil;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 int BaseMasks{get{return PlayerData.instance==null?5:Mathf.Max(1,PlayerData.instance.maxHealth);}}
 int MaxLife{get{return Joni83?JoniCap83:NormalCap83;}}
 int bonusSpent;
 int Spare{get{return Mathf.Max(0,Extra83-bonusSpent);}}
 // Ori stores ten points per cell. Keep the actual remaining health here,
 // independently of the whole masks needed by HK for damage and death.
 float life99,blue99,excess;
 int masks99,temp99;
 PlayerData owner99;
 bool converted99;
 bool receiving;
 HealthManager attacker;
 static float Points99(float value){return Mathf.Round(value*10f)*.1f;}
 static int Masks99(float amount){return Mathf.CeilToInt(amount-.00001f);}
 void ResetLife99(){owner99=null;bonusSpent=0;excess=0;}
 int Green99(PlayerData p){
   return p.health<=0?0:Mathf.Min(MaxLife,p.health+Spare+(Joni83?p.healthBlue:0));
 }
 void ReadLife99(){
   var p=PlayerData.instance;
   if(p==null){owner99=null;life99=blue99=0;return;}
   if(portable102&&(LockLife105||growthReady81&&Joni83))TrimLife105(p);
   int g=Green99(p),b=Joni83?0:p.healthBlue;
   if(owner99!=p||converted99!=Joni83){
     owner99=p;converted99=Joni83;life99=g;blue99=b;
   }else{
     // Native lifeblood pickups and charm changes can occur between hits.
     if(g!=masks99)life99=Mathf.Clamp(Points99(life99+(g-masks99)),0,g);
     if(b!=temp99)blue99=Mathf.Clamp(Points99(blue99+(b-temp99)),0,b);
   }
   masks99=g;temp99=b;
 }
 float Life{get{ReadLife99();return life99;}}
 float BlueLife99{get{ReadLife99();return blue99;}}
 bool FullHealth{get{return Life>=MaxLife;}}
 void PayLife(int n){
   var p=PlayerData.instance;
   float current=Life;
   if(n<=0||current<=n)return;
   int used=Mathf.Min(n,Spare);bonusSpent+=used;
   if(Joni83)p.healthBlue=Mathf.Max(0,p.healthBlue-(n-used));
   else if(used<n)p.health=Mathf.Max(1,Mathf.Min(p.health,MaxLife)-(n-used));
   life99=Points99(current-n);masks99=Green99(p);
 }
 void HealMask(){
   if(Joni83)return;
   if(FullHealth){if(Has(34))energy=Mathf.Min(pool,energy+Value84(Hit81.Overflow));return;}
   var p=PlayerData.instance;
   float next=Mathf.Min(MaxLife,Points99(life99+1));
   if(Masks99(next)>masks99){
     if(p.health<Mathf.Min(BaseMasks,MaxLife))hero.AddHealth(1);
     else if(bonusSpent>0&&Extra83>0)bonusSpent--;
   }
   masks99=Green99(p);life99=Mathf.Min(masks99,next);
 }
 void GainEnergy(float amount){
   if(Has(34)&&energy+amount>pool&&!FullHealth){
     excess+=energy+amount-pool;
     if(excess>=1){excess-=1;HealMask();}
   }
   energy=Mathf.Min(pool,energy+amount);
 }
 static float Combine87(float factor,float bonus,bool add){
   return add?factor+(bonus-1):factor*bonus;
 }
 float AttackFactor(HealthManager target,float category=1){
   int rule=damage81.stacking;
   bool add=rule!=0;
   float m=1;
   if(Has(13))m=Combine87(m,Val(13),add);
   if(Has(43)&&Life*2>=MaxLife)m=Combine87(m,Val(43),add);
   if(FuryThreshold83){
     if(Has(28))m=Combine87(m,Val(28),add);
     if(Charm83(6))m=Combine87(m,Add84(Hit81.Fury),add);
   }
   // One roll per contact, independent of how many bonuses are active.
   bool critical=Has(40)&&UnityEngine.Random.value<Val(40);
   if(critical&&rule!=2)m=Combine87(m,Val(40,1),add);
   if(Has(41))m=Combine87(m,Mathf.Lerp(1,Val(41,1),PlayerData.instance.geo/Val(41)),add);
   if(Has(3)&&target!=null){
     var body=target.GetComponent<Rigidbody2D>();
     if(body!=null&&body.gravityScale==0&&body.bodyType!=RigidbodyType2D.Static&&
        Vector2.Distance(target.transform.position,Center)<60&&Physics2D.Raycast(body.position,Vector2.down,1.1f,1<<8).collider==null)
          m=Combine87(m,Val(3),add);
   }
   m=Combine87(m,category,add);
   return critical&&rule==2?m*Val(40,1):m;
 }
 // Only consume custom masks once HK accepted the hit, after charm blocks
 // and native i-frames. Never write extra health or capacity to a save.
 void LoseLife(On.PlayerData.orig_TakeHealth orig,PlayerData pd,int amount){
   if(!receiving||!enabledOri||pd!=PlayerData.instance||amount<=0||amount>=100){orig(pd,amount);return;}
   float m=(Has(13)?Val(13,1):1)*(Has(1)?Val(1,1):1)*(Has(18)?Val(18):1);
   if(Has(4)&&attacker!=null&&tough.ContainsKey(attacker))m*=Val(4,1);
   // WotW: HandleDamageBoostShard, Damage.RoundUpToNextInt, then
   // SeinHealthController.TakeDamage. Round a point, never a whole orb.
   ReadLife99();
   float loss=Mathf.CeilToInt(amount*m*10f-.0001f)*.1f;
   if(Training)loss=Mathf.Min(loss,Mathf.Max(0,life99+blue99-1));
   float nextBlue=Points99(Mathf.Max(0,blue99-loss));
   float nextLife=Points99(Mathf.Max(0,life99-Mathf.Max(0,loss-blue99)));
   int greenLost=masks99-Masks99(nextLife);
   int blueLost=temp99-Masks99(nextBlue);
   int used=Mathf.Min(greenLost,Spare);
   int nativeLoss=greenLost-used+blueLost;
   if(!Joni83&&greenLost>0&&pd.health>MaxLife)pd.health=MaxLife;
   bonusSpent+=used;
   if(nativeLoss>0)orig(pd,nativeLoss);
   masks99=Green99(pd);temp99=Joni83?0:pd.healthBlue;
   life99=Mathf.Min(masks99,nextLife);blue99=Mathf.Min(temp99,nextBlue);
   if(loss>0&&Charm83(3)){GainEnergy(Value84(Hit81.Grub));energyFlash=Time.time+.28f;}
 }
 void Retaliate(HealthManager source,float lost){
   if(!Has(35)||source==null||source.hp<=0||source.isDead)return;
   var p=(Vector2)source.transform.position;
   if((p-Center).sqrMagnitude>30.25f)return;
   // Thorn activates on real contact damage only. Do not recursively reflect spells.
   float damage=Mathf.Max(Val(35,1),lost*10*Val(35));
   HitSkill(source,Center,p,damage,Skill.Flash,(p-Center).normalized,true,false,Hit81.Thorn);
   Pulse(Center,2.5f,.22f,Skill.Flash,14);
 }
 static readonly BindingFlags member=BindingFlags.NonPublic|BindingFlags.Instance;
 static readonly FieldInfo battle=typeof(HealthManager).GetField("battleScene",member),
  special=typeof(HealthManager).GetField("unlockBossScene",member),
  killTo=typeof(HealthManager).GetField("sendKilledToName",member);
 static bool NormalEnemy(HealthManager h){
   if(h==null||h.hasSpecialDeath||h.GetComponent<DamageHero>()==null||h.gameObject.layer==22||
      battle==null||battle.GetValue(h)as GameObject!=null||special==null||special.GetValue(h)as UnityEngine.Object!=null||
      killTo==null||!string.IsNullOrEmpty(killTo.GetValue(h)as string))return false;
   string room=h.gameObject.scene.name??"";
   if(room.StartsWith("GG_")||room.Contains("Colosseum")||room.Contains("Final_Boss"))return false;
   return !h.name.Contains("Boss")&&!h.name.Contains("Shade")&&!h.name.Contains("Hollow Shade");
 }
 // Return the live value to the native loader without clearing the permanent
 // table, breakables, event flags, Geo rocks, or other rooms' bench state.
 readonly HashSet<PersistentBoolItem> revived=new HashSet<PersistentBoolItem>();
 void SavePersistence(On.PersistentBoolItem.orig_SaveState orig,PersistentBoolItem item){
   if(revived.Contains(item)){
     var saved=SceneData.instance.FindMyState(item.persistentBoolData);
     // Leaving a revived enemy alive must not erase the old bench flag.
     // A genuine bench reset clears it and naturally ends this exception.
     if(saved!=null&&saved.semiPersistent&&saved.activated)return;
     revived.Remove(item);
   }
   bool permanent=journey70&&loaded70&&!writing70&&!item.semiPersistent&&item.persistentBoolData!=null;
   bool was=permanent&&item.persistentBoolData.activated;
   orig(item);
   if(permanent&&!was&&item.persistentBoolData.activated)Changed103();
 }
 void ReadPersistence(On.PersistentBoolItem.orig_Start orig,PersistentBoolItem item){
   if(!enabledOri||!Has(38)||!item.semiPersistent||!NormalEnemy(item.GetComponent<HealthManager>())){orig(item);return;}
   var d=item.persistentBoolData;
   if(d==null||SceneData.instance==null){orig(item);return;}
   if(string.IsNullOrEmpty(d.id))d.id=item.name;
   if(string.IsNullOrEmpty(d.sceneName))d.sceneName=GameManager.GetBaseSceneName(item.gameObject.scene.name);
   var saved=SceneData.instance.FindMyState(d);
   if(saved==null||!saved.semiPersistent||!saved.activated){orig(item);return;}
   try{
     saved.activated=false;
     orig(item);revived.Add(item);
   }finally{saved.activated=true;}
 }
 // Restrict both adjustments to the original GeoControl.OnEnable call
 // site. Unity may inline Getter, so intercept the iterator it returns.
 bool SwarmActive{get{return enabledOri&&ready&&hero!=null&&!hero.cState.dead&&(Has(8)||Charm83(1));}}
 void SwarmCoin(ILContext il){
   var at=new ILCursor(il);
   if(!at.TryGotoNext(MoveType.After,i=>i.MatchLdstr("equippedCharm_1"),i=>i.MatchCallOrCallvirt<GameManager>("GetPlayerDataBool"))){
     Note("magnet: native charm check not found");return;
   }
   at.EmitDelegate<Func<bool,bool>>(worn=>worn||SwarmActive);
   if(!at.TryGotoNext(MoveType.After,i=>i.MatchCallOrCallvirt<GeoControl>("Getter"))){
     Note("magnet: native getter not found");return;
   }
   at.EmitDelegate<Func<System.Collections.IEnumerator,System.Collections.IEnumerator>>(SwarmStart);
 }
 System.Collections.IEnumerator SwarmStart(System.Collections.IEnumerator routine){
   // The initial yield is just the 1-1.7s departure delay. Flight, pickup,
   // regional exclusions and pooled object lifetime all remain native.
   if(SwarmActive&&(Charm83(1)||rank[8]>0))routine.MoveNext();
   return routine;
 }
 readonly Dictionary<HealthManager,float> tough=new Dictionary<HealthManager,float>();
 void Toughen(HealthManager enemy){
   if(!enabledOri||!Has(4)||enemy==null||enemy.isDead||enemy.hp<=0||tough.ContainsKey(enemy)||!NormalEnemy(enemy))return;
   int before=enemy.hp;
   enemy.hp=Mathf.Max(1,Mathf.RoundToInt(before*Val(4)));
   tough[enemy]=(float)before/enemy.hp;ScaleMeter80(enemy,Val(4));
 }
 void EnemySpawn(On.HealthManager.orig_Start orig,HealthManager enemy){
   orig(enemy);if(enemy==spar89)return;ElderRange88(enemy);Toughen(enemy);Register80(enemy);
 }
 void UndoToughness(){
   foreach(var kv in tough)if(kv.Key!=null&&!kv.Key.isDead&&kv.Key.hp>0){
     kv.Key.hp=Mathf.Max(1,Mathf.RoundToInt(kv.Key.hp*kv.Value));ScaleMeter80(kv.Key,kv.Value);
   }
   tough.Clear();
 }
 static readonly FieldInfo[] loot={typeof(HealthManager).GetField("smallGeoDrops",member),typeof(HealthManager).GetField("mediumGeoDrops",member),typeof(HealthManager).GetField("largeGeoDrops",member)};
 void OnKill(On.HealthManager.orig_Die orig,HealthManager h,float? angle,AttackTypes type,bool ignore){
   if(spar89&&h==spar89){h.hp=Reserve89;return;}
   // ApplyExtraDamage (e.g. a charm cloud) bypasses HealthManager.Hit.
   if(enabledOri&&Practice&&h&&!h.isDead&&h.hp<=0&&RescueIntro89(h)){h.hp=1;return;}
   if(!enabledOri||!ready||hero==null||h==null||h.isDead||!(Has(4)||Has(19)||Has(25))||!NormalEnemy(h)){
     orig(h,angle,type,ignore);return;
   }
   Vector2 point=h.transform.position;
   bool bounty=Has(4)&&tough.ContainsKey(h);
   int extra=Has(19)?(int)Val(19):0;
   int[] original=new int[3];
   for(int j=0;j<3;j++)if(loot[j]!=null){
     original[j]=(int)loot[j].GetValue(h);
     loot[j].SetValue(h,original[j]*(bounty?2:1)+(j==0?extra:0));
   }
   try{orig(h,angle,type,ignore);}finally{
     if(h!=null)for(int j=0;j<3;j++)if(loot[j]!=null)loot[j].SetValue(h,original[j]);
   }
   if(h!=null&&!h.isDead)return;
   tough.Remove(h);
   if(Has(25)){GainEnergy(Value84(Hit81.KillGain));lumina.Burst(point,6,Tint(Skill.Arc),3,.32f);}
 }

}
}
