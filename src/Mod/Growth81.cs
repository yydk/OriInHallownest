using System;
using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // The native world owns the pickups and the story. Ori saves rewards and
 // equipment in the same atomic transaction as this journey's bench.
 [Serializable] sealed class GrowthSave81 {
   public int version=1, mask, preset;
   public int[] levels, gear, bindings;
   public long shards;
   public bool feather, bash, bowBound;
   public bool earlyDouble137;
   public int color, slots, creditedBosses97, missedTitles97;
 }
 GrowthSave81 progress81=new GrowthSave81();
 bool route84,growthReady81;
 bool Growth81{get{return journey70&&route84;}}
 const int Hornet81=1,Wall81=2,Launch81=4,Feather81=16;
 // Native cloak and wings flags must stay attached to the original pickups.
 // Early double jump belongs to one journey. Never fabricate cloak, Wings or boss flags.
 static bool Victory91(PlayerData p){return p!=null&&p.hornet1Defeated;}
 bool Double91{get{return !Growth81||StartWithDouble137||Victory91(PlayerData.instance);}}
 static readonly string[] plusSource81={"荒芜俯冲","强力劈砍","旋风劈砍","嚎叫幽灵","冲刺劈砍"};
 bool Learned81(int flag){
   if(!Growth81)return true;
   var p=PlayerData.instance;
   return p!=null&&(flag==Hornet81?Victory91(p):flag==Wall81?p.hasWalljump:flag==Launch81?p.hasSuperDash:flag==Feather81&&progress81.feather);
 }
 bool CanUse81(int index){
   if(index<0||index>12)return false;
   if(!Growth81||index==0||index==9)return true;
   var p=PlayerData.instance;if(p==null)return false;
   switch(index){
     case 1:return p.quakeLevel>0;
     case 2:return p.fireballLevel>0;
     case 3:return p.hasDashSlash;
     case 4:return p.hasCyclone;
     case 5:return p.defeatedMantisLords;
     case 6:return p.screamLevel>0;
     case 7:return p.hasLantern;
     case 8:return p.hasUpwardSlash;
     case 10:return progress81.feather;
     case 11:return p.hasSuperDash;
     case 12:return Victory91(p)||progress81.bash;
   }
   return false;
 }
 int Capacity81{get{return !Growth81?8:Mathf.Clamp(Mathf.Max(progress81.slots,PlayerData.instance.charmSlots),3,8);}}
 bool Found81(int id){
   if(id<=0||id>=48||Reserved(id))return false;
   if(id==39)return Learned81(Wall81);
   if(!journey70||palace84||MaxRoute105)return true;
   var p=PlayerData.instance;
   if(id==2)return p!=null&&p.hasDoubleJump;
   return (progress81.shards&(1L<<id))!=0;
 }
 string GemSource81(int id){
   if(id==39)return "真菌荒地 · 螳螂爪";
   if(id==2)return "古老盆地 · 帝王之翼";
   if(!journey70)return "";
   foreach(var link in pairs84)if(link.gem==id)return "护符 · "+link.name;
   return "萨鲁巴商店 · 按 "+Label93(13);
 }
 bool hadCloak101;
 void RestoreGrowth81(){
   if(!journey70||growthReady81||!loaded70||!kitReady)return;
   var d=progress81;
   if(d==null||d.version<1||d.version>4)throw new InvalidOperationException("Growth version");
   InitFull105(d.bindings==null);
   RememberDouble137(d);
   seenPairs115=MaxRoute105?KnownPairs115(PlayerData.instance):0;
   hadCloak101=PlayerData.instance.hasShadowDash;
   Sync83(PlayerData.instance,true);
   if(Growth81){
     if(d.bindings==null){d.slots=3;d.gear=new int[24];d.levels=new int[48];d.bindings=new[]{0,-1,9};}
     else{
       if(Victory91(PlayerData.instance))d.bash=true;
       if(d.feather)shown81.Add("feather84");
       foreach(var k in routes84)if(k.has(PlayerData.instance))shown81.Add(k.key);
     }
   }
   if(!Growth81){
     if(d.bindings==null){
       d.bindings=portable102?new[]{0,2,9}:Array.ConvertAll(slots,s=>(int)s);
       if(d.gear==null)d.gear=new int[24];
       if(d.levels==null)d.levels=new int[48];
     }
     // Migrate charm-linked discoveries before filtering an existing loadout.
     foreach(var pair in pairs84)if(PlayerData.instance.GetBool(pair.flag))d.shards|=1L<<pair.gem;
     if(PlayerData.instance.hasDoubleJump)shown81.Add("hasDoubleJump");
   }
   preset=Mathf.Clamp(d.preset,0,2);
   slots[0]=Skill.Edge;slots[1]=Skill.None;slots[2]=Skill.Heal;
   if(d.bindings!=null&&d.bindings.Length==3){
     for(int j=0;j<3;j++)slots[j]=CanUse81(d.bindings[j])&&d.bindings[j]<12?(Skill)d.bindings[j]:Skill.None;
   }
   foreach(var gem in catalog)rank[gem.id]=d.levels!=null&&d.levels.Length==48?Mathf.Clamp(d.levels[gem.id],0,gem.values.Length-1):0;
   for(int i=0;i<3;i++){
     Array.Clear(builds[i],0,8);
     if(d.gear==null||d.gear.Length!=24)continue;
     for(int j=0;j<Capacity81;j++){
       int id=d.gear[i*8+j];
       if(!(id==5&&d.version==1)&&id>0&&id<48&&gems[id]!=null&&Found81(id)&&Array.IndexOf(builds[i],id)<0)builds[i][j]=id;
     }
   }
   growthReady81=true;
   ActivateSet();energy=pool;SyncGrowth81();
   Note("growth81 loaded mask="+d.mask+" slots="+slots[0]+","+slots[1]+","+slots[2]+" preset="+preset+" build="+JoinValues(sockets));
 }
 GrowthSave81 Snapshot81(){
   SyncGrowth81();
   var d=progress81;d.shards&=~(1L<<30);d.levels=(int[])rank.Clone();d.preset=preset;d.gear=new int[24];
   for(int j=0;j<3;j++)Array.Copy(builds[j],0,d.gear,j*8,8);
   d.version=4;d.mask=0;
   for(int k=0;k<upgradeSkills.Length;k++)if(Upgraded(upgradeSkills[k]))d.mask|=1<<k;
   d.bindings=Array.ConvertAll(slots,s=>(int)s);
   return d;
 }
 void SyncGrowth81(){
   if(journey70&&growthReady81&&loaded70&&PlayerData.instance!=null){
     bool cloak=PlayerData.instance.hasShadowDash;
     if(cloak&&!hadCloak101&&!palace84)progress81.color=23;
     hadCloak101=cloak;
     Sync83(PlayerData.instance,false);
     if(Growth81)RouteTick84(PlayerData.instance);
     else CheckBosses105(PlayerData.instance);
     if(enabledOri&&!palace84)CollectPairs93(PlayerData.instance);
   }
 }
 void GrowthTick81(){
   if(!journey70||!kitReady||hero==null||!loaded70){UpdateAcquisition81();if(!journey70&&Practice&&kitReady&&hero)UpdateCells93();return;}
   RestoreGrowth81();SyncGrowth81();TimeNotices88();Station90();
   UpdateAcquisition81();UpdateCells93();
 }
}
}
