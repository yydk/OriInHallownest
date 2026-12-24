using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace OriHall {
public partial class Bridge {
 // The level272 bake now contains only acquisition ribbons, flare maps and icons.
 const float Raise90=7.35f;
 sealed class Piece90 {
   public Mesh mesh;public Material material;public int id;
   public Vector2[] uv;public Color[] colors;public Vector3[] vertices;public Vector3[][] frames;
   public MeshRenderer Make(Transform parent,int order){
     var go=new GameObject("Ori | "+id);go.transform.SetParent(parent,false);
     go.AddComponent<MeshFilter>().sharedMesh=mesh;
     var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=material;r.sortingOrder=order;
     return r;
   }
 }
 Texture2D[] treeTex90;
 Piece90[] art90;
 readonly float[] heights90=new float[442],starts90=new float[4];
 readonly Material[] rays90=new Material[4];
 readonly MeshRenderer[] loops90=new MeshRenderer[4],flares90=new MeshRenderer[6];
 readonly MaterialPropertyBlock tint90=new MaterialPropertyBlock();
 readonly AudioClip[] audio90=new AudioClip[7];
 readonly AudioSource[] sources90=new AudioSource[4];
 GameObject grove90,flash90,seed90;
 Transform feather90;
 MeshRenderer halo90,star90;
 Sprite featherArt90;
 Texture2D dashArt90,wingsArt90;
 internal bool Layer90{get{return ritual90;}}
 bool failed90,canTake90,ritual90,sentBoom90,sentLevel90,previousW90;
 int groveScene90;
 float ending90;
 Vector3 base90;
 Texture2D GiftArt90(BinaryReader b){
   var t=new Texture2D(256,256,TextureFormat.DXT5,false);t.LoadRawTextureData(b.ReadBytes(65536));
   t.wrapMode=TextureWrapMode.Clamp;t.Apply(false,true);return t;
 }
 bool LoadTree90(){
   if(failed90)return false;
   if(art90!=null)return true;
   try{
     if(!LoadLights82())throw new InvalidDataException("lantern");
     var additive=lights82[0].shader;
     using(var b=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"tree90.bin")))){
       if(b.ReadInt32()!=91272)throw new InvalidDataException("ability90");
       int count=b.ReadInt32(),n=b.ReadInt32();
       if(count<1||count>8||n!=0)throw new InvalidDataException("ability90 textures");
       treeTex90=new Texture2D[count];
       for(int i=0;i<count;i++){
         int w=b.ReadInt32(),h=b.ReadInt32();
         var t=treeTex90[i]=new Texture2D(w,h,TextureFormat.RGBA32,false);
         t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Trilinear;
         t.LoadRawTextureData(b.ReadBytes(checked(w*h*4)));t.Apply(false,true);
       }
       art90=new Piece90[n+4];
       for(int i=0;i<art90.Length;i++){
         var p=art90[i]=new Piece90();p.id=b.ReadInt32();int tex=b.ReadInt32();
         int nv=b.ReadInt32(),nt=b.ReadInt32();
         var v=p.vertices=new Vector3[nv];var uv=p.uv=new Vector2[nv];var ix=new int[nt];p.colors=new Color[nv];
         for(int j=0;j<nv;j++){
           v[j]=new Vector3(b.ReadSingle(),b.ReadSingle(),0);uv[j]=new Vector2(b.ReadSingle(),b.ReadSingle());
           p.colors[j]=Color.white;
         }
         for(int j=0;j<nt;j++)ix[j]=b.ReadUInt16();
         p.mesh=new Mesh();p.mesh.vertices=v;p.mesh.uv=uv;p.mesh.colors=p.colors;p.mesh.triangles=ix;
         p.material=new Material(additive);p.material.mainTexture=treeTex90[tex];
         p.material.renderQueue=3091;p.material.SetColor("_TintColor",new Color(.29f,.64f,1.12f,.78f));
       }
       for(int j=0;j<4;j++){
         rays90[j]=new Material(additive);rays90[j].mainTexture=treeTex90[b.ReadInt32()];rays90[j].renderQueue=3092;
       }
       for(int j=0;j<442;j++)heights90[j]=b.ReadSingle();
       for(int j=0;j<4;j++)starts90[j]=b.ReadSingle();
       for(int j=0;j<4;j++){
         var p=art90[n+j];p.frames=new Vector3[181][];
         for(int i=0;i<=180;i++){
           var frame=p.frames[i]=new Vector3[p.vertices.Length];
           for(int k=0;k<frame.Length;k++)frame[k]=new Vector3(b.ReadSingle(),b.ReadSingle(),0);
         }
         // The untrimmed strip UV controls the dissolve. The sampled
         // atlas region is only nine texels wide and must not stretch
         // two fully transparent margins across the length of the loop.
         var grad=(Vector2[])p.uv.Clone();
         for(int k=0;k<grad.Length;k++)grad[k].x=.50f+.24f*(grad[k].x-.5f);
         p.mesh.uv=grad;p.mesh.MarkDynamic();
       }
       dashArt90=GiftArt90(b);wingsArt90=GiftArt90(b);
       if(b.BaseStream.Position!=b.BaseStream.Length)throw new InvalidDataException("tree90 size");
     }
     return true;
   }catch(Exception e){failed90=true;Note("bashTree load "+e);return false;}
 }
 void ReleaseTree90(){
   if(grove90)Destroy(grove90);if(flash90)Destroy(flash90);
   if(featherArt90)Destroy(featherArt90);if(dashArt90)Destroy(dashArt90);if(wingsArt90)Destroy(wingsArt90);
   if(treeTex90!=null)foreach(var t in treeTex90)if(t)Destroy(t);
   if(art90!=null)foreach(var p in art90)if(p!=null){Destroy(p.material);Destroy(p.mesh);}
   foreach(var m in rays90)if(m)Destroy(m);
   foreach(var a in sources90)if(a)Destroy(a.gameObject);
   foreach(var c in audio90)if(c)Destroy(c);
 }
 AudioClip Clip90(int index){
   if(audio90[index])return audio90[index];
   using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"sound90.bin")))){
     for(int i=0;i<=index;i++){
       int n=r.ReadInt32(),channels=r.ReadInt32(),hz=r.ReadInt32();
       var total=checked(n*channels);
       if(index!=i){r.BaseStream.Position+=total*2;continue;}
       byte[] v=r.ReadBytes(total*2);var pcm=new float[total];
       for(int j=0;j<total;j++)pcm[j]=(short)(v[j*2]|(v[j*2+1]<<8))/32768f;
       var s=AudioClip.Create("Ori tree "+index,n,channels,hz,false);s.SetData(pcm,0);audio90[i]=s;
     }
   }
   return audio90[index];
 }
 void Sound90(int i,float gain){
   try{
     int j=Mathf.Min(i,3);
     var src=sources90[j];
     if(!src){
       var node=new GameObject("Ori | ability tree "+j);node.transform.SetParent(transform,false);
       src=sources90[j]=node.AddComponent<AudioSource>();src.playOnAwake=false;src.spatialBlend=0;
     }
     var s=GameManager.instance.gameSettings;
     src.Stop();src.clip=Clip90(i);
     src.volume=gain*Mathf.Clamp01(s.masterVolume*.1f)*Mathf.Clamp01((i>=3?s.musicVolume:s.soundVolume)*.1f);
     // Wwise MusicTrack entry cues. Preserve the source samples for editing.
     int cue=i<3?0:Mathf.RoundToInt((i==6?3.96137434f:4.07894737f)*src.clip.frequency);
     src.timeSamples=cue;src.Play();
   }catch(Exception e){Note("tree music "+e.Message);}
 }
 void Paint90(MeshRenderer r,Color color){
   tint90.SetColor("_TintColor",color);r.SetPropertyBlock(tint90);
 }
 void Station90(){
   var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
   bool w=Key(KeyCode.W),press=w&&!previousW90;previousW90=w;
   canTake90=false;
   if(scene.handle!=groveScene90){
     if(grove90)Destroy(grove90);grove90=null;groveScene90=scene.handle;
   }
   if(!Growth81||!growthReady81||scene.name!="Fungus2_02")return;
   if(!enabledOri||!ready||hero.cState==null||progress81.feather){
     if(grove90&&grove90.activeSelf)grove90.SetActive(false);
     return;
   }
   if(!grove90){
     if(icons==null||!icons[10])return;
     grove90=new GameObject("Ori | Ku feather");
     base90=new Vector3(32,5,hero.transform.position.z-.2f);
     grove90.transform.position=base90;
     seed90=new GameObject("Ori | core");seed90.transform.SetParent(grove90.transform,false);
     var img=icons[10];var go=new GameObject("Ori | feather");feather90=go.transform;feather90.SetParent(seed90.transform,false);
     if(!featherArt90)featherArt90=Sprite.Create(img,new Rect(0,0,img.width,img.height),new Vector2(.5f,.5f),Mathf.Max(img.width,img.height)/2.15f,0,SpriteMeshType.FullRect);
     var r=go.AddComponent<SpriteRenderer>();r.sprite=featherArt90;r.sortingOrder=15;
     if(LoadLights82()){
       halo90=Ray82(seed90.transform,0,3.8f,new Color(.12f,.55f,.95f,.7f));halo90.sortingOrder=82;
       star90=Ray82(seed90.transform,1,2.7f,new Color(.45f,.83f,1,.086f));star90.sortingOrder=83;
     }
   }
   if(!grove90.activeSelf)grove90.SetActive(true);
   seed90.transform.localPosition=Vector3.up*(2.25f+.13f*Mathf.Sin(Time.time*2.3f));
   feather90.localRotation=Quaternion.Euler(0,0,Mathf.Sin(Time.time*1.4f)*7);
   if(star90)star90.transform.localRotation=Quaternion.Euler(0,0,Time.time*22);
   if(halo90)Paint90(halo90,new Color(.10f,.48f,.93f,.083f+.035f*Mathf.Sin(Time.time*3)));
   canTake90=Usable(hero)&&hero.cState.onGround&&!hero.cState.transitioning&&!hero.cState.dead&&
     !GameManager.instance.isPaused&&!ShopOpen84&&!wheel&&!Aiming&&!Acquiring81&&!PlayerData.instance.atBench&&
     skill==Skill.None&&swing==null&&dashTime<=0&&Mathf.Abs(Center.x-base90.x)<1.65f&&Mathf.Abs(Center.y-base90.y-.6f)<.8f;
   if(!canTake90||!press)return;
   canTake90=false;grove90.SetActive(false);
   if(rb)rb.velocity=Vector2.zero;
   progress81.feather=true;
   StartExtraGift81("feather84");
 }
 void Prompt90(){
   if(!canTake90||!grove90||!Camera.main||!Growth81||!hero)return;
   var v=Camera.main.WorldToScreenPoint(base90+Vector3.up*3.75f);if(v.z<0)return;
   var p=new Vector2(v.x+(DisplayWidth-Screen.width)*.5f,Screen.height-v.y);
   string msg="按 "+Label93(2)+"　拾取羽毛";
   RectMark(icons[17],p.x-Dim*.235f,p.y-Dim*.059f,Dim*.47f,Dim*.118f,new Color(.004f,.009f,.03f,1));
   Word(p+Vector2.one,msg,Dim*.030f,Color.black);Word(p,msg,Dim*.030f,Color.white);
 }
}
}
