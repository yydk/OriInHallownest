using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Keep the native animation events in charge of timing, control and item awards.
 // Dummy actors, the dedicated ability ceremony and the bench own their own poses.
 string Act87(HeroController h){
   if(!waterActor86||waterActor86.CurrentClip==null||h.cState.dead||h.cState.hazardDeath||
       h.cState.hazardRespawning||Acquiring81||benchPose70)return null;
   var k=waterActor86.CurrentClip.name;
   if(k=="Challenge Start"||k=="Challenge End")return k;
   if(k=="Prostrate"||k=="Prostrate Rise"||k=="Wake Up Ground"||k=="Respawn Wake"||k=="Wake To Sit"||k=="Wake")return k;
   if(k.StartsWith("Collect Normal ")||k.StartsWith("Collect Heart Piece")||k=="Collect StandToIdle"||
     k=="Collect Magical 1"||k=="Collect Magical 2"||k=="Collect Magical 3"||k=="Collect Magical 3b"||k=="Collect SD 1"||k=="Collect SD 1 Back")return k;
   return null;
 }
 float stand87,challengeYaw89;
 void Present87(string clip,ref string key,ref bool loop,ref float clock){
   var a=waterActor86;
   float u=Mathf.Clamp01(a.ClipTimeSeconds*a.CurrentClip.fps/Mathf.Max(1,a.CurrentClip.frames.Length-1));
   if(clip=="Challenge Start"||clip=="Challenge End"){
     // The Knight holds the last frame until the encounter releases it.
     // Keep the native head, ears and tail moving throughout that wait.
     bool thrones=UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="Fungus2_15";
     bool draw=clip=="Challenge Start";
     key=thrones?"IdleLookDistanceBackRight":"IdleLookDistanceUpOnCenter";loop=true;
     float turn=draw?Mathf.SmoothStep(0,1,(u-.06f)/.43f):1-Mathf.SmoothStep(0,1,u);
     challengeYaw89=turn*(thrones?-51:-61);
     stand87=1-turn;return;
   }
   if(clip=="Prostrate"){key="OriSleepLoop";loop=true;return;}
   if(clip=="Prostrate Rise"||clip.StartsWith("Wake")||clip=="Respawn Wake"){
     key="OriWakeUp";
     // The native rise begins at about 4.4 seconds in Ori's wake-up scene.
     // Shorten the preceding drowsy stretch to fit HK's control window.
     clock=u<.32f?4.38f*(u/.32f):Mathf.Lerp(4.38f,rig.Duration(key),(u-.32f)/.68f);
     stand87=Mathf.SmoothStep(0,1,(u-.84f)/.16f);return;
   }
   bool down=clip.EndsWith(" 1")||clip=="Collect Heart Piece";
   bool up=clip.EndsWith(" 3")||clip.EndsWith(" 3b")||clip.EndsWith(" End")||clip=="Collect StandToIdle"||clip=="Collect SD 1 Back";
   key="Crouch";loop=true;clock=rig.Duration(key)*(.2f+.08f*Mathf.Sin(3*Time.time));
   stand87=down?1-Mathf.SmoothStep(0,1,u/.69f):up?Mathf.SmoothStep(0,1,u):0;
 }
}
}
