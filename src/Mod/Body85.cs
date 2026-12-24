using System;
using System.Collections;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 BoxCollider2D groundBox85;
 Vector2 baseHull85,hullOffset85;
 bool sized85,low85;
 void BindBoxes85(){
   groundBox85=hull as BoxCollider2D;
   if(groundBox85!=null){baseHull85=groundBox85.size;hullOffset85=groundBox85.offset;}
   sized85=low85=false;
 }
 void SetBoxes85(bool small,bool low){
   if(sized85==small&&low85==low)return;
   sized85=small;low85=low;
   // Keep the old sole height for level entrances, floor sensors and ledges.
   if(groundBox85!=null){
     var size=small?baseHull85*Size85:baseHull85;
     groundBox85.size=size;
     groundBox85.offset=hullOffset85-Vector2.up*((baseHull85.y-size.y)*.5f);
   }
   if(hurtBox!=null){
     Vector2 shape=small?hurtSize*Size85:hurtSize;
     if(low)shape.y*=.69f;
     // The extra five percent is an inset on all sides, including the feet.
     hurtBox.size=small?shape*.95f:shape;
     hurtBox.offset=hurtOffset-Vector2.up*((hurtSize.y-shape.y)*.5f);
   }
 }
 void RefreshBoxes85(){
   bool small=enabledOri&&ready&&!broken&&hero!=null&&hero.cState!=null&&!hero.cState.dead;
   SetBoxes85(small,small&&lowered);
 }
 void ReleaseBoxes85(){SetBoxes85(false,false);groundBox85=null;hurtBox=null;}

 // The native orb can finish during scene unload. Observe the actual grant
 // inside Zoom, even if the hidden SOUL gauge is already capped. Do not credit
 // ambient SOUL, dream nail, the bench or any unrelated AddMPCharge call.
 bool takingOrb85;
 void InstallSoul85(){On.SoulOrb.Zoom+=CollectOrb85;On.HeroController.AddMPCharge+=ReceiveSoul85;}
 void ReleaseSoul85(){On.SoulOrb.Zoom-=CollectOrb85;On.HeroController.AddMPCharge-=ReceiveSoul85;}
 IEnumerator CollectOrb85(On.SoulOrb.orig_Zoom orig,SoulOrb orb,bool zoom){
   var it=orig(orb,zoom);
   while(true){
     bool more,prev=takingOrb85;
     try{takingOrb85=orb!=null&&orb.awardSoul;more=it.MoveNext();}
     finally{takingOrb85=prev;}
     if(!more)yield break;
     yield return it.Current;
   }
 }
 void ReceiveSoul85(On.HeroController.orig_AddMPCharge orig,HeroController h,int amount){
   bool fromOrb=takingOrb85&&OriDream82&&h==hero&&amount>0;
   bool prev=takingOrb85;
   try{takingOrb85=false;orig(h,amount);}finally{takingOrb85=prev;}
   if(!fromOrb)return;
   GainEnergy(amount/33f);energyFlash=Time.time+.28f;
 }
}
}
