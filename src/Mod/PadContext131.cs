using InControl;
using UnityEngine;
using Pad93=InControl.InputControlType;
namespace OriHall {
public partial class Bridge {
 // UI navigation is physical. A player's action swaps still apply in the field.
 // Sample before processing any HeroAction so the order of bindings cannot
 // decide whether the very same press moves the cursor or opens the map.
 InputDevice contextPad131;
 ulong contextTick131;
 bool hasContext131;
 bool book131,opened131;
 int entry131,previousPad131,blocked131,heldCross131;
 const int panelKeys131=(1<<18)-(1<<4);
 // Suppress shortcuts after aiming without consuming jump / dash buffers.
 const int aimKeys131=(1<<12)|(1<<13)|(1<<16)|(1<<17);
 static int Cross131(InputDevice d){
   return (d.DPadLeft.IsPressed?1:0)|(d.DPadRight.IsPressed?2:0)|
          (d.DPadUp.IsPressed?4:0)|(d.DPadDown.IsPressed?8:0);
 }
 static Vector2 CrossVector131(int raw){
   return new Vector2(((raw&2)!=0?1:0)-((raw&1)!=0?1:0),((raw&4)!=0?1:0)-((raw&8)!=0?1:0));
 }
 void Context131(GameManager gm,ulong tick){
   if(hasContext131&&tick==contextTick131)return;
   hasContext131=true;contextTick131=tick;
   var pad=Gamepad93();
   if(pad!=contextPad131){
     previousPad131=entry131=blocked131=heldCross131=0;contextPad131=pad;
   }
   if(pad==null){opened131=book131=false;return;}
   string state=gm.inventoryFSM?gm.inventoryFSM.ActiveStateName:null;
   opened131=state=="Opened";
   int cross=Cross131(pad);
   if(!book131&&opened131)entry131=previousPad131;
   // Stay in UI mode during pane animations, but do not restart the
   // entry guard on every pane change.
   book131=opened131||book131&&state!=null&&state!="Closed";
   entry131&=cross;previousPad131=cross;
   if(!PadMode93){blocked131=heldCross131=0;return;}
   bool panel=book131||ShopOpen84||gm.isPaused||setup93||unfocused||Time.frameCount<=muteThrough93;
   heldCross131=panel||wheel||Aiming?cross:heldCross131&cross;
   int capture=panel?panelKeys131:wheel||Aiming?aimKeys131:0;
   if((blocked131|capture)==0)return;
   // A button used to page, cancel or confirm must be released before
   // it can fire a skill, reopen the pack, dash or open the quick map.
   int[] keys=Active93;
   for(int i=4;i<keys.Length;i++){
     int mask=1<<i;
     if(((blocked131|capture)&mask)==0)continue;
     if(!pad[(Pad93)keys[i]].IsPressed)blocked131&=~mask;
     else if((capture&mask)!=0)blocked131|=mask;
   }
 }
 bool UpDown131(int index,bool edge){
   if(index!=2&&index!=3||book131||wheel||Aiming||unfocused)return false;
   var side=index==2?Pad93.DPadUp:Pad93.DPadDown;
   // Offer digital interaction / sitting only while the D-pad slot is
   // unused and the corresponding movement binding is still the default.
   return Active93[index]==(int)pad93[index]&&FreePad130(side)&&
     (heldCross131&(index==2?4:8))==0&&PadButton93(side,edge);
 }
 bool PadMenu131(Pad93 key,bool edge){
   return PadMode93&&!unfocused&&!setup93&&Time.frameCount>muteThrough93&&PadButton93(key,edge);
 }
 bool Accept131{get{return PadMode93?PadMenu131(Pad93.Action1,false):Key(KeyCode.Space);}}
 bool Back131{get{return PadMenu131(Pad93.Action2,true);}}
 string AcceptLabel131{get{return PadMode93?"A":Label93(4);}}
}
}
