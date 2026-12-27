using System;
using System.Globalization;
using System.IO;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 float travelScale=Native137?1f:.90f,linkDelay=Native137?0f:.06f,turnInertia89=Native137?1f:.75f;
 Parameters138 tune138=new Parameters138(Native137);
 float TravelUnit {get{return Unit*travelScale;}}
 bool ReloadFeel(){
   try {
     string file=Path.Combine(PublicRuntime.Folder,"tuning.txt");
     ApplyFeel(File.Exists(file)?File.ReadAllLines(file):new string[0]);
     return true;
   }catch(Exception err){Note("tuning.txt "+err.Message);return false;}
 }
 void ApplyFeel(string[] lines){
   var next=Parameters138.Parse(lines,Native137);
   travelScale=next[Tune138.MovementScale];turnInertia89=next[Tune138.TurnInertia];
   linkDelay=next[Tune138.SwordGapMs]*.001f;tune138=next;
   Note("Travel "+travelScale+" / extra sword gap "+linkDelay+" / turn inertia "+turnInertia89);
 }
}
}
