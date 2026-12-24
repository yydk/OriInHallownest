using System;
using System.Globalization;
using System.IO;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 float travelScale=.90f,linkDelay=.06f,turnInertia89=.75f;
 // Do not change the rig, ballistic gravity, jump height or collision skin.
 float TravelUnit {get{return Unit*travelScale;}}
 bool ReloadFeel(){
   try {
     ApplyFeel(File.ReadAllLines(Path.Combine(PublicRuntime.Folder,"tuning.txt")));
     return true;
   }catch(Exception err){Note("tuning.txt "+err.Message);return false;}
 }
 void ApplyFeel(string[] lines){
     float scale=.90f,delay=.06f,inertia=.75f;
     foreach(string line in lines){
       var pair=line.Split('#')[0].Trim().Split('=');
       if(pair.Length<2)continue;
       string key=pair[0].Trim();float val;
       if(!float.TryParse(pair[1].Trim(),NumberStyles.Float,CultureInfo.InvariantCulture,out val)||float.IsNaN(val)||float.IsInfinity(val))
         throw new InvalidDataException(key);
       if(key=="TurnInertia")inertia=Mathf.Clamp(val,.35f,1.5f);
       if(key=="MovementScale")scale=Mathf.Clamp(val,.65f,1.15f);
       if(key=="SwordGapMs")delay=Mathf.Clamp(val,0,150)*.001f;
     }
     travelScale=scale;linkDelay=delay;turnInertia89=inertia;Note("Travel "+travelScale+" / extra sword gap "+linkDelay+" / turn inertia "+inertia);
 }
}
}
