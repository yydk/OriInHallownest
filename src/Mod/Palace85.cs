using System;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace OriHall {
// The pool can reissue the same effect to the Knight after an F6 toggle.
sealed class Pierce85:MonoBehaviour {
 Renderer body;
 bool masked,previous;
 public void HideBody(){
   body=GetComponent<Renderer>();
   if(body==null||masked)return;
   previous=body.forceRenderingOff;body.forceRenderingOff=true;masked=true;
 }
 void OnDisable(){
   if(masked&&body!=null)body.forceRenderingOff=previous;
   masked=false;
 }
}
public partial class Bridge {
 float spikeAt85=-20;
 internal float SpikePulse85 {get{
   float t=Time.time-spikeAt85;
   if(!enabledOri||t<0||t>=.192f||hero==null||!hero.cState.hazardDeath)return 0;
   return t<.045f?Mathf.SmoothStep(.18f,1,t/.045f):Mathf.SmoothStep(1,0,(t-.045f)/.147f);
 }}
 void BeginSpike85(HeroController h,float angle){
   spikeAt85=Time.time;
   if(h.spikeDeathPrefab==null)return;
   var burst=h.spikeDeathPrefab.Spawn();
   if(!burst)return;
   burst.transform.position=h.transform.position;
   var mask=burst.GetComponent<Pierce85>()??burst.AddComponent<Pierce85>();mask.HideBody();
   var f=burst.GetComponent<PlayMakerFSM>();
   if(f!=null)FSMUtility.SetFloat(f,"Spike Direction",angle*Mathf.Rad2Deg);
 }
 Renderer dreamActor85;
 tk2dSpriteAnimator dreamClip85;
 void DrawDream85(HeroController h){
   // Use the actor pivot, never the changing bounds of the arrival flash.
   var foot=hull.enabled?new Vector3(hull.bounds.center.x,hull.bounds.min.y,h.transform.position.z):dreamActor85.transform.position-1.41f*Vector3.up;
   float u=.45f;
   if(dreamClip85&&dreamClip85.CurrentClip!=null)
     u=Mathf.Clamp01(dreamClip85.ClipTimeSeconds/Mathf.Max(.01f,dreamClip85.CurrentClip.Duration));
   string k=u<.20f?"FallToCrouch":u<.88f?"Crouch":"Idle";
   float t=k=="FallToCrouch"?u*1.65f:k=="Crouch"?rig.Duration(k)*(.18f+.045f*Mathf.Sin(4*u)):0;
   rig.Draw(k,1,k=="Crouch",Time.deltaTime,stage3D.ModelOrigin(foot),Scale,h.cState.facingRight,native,false,null,t,null,0);
   liveLeaf=0;featherRig.Hide();blade.Hide();if(gear!=null){gear[0].Hide();gear[1].Hide();}
   lumina.Draw(foot,native,Time.deltaTime,false);
   stage3D.Show(foot,dreamActor85,false,Vector3.zero,lumina.BodyTexture);
   native.forceRenderingOff=true;
 }
}
}
