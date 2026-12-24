using UnityEngine;

namespace OriHall {
public partial class Bridge {
 Renderer liftActor98;
 float liftStart98;
 bool lifting98;
 void ClearLift98(){
   Mask84(liftActor98,false);
   liftActor98=null;lifting98=false;
 }
 // The monument swaps the live hero for a separate, tweened Knight Lift.
 // Leave its animator, tween, sounds, dialogue and dream transition intact.
 bool DrawLift98(HeroController h){
   var actor=liftActor98;
   if(!actor)return false;
   bool live=actor.enabled&&actor.gameObject.activeInHierarchy&&!h.cState.dead;
   Mask84(actor,live);
   if(!live){lifting98=false;return false;}
   if(!lifting98){liftStart98=Time.time;lifting98=true;}
   // S1-3117 at 30 Hz. Keep the section where the creature has Ori held
   // in the air, before the ground impact. The rest is under the black fade.
   float elapsed=Time.time-liftStart98;
   float clock=Mathf.Lerp(27f,41f,Mathf.Clamp01(elapsed/1.62f))/30f;
   var foot=actor.transform.position-Vector3.up*.72f;
   rig.Draw("PinRavage",1,false,Time.deltaTime,stage3D.ModelOrigin(foot),Scale,true,actor,false,null,clock);
   native.forceRenderingOff=true;
   liveLeaf=0;featherRig.Hide();blade.Hide();
   lumina.Draw(foot,native,Time.deltaTime,false);
   stage3D.Show(foot,actor,false,Vector3.zero,lumina.BodyTexture);
   return true;
 }
}
}
