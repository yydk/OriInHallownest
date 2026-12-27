using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // 21217 / 22224 / 22075 / 20896. The native reward is already committed
 // when the cinematic is enqueued. Never grant it again on resume or reload.
 const float Show93=24f/60,Sound93=38f/60;
 struct Cell93 {public bool blue,mana;public float from;}
 readonly Queue<Cell93> cells93=new Queue<Cell93>();
 Cell93 showing93;
 bool cellPlaying93,playSound93;
 float cellTime93;
 readonly float[] pulses93={-1,-1};
 readonly float[] before93=new float[2];
 readonly int[] queued93=new int[2];
 readonly Texture2D[] bursts93=new Texture2D[2];
 int pickupRoom93;
 readonly AudioSource[] cellSound93=new AudioSource[5];
 readonly float[] cellGain93=new float[5];
 internal bool CellVisible93{get{return cellPlaying93&&cellTime93>=Show93&&cellTime93<Show93+.4f;}}
 internal void AppendCell93(float[] v,Vector3 foot){
   var point=rig.CellPoint93-foot;
   v[2]=showing93.blue?93211:93210;v[3]=cellTime93-Show93;
   v[4]=point.x;v[5]=point.y;v[6]=1.8f*Scale;
 }
 void QueueCell93(bool blue,float previous){
   bool mana=blue^Has(5);int m=mana?1:0;
   if(queued93[m]++==0)before93[m]=previous;
   cells93.Enqueue(new Cell93{blue=blue,mana=mana,from=previous});
 }
 void CancelCells93(){
   cells93.Clear();cellPlaying93=false;
   for(int m=0;m<2;m++){pulses93[m]=-1;queued93[m]=0;}
 }
 void LoadBursts93(){
   if(bursts93[0]&&bursts93[1])return;
   try{
     using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"cell-hud93.bin")))){
       for(int m=1;m>=0;m--){
         var tex=bursts93[m]=new Texture2D(768,960,TextureFormat.RGBA32,false);
         tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Bilinear;
         tex.LoadRawTextureData(r.ReadBytes(768*960*4));tex.Apply(false,true);
       }
     }
   }catch(Exception e){Note("cell93 HUD "+e.Message);FreeBursts93();}
 }
 void FreeBursts93(){
   for(int m=0;m<2;m++)if(bursts93[m]){Destroy(bursts93[m]);bursts93[m]=null;}
 }
 void LoadCells93(){
   if(cellSound93[4])return;
   try{
     using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"cell-audio93.bin")))){
       for(int i=0;i<5;i++){
         int n=r.ReadInt32(),c=r.ReadInt32(),hz=r.ReadInt32();
         if(n<1||n>400000||c!=2||hz!=44100&&hz!=48000)throw new InvalidDataException();
         cellGain93[i]=r.ReadSingle();
         byte[] a=r.ReadBytes(n*c*2);var pcm=new float[n*c];
         for(int j=0;j<pcm.Length;j++)pcm[j]=(short)(a[2*j]|a[2*j+1]<<8)/32768f;
         var clip=AudioClip.Create("Ori | cell "+i,n,c,hz,false);clip.SetData(pcm,0);
         AudioSource src=cellSound93[i]=gameObject.AddComponent<AudioSource>();
         src.playOnAwake=false;src.spatialBlend=0;src.clip=clip;
       }
     }
   }catch(Exception e){Note("cell93 bank "+e.Message);FreeCellSound93();}
 }
 void ReleaseCells93(){
   CancelCells93();FreeBursts93();FreeCellSound93();
 }
 void FreeCellSound93(){
   for(int j=0;j<5;j++)if(cellSound93[j]){
     var src=cellSound93[j];src.Stop();Destroy(src.clip);Destroy(src);cellSound93[j]=null;
   }
 }
 void UpdateCells93(){
   if(!enabledOri||!ready||hero.cState==null||hero.cState.dead||hero.cState.hazardDeath){
     CancelCells93();return;
   }
   if(!cellPlaying93&&cells93.Count==0)return;
   if(GameManager.instance.isPaused||ShopOpen84||paneActive84)return;
   int room=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
   if(!cellPlaying93){
     // Let the native area title finish before a pending real reward.
     if(AreaTitle.instance&&AreaTitle.instance.gameObject.activeInHierarchy)return;
   if(waiting81.Count!=0||Acquiring81||!Usable(hero)||ownsClock||skill!=Skill.None||spell133!=null||swing!=null||
        !hero.cState.onGround||PlayerData.instance.atBench||dashTime>0||pauseEnd>0)return;
     LoadCells93();LoadBursts93();
     showing93=cells93.Dequeue();cellTime93=0;playSound93=false;pickupRoom93=room;
     cellPlaying93=true;rb.velocity=new Vector2(0,rb.velocity.y);
   }
   if(Acquiring81||hero.cState.transitioning||room!=pickupRoom93||hero.cState.recoiling||!hero.cState.onGround){
     if(!playSound93)cells93.Enqueue(showing93);
     cellPlaying93=false;return;
   }
   cellTime93+=Mathf.Min(Time.deltaTime,.05f);
   if(!playSound93&&cellTime93>=Sound93){
     playSound93=true;
     int m=showing93.mana?1:0;
     queued93[m]--;pulses93[m]=Time.time;before93[m]=showing93.from;
     var settings=GameManager.instance.gameSettings;
     double t=AudioSettings.dspTime+.008;
     for(int j=showing93.blue?3:0;j<(showing93.blue?5:3);j++){
       var src=cellSound93[j];if(!src)continue;
       src.volume=.72f*cellGain93[j]*Mathf.Clamp01(settings.masterVolume*.1f)*Mathf.Clamp01(settings.musicVolume*.1f);
       src.PlayScheduled(t);
     }
   }
   if(cellTime93>=Show93+.4f)cellPlaying93=false;
 }
 // The existing HUD owns layout, colors and swapped pools. Animate only
 // its presentation, without changing the real damage or energy ledger.
 void PulseCell93(bool mana,int j,int count,Vector2 pos,float d,Color color,ref float size,ref float full){
   int m=mana?1:0,visible=count-queued93[m];
   if(j>=visible){size=0;return;}
   float t=Time.time-pulses93[m];
   if(pulses93[m]<0||t<0||t>.76f){
     if(queued93[m]>0)full=Mathf.Min(full,Mathf.Clamp01(before93[m]-j));
     return;
   }
   if(j+1>before93[m])full=Mathf.Lerp(Mathf.Clamp01(before93[m]-j),full,(t-.21f*Mathf.Max(0,j-before93[m])/Mathf.Max(1,visible-before93[m]))/.14f);
   if(j!=visible-1)return;
   float u=Mathf.Clamp01(t/.38f),v=Mathf.Clamp01(t/.76f);
   size*=Mathf.SmoothStep(0,1,Mathf.Clamp01(u*2))+.66f*Mathf.Sin(u*Mathf.PI);
   Word(pos-Vector2.up*d*(1.1f+.89f*v),"+1",d*.93f,Alpha(Color.Lerp(Color.white,color,v),1-v*v));
 }
 // OriCellBar.NewCellEffectPrefab, drawn over the affected cell.
 void FlashCell93(bool mana,int j,int count,Vector2 p,float d){
   int m=mana?1:0;
   if(j!=count-queued93[m]-1||pulses93[m]<0||!bursts93[m])return;
   int frame=Mathf.FloorToInt((Time.time-pulses93[m])*60);
   if(frame<0||frame>=17)return;
   float r=d*3.7f,x=(frame%4)*.25f,y=1-(frame/4)*.2f;
   Paint(bursts93[m],Color.white);
   Vtx(p.x-r,p.y-r,x,y);Vtx(p.x+r,p.y-r,x+.25f,y);
   Vtx(p.x+r,p.y+r,x+.25f,y-.2f);Vtx(p.x-r,p.y+r,x,y-.2f);
 }
 void CompatCell93(){
   if(!CellVisible93||lumina.MoonCell93)return;
   float u=cellTime93-Show93;
   var pt=ScreenPoint(rig.CellPoint93);
   float size=Dim*.074f*Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min(u/.1f,(.278f-u)/.064f)));
   Mark(icons[17],pt,size*2,showing93.blue?sky:new Color(.44f,1,.2f));
   var core=CoreTexture95(showing93.blue);
   if(core)Mark(core,pt,size*(showing93.blue?2.65f:1.4f),Color.white);
   else Mark(gemTex[gems[showing93.blue?26:22].tex],pt,size,Color.white);
 }
}
}
