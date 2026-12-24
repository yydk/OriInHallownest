using UnityEngine;
using System;
namespace OriHall {
// Unity 6 trial: the camera supplies motion only. Color remains under HK control.
[RequireComponent(typeof(Camera))]
internal sealed class Impulse:MonoBehaviour{
 Camera eye;
 float epoch,duration,amplitude;
 float[] xKeys=FeedbackCurves.ImpactX,yKeys=FeedbackCurves.ImpactY;
 float rate=1,zoom;
 public bool Playing{get{return Time.unscaledTime-epoch<duration;}}
 void Awake(){
   eye=GetComponent<Camera>();
   Bridge.Note("impact117 camera "+eye.name+" projection only, no radial displacement");
 }
 public void ResetLens(){Restore115();duration=0;amplitude=0;enabled=false;}
 public void Kick(float a,float seconds){Drive(a/.275f,.46666667f/seconds,0,0);}
 // Position XY comes from CameraShakeAsset. Translate Z to a short orthographic punch.
 public void Drive(float strength,float speed,float punch,int profile){
   float left=1-Mathf.Clamp01((Time.unscaledTime-epoch)/Mathf.Max(duration,.001f));
   if(enabled&&amplitude*left*left>strength&&profile!=1)return;
   xKeys=profile==1?FeedbackCurves.HurtX:profile==2?FeedbackCurves.GeneralX:FeedbackCurves.ImpactX;
   yKeys=profile==1?FeedbackCurves.HurtY:profile==2?FeedbackCurves.GeneralY:FeedbackCurves.ImpactY;
   epoch=Time.unscaledTime;rate=speed;
   duration=yKeys[yKeys.Length-4]/speed;amplitude=strength;zoom=punch;enabled=true;
 }
 // tk2dCamera owns its projection during OnPreCull. Apply the original camera
 // curves just for this render and always restore its exact projection.
 // No OnRenderImage callback, temporary color target or global shader state.
 Matrix4x4 prior115;
 bool projected115;
 void Restore115(){
   if(!projected115)return;
   projected115=false;
   if(eye)eye.projectionMatrix=prior115;
 }
 void OnPostRender(){Restore115();}
 void OnDisable(){Restore115();}
 void OnPreRender(){
   Restore115();
   if(!eye||!eye.orthographic||!Playing||duration<=0||amplitude<=0)return;
   float t=Time.unscaledTime-epoch;
   if(t<0||t>=duration)return;
   float vspan=2*eye.orthographicSize;if(vspan<.1f)vspan=18;
   float aspect=(float)Mathf.Max(1,eye.pixelWidth)/Mathf.Max(1,eye.pixelHeight);
   float local=Mathf.Min(duration*rate,Mathf.Max(.0045f,t*rate));
   float force=amplitude*Mathf.Clamp01((duration-t)*34)/vspan;
   float dx=force*SourceCurves.At(xKeys,local)/aspect;
   float dy=force*SourceCurves.At(yKeys,local);
   float push=zoom*Mathf.Max(0,SourceCurves.At(FeedbackCurves.ImpactZ,local))*Mathf.Clamp01(1-t/.15f);
   float crop=Mathf.Min(.08f,Mathf.Max(Mathf.Abs(dx),Mathf.Abs(dy))*2+push);
   if(crop<.000001f)return;
   // Invert the prior UV lookup: src = .5 + (dst - .5)*(1-crop) + delta.
   float inv=1f/(1f-crop);
   var correction=Matrix4x4.identity;
   correction.m00=correction.m11=inv;
   correction.m03=-2f*dx*inv;correction.m13=-2f*dy*inv;
   prior115=eye.projectionMatrix;
   projected115=true;eye.projectionMatrix=correction*prior115;
 }

}
public partial class Bridge{
 Impulse pulseFX;
 Impulse Lens(){
   var cam=Camera.main;if(cam==null)return null;
   if(pulseFX==null||pulseFX.gameObject!=cam.gameObject){
     StopShock();
     pulseFX=cam.GetComponent<Impulse>();
     if(pulseFX==null)pulseFX=cam.gameObject.AddComponent<Impulse>();
     pulseFX.enabled=false;
   }
   return pulseFX;
 }
 void UpdateShock(){if(pulseFX!=null&&pulseFX.enabled&&!pulseFX.Playing)pulseFX.enabled=false;}
 void StopShock(){if(pulseFX!=null)pulseFX.ResetLens();StopRumble();EndHitPause();nextPause=nextShake=0;}
 void Shake(float amp,float length){
   var fx=Lens();if(fx!=null)fx.Kick(amp,length);
 }

}
}
