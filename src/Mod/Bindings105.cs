using System.Collections.Generic;
using UnityEngine;
using Sequence105=On.BossSequenceController;
using Check105=On.FSMUtility.CheckFsmStateAction;
namespace OriHall {
public partial class Bridge {
 // The sequence owns the four flags, including transitions between fights.
 // Never replace permanent upgrades or write the temporary caps to a profile.
 bool releasing105;
 bool LockLife105{get{return portable102&&!releasing105&&BossSequenceController.BoundShell;}}
 bool LockEnergy105{get{return portable102&&!releasing105&&BossSequenceController.BoundSoul;}}
 bool LockNail105{get{return portable102&&!releasing105&&BossSequenceController.BoundNail;}}
 bool LockCharms105{get{return portable102&&!releasing105&&BossSequenceController.BoundCharms;}}
 PlayerData boundOwner105;
 int[] priorCharms105;
 bool priorOver105,removedHeart105;

 void InstallBindings105(){
   Sequence105.ApplyBindings+=Apply105;
   Sequence105.RestoreBindings+=Restore105;
   Sequence105.Reset+=Reset105;
   Check105.OnEnter+=CharmGate105;
   On.PlayerData.EquipCharm+=Equip105;
   On.PlayerData.SetBool+=CharmBool105;
 }
 void ReleaseBindings105(){
   Sequence105.ApplyBindings-=Apply105;
   Sequence105.RestoreBindings-=Restore105;
   Sequence105.Reset-=Reset105;
   Check105.OnEnter-=CharmGate105;
   On.PlayerData.EquipCharm-=Equip105;
   On.PlayerData.SetBool-=CharmBool105;
   ForgetBindings105();
 }
 void ForgetBindings105(){
   boundOwner105=null;priorCharms105=null;priorOver105=removedHeart105=false;
 }
 void Reset105(Sequence105.orig_Reset orig){
   orig();ForgetBindings105();
 }
 void TrimLife105(PlayerData p){
   // The native shell limit adds Fragile Heart. A converted or blue mask
   // can also remain invisible behind a capped counter and absorb lethal hits.
   if(p.health<=0)return;
   int cap=MaxLife;
   if(LockLife105)p.health=Mathf.Min(p.health,cap);
   if(Joni83)p.healthBlue=Mathf.Min(p.healthBlue,Mathf.Max(0,cap-p.health-Spare));
   else if(LockLife105)p.healthBlue=0;
 }
 void Apply105(Sequence105.orig_ApplyBindings orig){
   bool charm=LockCharms105,life=LockLife105,mana=LockEnergy105;
   if(!charm&&!life&&!mana){orig();return;}
   var p=PlayerData.instance;
   bool heart=WearsVoid87(p);
   if(charm&&boundOwner105!=p){
     // HK clears both the list and every equippedCharm_* flag. Keep an
     // independent copy for a save made while the binding is active.
     boundOwner105=p;priorCharms105=p.equippedCharms.ToArray();priorOver105=p.overcharmed;removedHeart105=false;
     UndoToughness();
   }
   orig();
   if(charm){
     if(heart){
       p.equippedCharm_36=true;
       if(!p.equippedCharms.Contains(36))p.equippedCharms.Add(36);
       PlayMakerFSM.BroadcastEvent("CHARM EQUIP CHECK");
     }
     p.CalculateNotchesUsed();navSlot87=-1;
   }
   if(charm||life){ResetLife99();TrimLife105(p);}
   if(charm||mana)energy=pool;
 }
 // Keep the native bench and collection tests. Only the charm-binding
 // reminder for a finished Void Heart is bypassed. Kingsoul still costs 5.
 void CharmGate105(Check105.orig_OnEnter orig,FSMUtility.CheckFsmStateAction a){
   if(a is GGCheckBoundCharms&&LockCharms105&&a.Fsm!=null&&a.Fsm.Name=="UI Charms"&&
      a.State.Name=="Deactivate UI"&&PlayerData.instance.royalCharmState>=4){
     var id=a.Fsm.Variables.FindFsmInt("Current Item Number");
     if(id!=null&&id.Value==36){
       if(a.falseEvent!=null)a.Fsm.Event(a.falseEvent);
       a.Finish();return;
     }
   }
   orig(a);
 }
 void Equip105(On.PlayerData.orig_EquipCharm orig,PlayerData p,int id){
   if(p==boundOwner105&&LockCharms105&&(id!=36||p.royalCharmState<4||p.equippedCharms.Contains(id)))return;
   orig(p,id);
 }
 void CharmBool105(On.PlayerData.orig_SetBool orig,PlayerData p,string key,bool value){
   if(value&&p==boundOwner105&&LockCharms105&&key!=null&&key.StartsWith("equippedCharm_",System.StringComparison.Ordinal)&&
      (key!="equippedCharm_36"||p.royalCharmState<4))return;
   orig(p,key,value);
 }
 // Merge any bench change to Void Heart back into the pre-Pantheon
 // loadout. Unequipping it also removes Sharp Shadow, as on a normal bench.
 void RestoreRow105(PlayerData p,bool heart){
   var row=new List<int>(priorCharms105);
   if(p.royalCharmState>=4){
     if(heart){if(!row.Contains(36))row.Add(36);}
     else row.RemoveAll(id=>id==36);
     if(!heart||removedHeart105)row.RemoveAll(id=>id==16);
   }
   p.equippedCharms=row;
   foreach(int n in priorCharms105)p.SetBoolInternal("equippedCharm_"+n,row.Contains(n));
   if(p.royalCharmState>=4)p.equippedCharm_36=heart;
   p.CalculateNotchesUsed();
   p.overcharmed=priorOver105&&p.charmSlotsFilled>p.charmSlots;
 }
 PlayerData BindingSave105(PlayerData p){
   if(!LockCharms105||p!=boundOwner105||priorCharms105==null)return p;
   var copy=JsonUtility.FromJson<PlayerData>(JsonUtility.ToJson(p));
   RestoreRow105(copy,WearsVoid87(p));
   return copy;
 }
 void Restore105(Sequence105.orig_RestoreBindings orig){
   if(portable102&&BossSequenceController.IsInSequence&&BossSequenceController.WasCompleted)Changed103();
   bool charm=LockCharms105,life=LockLife105,mana=LockEnergy105;
   if(!charm&&!life&&!mana){orig();return;}
   var p=PlayerData.instance;
   bool heart=WearsVoid87(p);
   releasing105=true;
   try{orig();}finally{releasing105=false;}
   if(BossSequenceController.BoundCharms||BossSequenceController.BoundShell||BossSequenceController.BoundSoul)return;
   if(charm&&p==boundOwner105&&priorCharms105!=null){
     ulong restored=CharmMask83(p);
     RestoreRow105(p,heart);
     if(restored!=CharmMask83(p)){
       if(HeroController.instance)HeroController.instance.CharmUpdate();
       PlayMakerFSM.BroadcastEvent("CHARM EQUIP CHECK");
     }
   }
   ForgetBindings105();
   if(life||charm)ResetLife99();
   if(mana||charm)energy=pool;
 }
}
}
