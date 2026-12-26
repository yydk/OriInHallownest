using System;
namespace OriHall {
public partial class Bridge {
 // InControl has already applied the device's circular dead zone. IsPressed
 // on a stick side still means ANY residual component. Use HK's HeroActions
 // press thresholds, with a lower release point. Keep both axes for combat.
 internal struct StickAxis130 {
   int held,pressed;
   public void Read(float value,float press,float release){
     int sign=value<0?-1:1;
     int next=Math.Abs(value)>(held==sign?release:press)?sign:0;
     pressed=next==held?0:next;
     held=next;
   }
   public bool Is(int side,bool edge){return (edge?pressed:held)==side;}
 }
 // The inventory's ui_list_getinput listens for Right and Left before Up
 // and Down. Send one held direction and leave repeat and selection to HK.
 // Shards, colours and the shop use the same signs as Navigate87.
 internal static int Cardinal130(float x,float y,int previous){
   float h=Math.Abs(x),v=Math.Abs(y);
   int horizontal=x<0?-1:1,vertical=y>0?-2:2;
   bool across=h+(previous==horizontal?.10f:0)>v+(previous==vertical?.10f:0);
   int dir=across?horizontal:vertical;
   return (across?h:v)>(dir==previous?.24f:.40f)?dir:0;
 }
}
}
