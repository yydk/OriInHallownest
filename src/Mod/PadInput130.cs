using InControl;
using UnityEngine;
using Pad93=InControl.InputControlType;
namespace OriHall {
public partial class Bridge {
 Vector2 MappedStick130(InputDevice pad){
   var a=Active93;
   return new Vector2(pad[(Pad93)a[1]].Value-pad[(Pad93)a[0]].Value,pad[(Pad93)a[2]].Value-pad[(Pad93)a[3]].Value);
 }
 StickAxis130 stickX130,stickY130;
 InputDevice sampled130;
 ulong stickTick130;
 bool StickButton130(InputDevice pad,Pad93 control,bool edge){
   ulong tick=InControl.InputManager.CurrentTick;
   if(pad!=sampled130||tick!=stickTick130){
     if(pad!=sampled130||tick!=stickTick130+1)stickX130=stickY130=new StickAxis130();
     sampled130=pad;stickTick130=tick;
     stickX130.Read(pad.LeftStickRight.Value-pad.LeftStickLeft.Value,.30f,.18f);
     stickY130.Read(pad.LeftStickUp.Value-pad.LeftStickDown.Value,.50f,.34f);
   }
   if(control==Pad93.LeftStickLeft)return stickX130.Is(-1,edge);
   if(control==Pad93.LeftStickRight)return stickX130.Is(1,edge);
   return stickY130.Is(control==Pad93.LeftStickUp?1:-1,edge);
 }

 enum Panel130 { Book,Shop,Settings }
 InputDevice panelPad130;
 Panel130 panel130;
 ulong panelTick130;
 int panelDir130;
 bool FreePad130(Pad93 control){
   // Optional field actions only use unassigned directions.
   return !PadMode93||Active93[14]==(int)control||Active93[15]==(int)control;
 }
 Vector2 FreeDPad130(InputDevice pad,bool menu){
   int raw=Cross131(pad);
   if(raw==0)return Vector2.zero;
   if(menu)return CrossVector131(raw&~(book131?entry131:0));
   // In an aim or wheel, pack and map are suppressed. Do not hijack
   // D-pad directions rebound to a skill, movement, wheel or trigger.
   int allow=0;
   for(int i=14;i<=17;i++){
     var c=(Pad93)Active93[i];
     allow|=c==Pad93.DPadLeft?1:c==Pad93.DPadRight?2:c==Pad93.DPadUp?4:c==Pad93.DPadDown?8:0;
   }
   return CrossVector131(raw&allow);
 }
 int PanelPad130(Panel130 panel){
   bool settings=panel==Panel130.Settings;
   var pad=Gamepad93();
   if(pad==null||unfocused||!settings&&(setup93||Time.frameCount<=muteThrough93)){
     panelPad130=null;return 0;
   }
   ulong tick=InControl.InputManager.CurrentTick;
   bool same=pad==panelPad130&&panel==panel130;
   if(same&&tick==panelTick130)return panelDir130;
   int previous=same&&tick==panelTick130+1?panelDir130:0;
   panelPad130=pad;panel130=panel;panelTick130=tick;
   float x=pad.LeftStickRight.Value-pad.LeftStickLeft.Value;
   float y=pad.LeftStickUp.Value-pad.LeftStickDown.Value;
   Vector2 dpad=FreeDPad130(pad,true);
   if(dpad.sqrMagnitude>0){x=dpad.x;y=dpad.y;}
   panelDir130=Cardinal130(x,y,previous);
   return panelDir130;
 }
}
}
