using UnityEngine;
using Hook87=On.HutongGames.PlayMaker.Actions;
using P87=HutongGames.PlayMaker.Actions;
namespace OriHall {
public partial class Bridge {
 // Ownership continues to unlock story events even when the charm is off.
 static bool WearsVoid87(PlayerData p){return p!=null&&p.royalCharmState>=4&&p.equippedCharm_36;}
 static bool AllowsShade87(PlayerData p){return p!=null&&p.hasShadowDash&&(p.royalCharmState<4||WearsVoid87(p));}
 void VoidHooks87(bool install){
   if(install){
     Hook87.IntCompare.OnEnter+=CharmCompare87;
     Hook87.GetPlayerDataInt.OnEnter+=Friendly87;
     On.PlayerData.UnequipCharm+=Removed87;
   }else{
     Hook87.IntCompare.OnEnter-=CharmCompare87;
     Hook87.GetPlayerDataInt.OnEnter-=Friendly87;
     On.PlayerData.UnequipCharm-=Removed87;
   }
 }
 void CharmCompare87(Hook87.IntCompare.orig_OnEnter orig,P87.IntCompare a){
   if(enabledOri&&Practice&&a.Fsm!=null&&a.Fsm.Name=="UI Charms"){
     string st=a.State.Name;
     var p=PlayerData.instance;
     if((st=="Black Charm?"||st=="Black Charm? 2")&&p.royalCharmState>=4&&a.integer2.Value==4){
       // Both the equipped row and collection run the same second check.
       a.Finish();return;
     }
     if(st=="Royal?"&&a.integer1.Value==16&&!AllowsShade87(p)&&!p.equippedCharm_16){
       a.Fsm.Event("CANCEL");a.Finish();return;
     }
     if(st=="Slot Open?"&&p.royalCharmState>=4&&a.Fsm.Variables.GetFsmInt("Current Item Number").Value==36){
       // A zero-cost charm must work when every physical notch is occupied.
       a.Finish();return;
     }
   }
   orig(a);
 }
 void Friendly87(Hook87.GetPlayerDataInt.orig_OnEnter orig,P87.GetPlayerDataInt a){
   if(enabledOri&&Practice&&a.intName!=null&&a.intName.Value=="royalCharmState"&&a.Owner&&
      PlayerData.instance.royalCharmState>=4&&!WearsVoid87(PlayerData.instance)){
     var name=Object70(a.Owner.name);
     if(a.State.Name=="Friendly?"&&(name=="Shade Sibling"||name=="Hollow Shade")||
        a.Fsm.Name=="Black Charm"&&name.StartsWith("Abyss Tendrils")){
       a.storeValue.Value=3;a.Finish();return;
     }
   }
   orig(a);
 }
 void RemoveSharp87(PlayerData p){
   if(p.equippedCharms==null||!p.equippedCharm_16&&!p.equippedCharms.Contains(16))return;
   p.equippedCharm_16=false;p.equippedCharms.RemoveAll(n=>n==16);
   p.CalculateNotchesUsed();
   if(p.charmSlotsFilled<=p.charmSlots)p.overcharmed=false;
   var inv=NativeBook84;
   if(inv){
     var pane=inv.FsmVariables.GetFsmGameObject("Charm Pane");
     var book=pane==null?null:pane.Value;
     var row=book?book.transform.Find("Collected Charms/16"):null;
     if(row&&row.gameObject.activeInHierarchy){
       var icon=FSMUtility.LocateFSM(row.gameObject,"charm_show_if_collected");
       if(icon)icon.SetState("Check");
     }
   }
 }
 void Removed87(On.PlayerData.orig_UnequipCharm orig,PlayerData p,int n){
   orig(p,n);
   if(!enabledOri||!Practice||p!=PlayerData.instance||n!=36||p.royalCharmState<4)return;
   if(LockCharms105&&p==boundOwner105)removedHeart105=true;
   RemoveSharp87(p);
 }
 void CheckVoid87(PlayerData p){
   if(!Practice||!enabledOri||p==null)return;
   if(p.royalCharmState>=4&&p.charmCost_36!=0){p.charmCost_36=0;p.CalculateNotchesUsed();}
   if(p.equippedCharm_16&&!AllowsShade87(p))RemoveSharp87(p);
 }
 const string VoidText87="不属于奥日的力量。<br><br>取下后无法使用暗影冲刺，并会卸下锋利之影。";
}
}
