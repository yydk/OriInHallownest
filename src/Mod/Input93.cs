using System;
using System.IO;
using UnityEngine;
using InControl;
using K=UnityEngine.KeyCode;
using Pad93=InControl.InputControlType;
namespace OriHall {
public partial class Bridge {
 // The motor, wheel and native PlayerActions share these logical actions.
 // Profiles store physical controls only, independently of both save slots.
 static readonly K[] action93={K.A,K.D,K.W,K.S,K.Space,K.Mouse0,K.E,K.R,K.Mouse1,
   K.LeftControl,K.LeftShift,K.Q,K.Y,K.B,K.G,K.V,K.Tab,K.I};
 static readonly K[] arrows93={K.LeftArrow,K.RightArrow,K.UpArrow,K.DownArrow,K.Z,K.X,K.A,K.S,K.D,
   K.C,K.F,K.Q,K.W,K.B,K.G,K.V,K.Tab,K.I};
 static readonly Pad93[] pad93={Pad93.LeftStickLeft,Pad93.LeftStickRight,Pad93.LeftStickUp,Pad93.LeftStickDown,
   Pad93.Action1,Pad93.Action3,Pad93.Action4,Pad93.Action2,Pad93.LeftTrigger,Pad93.RightTrigger,
   Pad93.RightBumper,Pad93.LeftBumper,Pad93.RightStickButton,Pad93.LeftStickButton,
   Pad93.DPadUp,Pad93.DPadDown,Pad93.DPadRight,Pad93.DPadLeft};
 static readonly string[] padNames93={"LS←","LS→","LS↑","LS↓","A","X","Y","B","LT","RT","RB","LB","右杆按键","左杆按键","十字↑","十字↓","十字→","十字←"};
 static readonly string[] actionNames93={"向左","向右","向上 / 交互","向下 / 坐下","跳跃 / 确认","技能一","技能二","技能三","猛击 / 取消瞄准",
   "冲刺","羽毛滑翔","能力轮盘","梦之钉","萨鲁巴商店","","","地图 / 切页","背包"};
 static readonly string[] modes93={"键盘与鼠标","方向键","手柄"};
 static readonly K[] rawKeys93=(K[])Enum.GetValues(typeof(K));
 readonly string[] slotNames=new string[3];
 readonly int[][] layouts93=new int[3][];
 int profile93;
 bool setup93;
 int muteThrough93=-1;
 int[] Active93{get{return layouts93[profile93];}}
 bool PadMode93{get{return profile93==2;}}
 bool PointerMode93{get{return profile93==0;}}
 string File93{get{
   return Path.Combine(PublicRuntime.Folder,"controls93.cfg");
 }}
 static int[] Defaults93(int id){
   if(id==2)return Array.ConvertAll(pad93,p=>(int)p);
   var defaults=Array.ConvertAll(id==1?arrows93:action93,k=>(int)k);
   if(id==0){defaults[12]=(int)K.G;defaults[14]=(int)K.Y;}
   return defaults;
 }
 static bool Bindable93(K k){
   return k!=K.None&&k!=K.Escape&&k<K.JoystickButton0&&(k<K.F1||k>K.F15)&&k!=K.Print&&k!=K.SysReq&&k!=K.Pause;
 }
 static bool Valid93(int[] set,int mode){
   if(set.Length!=action93.Length)return false;
   for(int i=0;i<set.Length;i++){
     if(Array.IndexOf(set,set[i])!=i)return false;
     if(mode==2){if(Array.IndexOf(pad93,(Pad93)set[i])<0)return false;}
     else if(!Bindable93((K)set[i])||Array.IndexOf(rawKeys93,(K)set[i])<0)return false;
   }
   return true;
 }
 void ReadControls93(){
   profile93=0;
   for(int j=0;j<3;j++)layouts93[j]=Defaults93(j);
   try{
     if(File.Exists(File93)){
       string[] data=File.ReadAllLines(File93);
       if(data.Length!=5||data[0]!="OriControls1")throw new InvalidDataException();
       var temp=new int[3][];
       for(int i=0;i<3;i++){
         temp[i]=Array.ConvertAll(data[2+i].Split(','),x=>int.Parse(x));
         if(!Valid93(temp[i],i))throw new InvalidDataException();
       }
       int mode=int.Parse(data[1]);if(mode<0||mode>2)throw new InvalidDataException();
       for(int i=0;i<3;i++)layouts93[i]=temp[i];
       profile93=mode;
     }
   }catch(Exception ex){Note("controls93 read "+ex.Message);}
   Labels93();
 }
 bool SaveControls93(){
   try{
     string file=File93,tmp=file+".tmp";
     string[] lines={"OriControls1",profile93.ToString(),"","",""};
     for(int j=0;j<3;j++){
       if(!Valid93(layouts93[j],j))throw new InvalidDataException();
       lines[j+2]=String.Join(",",Array.ConvertAll(layouts93[j],x=>x.ToString()));
     }
     File.WriteAllLines(tmp,lines);
     if(File.Exists(file))File.Replace(tmp,file,null);else File.Move(tmp,file);
     return true;
   }catch(Exception ex){Note("controls93 save "+ex.Message);return false;}
 }
 string Label93(int i){
   if(PadMode93)return padNames93[Array.IndexOf(pad93,(Pad93)Active93[i])];
   K k=(K)Active93[i];
   switch(k){
     case K.Space:return "空格";
     case K.Mouse0:return "左键";case K.Mouse1:return "右键";case K.Mouse2:return "中键";
     case K.Mouse3:return "侧键1";case K.Mouse4:return "侧键2";
     case K.LeftShift:return "Shift";case K.RightShift:return "右Shift";
     case K.LeftControl:return "Ctrl";case K.RightControl:return "右Ctrl";
     case K.LeftAlt:return "Alt";case K.RightAlt:return "右Alt";
     case K.Return:return "回车";case K.Backspace:return "退格";
     case K.UpArrow:return "↑";case K.DownArrow:return "↓";case K.LeftArrow:return "←";case K.RightArrow:return "→";
     default:return k.ToString().Replace("Alpha","").Replace("Keypad","Num");
   }
 }
 void Labels93(){
   for(int i=0;i<3;i++)slotNames[i]=Label93(i+5);
   lessonDirty88=true;
 }
 InputDevice Gamepad93(){
   InputDevice d=InControl.InputManager.ActiveDevice;
   if(d!=null&&d!=InputDevice.Null&&d.IsAttached)return d;
   var list=InControl.InputManager.Devices;
   if(list!=null)foreach(var device in list)if(device!=null&&device.IsAttached&&device!=InputDevice.Null)return device;
   return null;
 }
 bool PadButton93(Pad93 control,bool edge){
   var d=Gamepad93();if(d==null)return false;
   if(control==Pad93.LeftStickLeft||control==Pad93.LeftStickRight||
      control==Pad93.LeftStickUp||control==Pad93.LeftStickDown)return StickButton130(d,control,edge);
   var button=d[control];return button!=null&&(edge?button.WasPressed:button.IsPressed);
 }
 bool PadOpen93(){
   return PadButton93(Pad93.Select,true)||PadButton93(Pad93.View,true)||PadButton93(Pad93.Back,true)||PadButton93(Pad93.Share,true);
 }
 bool Physical93(K key,bool edge){
   return edge?Input.GetKeyDown(key):Input.GetKey(key);
 }
 bool Bound98(K k){
   int slot=Array.IndexOf(Active93,(int)k);
   return slot>=0&&slot!=14&&slot!=15;
 }
 bool Action93(K k,bool edge){
   if(setup93||Time.frameCount<=muteThrough93)return false;
   int i=Array.IndexOf(action93,k);
   if(i==14||i==15)return false;
   if(i>=0){
     if(PadMode93)return !unfocused&&(blocked131&(1<<i))==0&&
       (PadButton93((Pad93)Active93[i],edge)||UpDown131(i,edge));
     return Physical93((K)Active93[i],edge);
   }
   if(k==K.RightShift||k==K.RightControl||k==K.Mouse2||k==K.Mouse3||k==K.Mouse4||k==K.F){
     if(!PointerMode93||Bound98(k))return false;
     int alt=k==K.RightShift?10:k==K.Mouse3?6:k==K.Mouse4?7:k==K.F?8:9;
     return Active93[alt]==(int)action93[alt]&&Physical93(k,edge);
   }
   if(k==K.P||k==K.T||k==K.Alpha1||k==K.Alpha2||k==K.Alpha3||k==K.Return){
     if(!PadMode93&&Bound98(k))return false;
   }
   return Physical93(k,edge);
 }
 bool Down93(K k){
   return Action93(k,true);
 }
 bool Confirm93{get{return PadMenu131(Pad93.Action1,true)||Down93(K.Space)||Down93(K.Mouse0)||Down93(K.Return);}}
 Vector2 Stick93(bool right){
   var pad=Gamepad93();if(pad==null)return Vector2.zero;
   if(right)return new Vector2(pad.RightStickX.Value,pad.RightStickY.Value);
   return MappedStick130(pad);
 }
 Vector2 Direction93(bool aimInput){
   if(!PadMode93)return new Vector2(Horizontal,Vertical);
   if(aimInput){
     var r=Stick93(true);if(r.sqrMagnitude>Dead93*Dead93)return r;
   }
   var left=Stick93(false);
   if(aimInput&&aimMode==Skill.Launch&&left.sqrMagnitude<=Dead93*Dead93){
     var pad=Gamepad93();var cross=pad==null?Vector2.zero:FreeDPad130(pad,false);
     if(cross.sqrMagnitude>0)return cross.normalized;
   }
   if(UpDown131(2,false))left.y=1;
   else if(UpDown131(3,false))left.y=-1;
   return left;
 }
}
}
