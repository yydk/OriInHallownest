using System;
using UnityEngine;

namespace OriHall {
public partial class Bridge {
 const string Already105="已经获得该能力了",Limit105="不能再增加了";
 bool repeatGift105;
 int seenBosses105;

 // A second slot can be started from the title without reloading the DLL.
 // Clear the outgoing build before the new hero or an early save can see it.
 void PrepareLoadout105(){
   if(!portable102)return;
   Array.Clear(equipped,0,equipped.Length);
   Array.Clear(rank,0,rank.Length);
   foreach(var build in builds)Array.Clear(build,0,build.Length);
   preset=0;hammerPlus=blazePlus=starPlus=spearPlus=sentryPlus=false;
   lifeParts83=energyParts83=0;pendingHP83=pendingMP83=-1;
   CancelCells93();notices88.Clear();toast88=noticeUntil=panelUntil=nextPairs84=0;
   repeatGift105=false;
 }

 // Grant Ori's equipment independently of HK's map, spell and story flags.
 // This is safe before the renderer loads and on migration from an old slot.
 void FillProgress105(GrowthSave81 d,bool fresh=true){
   if(!MaxRoute105)return;
   d.slots=8;d.feather=d.bash=d.bowBound=true;
   d.mask=(1<<upgradeSkills.Length)-1;
   if(fresh&&Seeker105&&!resuming102){
     if(d.gear==null)d.gear=new int[24];
     d.gear[0]=41; // Spirit Surge on the first preset, only at creation.
   }
   if(d.levels==null)d.levels=new int[48];
   foreach(var g in catalog){
     if(Reserved(g.id))continue;
     d.shards|=1L<<g.id;
     d.levels[g.id]=g.values.Length-1;
   }
 }
 void InitFull105(bool fresh){
   if(!MaxRoute105)return;
   FillProgress105(progress81,fresh);
   seenBosses105=RewardMask105(PlayerData.instance);
 }

 // The lower six bits match the growth route's capacity bosses. The
 // lantern and the completed set of nail arts have no native ability card.
 // Only the rising edge counts. A reload or Godhome refight pays nothing.
 static int RewardMask105(PlayerData p){
   return (p.falseKnightDefeated?1:0)|(p.hornet1Defeated?2:0)|
     (p.defeatedMantisLords?4:0)|(p.defeatedMegaBeamMiner?8:0)|
     (p.defeatedDungDefender?16:0)|(p.xeroDefeated>0?32:0)|
     (p.hasLantern?64:0)|(p.hasCyclone&&p.hasUpwardSlash&&p.hasDashSlash?128:0);
 }
 void CheckBosses105(PlayerData p){
   if(!MaxRoute105||Seeker105)return;
   int flags=RewardMask105(p),newFlags=flags&~seenBosses105;
   seenBosses105|=flags;
   if(!enabledOri||newFlags==0)return;
   if((newFlags&63)!=0)Notify105(Limit105,CoreTexture95((newFlags&3)==0));
   if((newFlags&4)!=0)Acquire81("bomb84");
   if((newFlags&64)!=0)Acquire81("flare84");
   if((newFlags&128)!=0)Acquire81("trinity84");
 }
 void WingsReward105(){
   // The Wings FSM may set the native flag before it sets the item title.
   // Whichever signal arrives first consumes the pending generic award.
   waiting81.Remove("hasDoubleJump");
   if(!shown81.Add("hasDoubleJump"))return;
   if(MaxRoute105)Notify105(Already105,gemTex[gems[2].tex]);
   else ShardPickup88(2);
 }
 void CoreNotice105(PlayerData p,bool vessel,bool blue){
   if(MaxRoute105)Notify105(Limit105,CoreTexture95(blue));
   else if(Knight105&&Growth81){
     int n=vessel?p.vesselFragments:p.heartPieces;
     // A complete set has its own +1 ceremony.
     if(n>0)Notify105((vessel?"能量核心碎片  ":"生命核心碎片  ")+n+(vessel?" / 3":" / 4"),CoreTexture95(vessel));
   }
 }
}
}
