using System;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Always derive the reward from persistent world state. Conversion of the
 // fourth mask or third vessel replaces its fragment count, never stacks it.
 int lifeParts83,energyParts83;
 int pendingHP83=-1,pendingMP83=-1;
 float rewardSince83;
 static int Flag83(bool b){return b?1:0;}
 static int PreviousAwards97(PlayerData saved){
   return (saved.visitedRuins?1:0)|(saved.visitedMines?2:0)|(saved.colosseumBronzeCompleted?4:0);
 }
 // On a genuine revisit only, let legacy growth saves see the large title
 // once. Native area checks, gate, pause and story records all run normally.
 System.Collections.IEnumerator Revisit97(On.AreaTitleController.orig_VisitPause orig,AreaTitleController controller,bool pause){
   var nativeVisit=orig(controller,pause);
   while(nativeVisit.MoveNext())yield return nativeVisit.Current;
   if(!Growth81||!CoreRoute95||!controller||!controller.areaTitle||!controller.areaTitle.activeInHierarchy)yield break;
   int bit=controller.areaEvent=="RUINS"?1:controller.areaEvent=="MINES"?2:0;
   if((progress81.missedTitles97&bit)==0)yield break;
   var title=FSMUtility.GetFSM(controller.areaTitle);
   if(!title||FSMUtility.GetString(title,"Area Event")!=controller.areaEvent)yield break;
   FSMUtility.SetBool(title,"Visited",false);
   progress81.missedTitles97&=~bit;
 }
 void Totals83(PlayerData p,out int green,out int blue){
   if(MaxRoute105){green=blue=0;return;}
   // Count pieces through the native four/three-piece rollover. Every new
   // pickup now has its own whole reward, irrespective of discovery order.
   int masks=Masks95(p);
   int vessels=Mathf.Clamp(p.MPReserveMax/33*3+Mathf.Clamp(p.vesselFragments,0,3),0,9);
   if(!Growth81){
     // Spread six blue rewards across the sixteen masks, irrespective of order.
     int mana=BlueMasks95(masks);
     green=masks-mana;blue=vessels+mana;return;
   }
   if(Knight105){
     // Keep all sixteen masks and nine vessels meaningful. Their existing
     // rollover is the only source of permanent capacity in this ruleset.
     green=masks/4;blue=vessels/3;return;
   }
   int converted=BlueMasks95(masks);
   int hornet=Flag83(p.hornet1Defeated);
   int paid=progress81.creditedBosses97;
   int wells=Flag83(p.defeatedMantisLords||(paid&1)!=0)+Flag83(p.defeatedMegaBeamMiner||(paid&2)!=0)+
     Flag83(p.defeatedDungDefender||(paid&4)!=0)+Flag83(p.xeroDefeated>0);
   green=masks-converted+Flag83(p.falseKnightDefeated)+hornet;
   blue=vessels+converted+wells+hornet;
 }
 int LimitLife105{get{return Knight105?9:20;}}
 int LimitEnergy105{get{return Knight105?6:20;}}
 bool IsBlue105(PlayerData p,bool vessel){
   if(vessel||Knight105&&Growth81)return vessel;
   int n=Masks95(p);return BlueMasks95(n+1)>BlueMasks95(n);
 }
 int StartLife93{get{return MaxRoute105?LimitLife105:Growth81?5:10;}}
 int StartEnergy93{get{return MaxRoute105?LimitEnergy105:Growth81?3:5;}}
 int BaseLife83{get{
   var p=PlayerData.instance;
   int baseValue=journey70?StartLife93+lifeParts83:(p==null?5:p.maxHealthBase);
   return baseValue+(Charm83(23)?2:0)+(Has(22)?Mathf.RoundToInt(Val(22)/10):0);
 }}
 int BaseEnergy83{get{return (journey70?StartEnergy93+energyParts83:20)+(Has(26)?(int)Val(26):0);}}
 int NormalCap83{get{
   if(LockLife105)return 4;
   int value=Has(5)?BaseEnergy83:BaseLife83;
   return portable102?Mathf.Min(LimitLife105,value):value;
 }}
 int CharmBlue83{get{return (Charm83(8)?2:0)+(Charm83(9)?4:0);}}
 int JoniCap83{get{
   if(LockLife105)return 4;
   int value=1+Mathf.FloorToInt(NormalCap83*1.4f)+CharmBlue83;
   return portable102?Mathf.Min(LimitLife105,value):value;
 }}
 // Extra Ori containers live above the Knight's masks. Keep collectible
 // counters, completion %, charm costs and door checks entirely native.
 int Extra83{get{
   var p=PlayerData.instance;
   return Joni83?Mathf.Max(0,MaxLife-1-CharmBlue83-p.joniHealthBlue):Mathf.Max(0,MaxLife-BaseMasks);
 }}
 void HealBlue83(){
   var p=PlayerData.instance;
   float next=Mathf.Min(MaxLife,Points99(Life+1));
   if(Masks99(next)>masks99){
     if(bonusSpent>0&&Extra83>0)bonusSpent--;
     else p.healthBlue++;
   }
   masks99=Green99(p);life99=Mathf.Min(next,masks99);
 }
 void Sync83(PlayerData p,bool first,bool settled=false){
   bool masters=p.hasCyclone&&p.hasUpwardSlash&&p.hasDashSlash;
   hammerPlus=p.quakeLevel>0;
   blazePlus=p.screamLevel>=(Growth81?2:1);
   starPlus=Growth81?masters:p.hasCyclone;spearPlus=Growth81?masters:p.hasDashSlash;sentryPlus=Growth81?masters:p.hasUpwardSlash;
   if(MaxRoute105){
     hammerPlus=blazePlus=starPlus=spearPlus=sentryPlus=true;
     lifeParts83=energyParts83=pendingHP83=pendingMP83=0;
     if(first)energy=pool;
     return;
   }
   int green,blue; Totals83(p,out green,out blue);
   if(first){
     lifeParts83=pendingHP83=green;energyParts83=pendingMP83=blue;
     energy=pool;return;
   }
   if(green!=pendingHP83||blue!=pendingMP83){
     pendingHP83=green;pendingMP83=blue;rewardSince83=Time.unscaledTime;
   }
   if(green==lifeParts83&&blue==energyParts83)return;
   // A pickup runs over several FSM states. Ignore transient counts while
   // pieces are exchanged for a full native mask or Soul vessel.
   if(!settled&&Time.unscaledTime-rewardSince83<.4f||p.heartPieces>=4||p.vesselFragments>=3)return;
   int oldH=lifeParts83,oldE=energyParts83;
   float oldLife=Life,oldMana=energy;
   lifeParts83=Mathf.Max(oldH,green);energyParts83=Mathf.Max(oldE,blue);
   int dh=lifeParts83-oldH,de=energyParts83-oldE;
   if(dh+de==0)return;
   if((Has(5)?dh:de)>0)energy=pool;
   if((Has(5)?de:dh)>0&&p.health>0&&hero&&hero.cState!=null&&!hero.cState.dead){
     ResetLife99();
     if(p.health<p.maxHealth)p.health=p.maxHealth;
     if(Joni83)p.healthBlue=Mathf.Max(p.healthBlue,MaxLife-Spare-1);
   }
   if(enabledOri){
     for(int j=0;j<dh;j++)QueueCell93(false,Has(5)?oldMana:oldLife);
     for(int j=0;j<de;j++)QueueCell93(true,Has(5)?oldLife:oldMana);
   }
   Note("rewards83 +"+dh+"/+"+de+" total="+lifeParts83+"/"+energyParts83);
 }
}
}
