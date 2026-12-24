using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // The WotW B start, its reading loop and its exit share one rig.
 internal float AcquisitionTime92 {get{return ritual90&&acquireClock81<Raise90?acquireClock81:-1;}}
 void Begin90(string key){
   ending90=-1;sentBoom90=sentLevel90=false;
   ritual90=(Growth81||MaxRoute105||taking96!=0)&&!(key=="fireballLevel"&&played88&&templeActor88)&&
     key!="trinity84"&&!key.EndsWith("2")&&LoadTree90();
   if(!ritual90)return;
   int music=key=="hasDash"?3:key=="fireballLevel"?5:key=="bomb84"?6:4;
   // Prime both streams before either one starts. The music holds its
   // original sample indices, so all shifts are measured from the entry cue.
   try{Clip90(music);Clip90(0);}catch(System.Exception e){Note("tree preload "+e.Message);}
   Sound90(music,.60f);Sound90(0,.66f);
 }
 void CreateFallback92(){
   flash90=new GameObject("Ori | oriGetAbilityTimeline");
   for(int j=0;j<4;j++){
     loops90[j]=art90[art90.Length-4+j].Make(flash90.transform,91+j);
     loops90[j].enabled=false;
   }
   for(int j=0;j<6;j++){
     var r=flares90[j]=Ray82(flash90.transform,0,1,Color.clear);
     r.sharedMaterial=rays90[j==0||j==4?0:j==1||j==5?1:j==2?2:3];
     r.sortingOrder=96+j;
   }
 }
 void Close90(bool cancelled){
   if(flash90){flash90.SetActive(false);Destroy(flash90);flash90=null;}
   if(cancelled&&ritual90)foreach(var s in sources90)if(s)s.Stop();
   ritual90=false;
 }
 void Ray90(int j,float span,float alpha,Color rgb,float angle=0){
   var r=flares90[j];r.enabled=alpha>.001f;if(!r.enabled)return;
   r.transform.localScale=new Vector3(span,span,1);
   r.transform.localRotation=Quaternion.Euler(0,0,angle);
   rgb.a=alpha;Paint90(r,rgb);
 }
 float Height90(){
   float f=Mathf.Clamp(acquireClock81*60,0,441);int i=(int)f;
   return Mathf.Lerp(heights90[i],heights90[Mathf.Min(441,i+1)],f-i)*Scale;
 }
 void DrawAbsorb90(Vector3 foot){
   if(!ritual90)return;
   // The compatibility meshes never overlay a Moon frame, even if F10
   // switches the renderer during playback.
   if(lumina.MoonAcquisition92){
     if(flash90&&flash90.activeSelf)flash90.SetActive(false);
     return;
   }
   if(!flash90)CreateFallback92();
   if(!flash90.activeSelf)flash90.SetActive(true);
   float t=acquireClock81;
   flash90.transform.position=foot+new Vector3(0,.88f,-.38f);
   // Each strip is an original curved mesh. Its first UV is the distance
   // along the strip. Clip across its native gradient instead of drawing lines.
   for(int j=0;j<4;j++){
     float u=(t-starts90[j])/3;
     var r=loops90[j];r.enabled=u>0&&u<1;
     if(!r.enabled)continue;
     var p=art90[art90.Length-4+j];
     float size=(j==3?.615f:.98f)*Mathf.Lerp(1,.12f,Mathf.SmoothStep(0,1,(u-.76f)*4.17f));
     r.transform.localScale=new Vector3(size,size,1);
     r.transform.localRotation=Quaternion.Euler(0,0,j%2==0?-13:13);
     float head=u*1.90f;
     int ix=Mathf.Min((int)(u*180),179);
     for(int k=0;k<p.colors.Length;k++){
       float v=p.uv[k].x,trail=head-v;
       float a=Mathf.Clamp01(trail*22)*Mathf.Clamp01((1.43f-trail)*.94f)*Mathf.Clamp01((1-u)*7f);
       p.colors[k]=new Color(1,1,1,a);
       p.vertices[k]=Vector3.Lerp(p.frames[ix][k],p.frames[ix+1][k],u*180-ix);
     }
     p.mesh.vertices=p.vertices;
     p.mesh.colors=p.colors;
   }
   float charge=Mathf.SmoothStep(0,1,t/5.18f);
   float hit=Mathf.Clamp01((t-5.18f)*6f)*Mathf.Clamp01((6.18f-t)*3.2f);
   float blast=Mathf.Clamp01((t-6)*15)*Mathf.Clamp01((6.94f-t)*1.15f);
   float aura=Mathf.Clamp01(t*2)*Mathf.Clamp01((7.34f-t)*.9f);
   var ice=new Color(.38f,.82f,1.5f);var moon=new Color(.64f,.9f,1.27f);
   Ray90(0,9+charge*10+blast*17,(.11f+charge*.19f)*aura+blast*1.08f,ice);
   Ray90(1,4+charge*4+blast*6,aura*(.042f+hit*.12f),moon,30*t);
   Ray90(2,10+charge*9+blast*22,hit*.21f+blast*.36f,moon,12);
   Ray90(3,16+charge*9,aura*(.017f+charge*.030f)+hit*.095f,ice,-22*t);
   Ray90(4,5.5f+blast*14,(hit*.38f+blast)*.74f,moon);
   float wave=Mathf.Clamp01((t-6.0327f)*1.44f);
   Ray90(5,2+wave*27,Mathf.Min(wave*9,1-wave)*.88f,ice);
 }
 bool Finish90(){
   if(ending90<0)ending90=acquireClock81;
   if(!sentLevel90){Sound90(2,.48f);sentLevel90=true;}
   return acquireClock81-ending90>=1.233334f;
 }
}
}
