using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace OriHall {
 sealed class SkyLight82:MonoBehaviour {
   Vector3 pos;float phase,rise;
   public Transform spokes,inner;
   public void Set(Vector3 p,float a,float drift){pos=p;phase=a;rise=drift;transform.position=p;}
   void Update(){
     float t=Time.time;
     transform.position=pos+Vector3.up*(rise*Mathf.Sin(phase+t*1.75f));
     if(spokes!=null)spokes.localRotation=Quaternion.Euler(0,0,phase*57.3f+t*22);
     if(inner!=null)inner.localRotation=Quaternion.Euler(0,0,phase*35-t*34);
   }
 }
 public partial class Bridge {
   // Indices into the same Moon4502 textures that the native renderer uses.
   // The map uses world-space quads so the light remains visible outside the
   // puppet's local render target and in the F10 fallback.
   static readonly string[] lampNames82={"radialGlow3","spiritLanternSparkleRotating2","spiritLanternSparkleRotating3","spiritLanternSparkle"};
   static readonly int[] art82={48,62,88,99};
   readonly Material[] lights82=new Material[4];
   Mesh square82;
   Sprite fallbackLamp82;
   bool lampFail82;
   void ReleaseLights82(){
     foreach(var m in lights82)if(m!=null){Destroy(m.mainTexture);Destroy(m);}
     if(square82!=null)Destroy(square82);
     if(fallbackLamp82!=null)Destroy(fallbackLamp82);
   }
   bool LoadLights82(){
     if(lampFail82)return false;
     if(square82!=null)return true;
     try{
       var shader=Shader.Find("Legacy Shaders/Particles/Additive");
       if(shader==null||!shader.isSupported)throw new InvalidDataException("additive");
       using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"moon45.bin")))){
         if(System.Text.Encoding.ASCII.GetString(r.ReadBytes(8))!="Moon4502")throw new InvalidDataException("moon pack");
         r.BaseStream.Position=28;
         int programs=r.ReadInt32(),count=r.ReadInt32();r.ReadInt32();
         if(programs>768||count<=99)throw new InvalidDataException("moon count");
         for(int j=0;j<programs;j++){r.ReadInt32();int size=r.ReadInt32();r.BaseStream.Seek(size,SeekOrigin.Current);}
         for(int i=0,n=0;i<count&&n<art82.Length;i++){
           int w=r.ReadInt32(),h=r.ReadInt32(),levels=r.ReadInt32(),fmt=r.ReadInt32(),size=r.ReadInt32();
           if(i!=art82[n]){r.BaseStream.Seek(size,SeekOrigin.Current);continue;}
           if(w!=(n==0?1024:512)||h!=w||fmt!=(n==3?10:12)||size>1500000)throw new InvalidDataException("lantern art");
           var t=new Texture2D(w,h,(TextureFormat)fmt,levels>1);
           t.name=lampNames82[n];t.wrapMode=TextureWrapMode.Clamp;t.LoadRawTextureData(r.ReadBytes(size));t.Apply(false,true);
           var m=lights82[n]=new Material(shader);m.mainTexture=t;m.renderQueue=3090;
           m.SetColor("_TintColor",new Color(.5f,.5f,.5f,1));
           n++;
         }
       }
       square82=new Mesh();square82.name="Spirit lantern";
       square82.vertices=new[]{new Vector3(-.5f,-.5f),new Vector3(-.5f,.5f),new Vector3(.5f,.5f),new Vector3(.5f,-.5f)};
       square82.uv=new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};
       square82.colors=new[]{Color.white,Color.white,Color.white,Color.white};square82.triangles=new[]{0,1,2,2,3,0};
       square82.RecalculateBounds();return true;
     }catch(Exception e){lampFail82=true;Note("Lantern light fallback "+e.Message);return false;}
   }
   MeshRenderer Ray82(Transform parent,int tex,float span,Color tint){
     var go=new GameObject(lampNames82[tex]);go.transform.SetParent(parent,false);
     go.transform.localScale=new Vector3(span,span,1);
     go.AddComponent<MeshFilter>().sharedMesh=square82;
     var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=lights82[tex];
     var props=new MaterialPropertyBlock();props.SetColor("_TintColor",tint);
     renderer.SetPropertyBlock(props);renderer.sortingOrder=9;
     return renderer;
   }
   // World positions in the supplied 1.5.78 rooms. Stable tags are printed on the
   // route sheet only. No colliders, respawns, damage immunity or changes to gates.
   struct Pin84 {
     public string room,tag;public float x,y,drift;
     public Pin84(string level,string id,float x0,float y0,float rise=.04f){
       room="White_Palace_"+level;tag=id;x=x0;y=y0;drift=rise;
     }
   }
   static readonly Pin84[] whiteLights84={
     // Preserve player-facing identifiers and positions when removing the others.
     new Pin84("13","B4",100f,230.20f),new Pin84("13","B7",67f,230.20f),
     new Pin84("13","B10",34f,230.20f),
     new Pin84("18","P1",250.5f,12.35f)
   };
   // Palace labels only identify Ori lights. Native lamps stay purely decorative.
   void LightLabels84(){
     bool labels=Key(KeyCode.F1);
     if(!labels||!Practice)return;
     var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
     if(scene.handle!=lightScene71||!scene.name.StartsWith("White_Palace_"))return;
     float s=Dim;
     foreach(var lamp in lamps71){
       if(!lamp.Live)continue;
       Vector2 at=lamp.At,p=ScreenPoint(at);
       if(p.x<0||p.x>DisplayWidth||p.y<0||p.y>Screen.height)continue;
       if(lamp.tag84==null)continue;
       float half=s*.035f;
       p.y=Mathf.Clamp(p.y-.084f*s,.03f*s,Screen.height-.03f*s);
       p.x=Mathf.Clamp(p.x,half,DisplayWidth-half);
       Box(p.x-half,p.y-s*.02f,half*2,s*.04f,new Color(.016f,.043f,.087f,.88f));
       Word(p,lamp.tag84,.023f*s,new Color(1,.84f,.35f));
     }
   }
   void AddLights82(Scene scene){
     if(scene.name=="Mines_30"||scene.name=="Mines_31"){
       bool back=scene.name=="Mines_31";
       for(int i=1;i<=3;i++)
         PlaceLight84(scene,i.ToString(),back?46+i*36:Mathf.Lerp(14,143,i*.25f),back?11.5f:9.6f,.16f,2.1f*i);
       return;
     }
     int j=0;
     foreach(var pin in whiteLights84)if(pin.room==scene.name)
       PlaceLight84(scene,pin.tag,pin.x,pin.y,pin.drift,2.1f*(++j));
   }
   void PlaceLight84(Scene scene,string id,float x,float y,float drift,float phase){
       bool packed=LoadLights82();
       var go=new GameObject("Ori | spirit lantern "+id);
       UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go,scene);
       var lamp=go.AddComponent<SkyLight82>();
       lamp.Set(new Vector3(x,y,-.47f),phase,drift);
       Renderer core;
       if(packed){
         Ray82(go.transform,0,6.8f,new Color(.50f,.28f,.022f,.75f));
         Ray82(go.transform,0,2.6f,new Color(.99f,.71f,.22f,1));
         lamp.spokes=Ray82(go.transform,1,3.40f,new Color(.64f,.48f,.21f,.72f)).transform;
         lamp.inner=Ray82(go.transform,2,2.27f,new Color(.92f,.79f,.42f,.88f)).transform;
         core=Ray82(go.transform,3,1.85f,new Color(.95f,.88f,.61f,1));
       }else{
         var sr=go.AddComponent<SpriteRenderer>();var t=icons[17];
         if(fallbackLamp82==null)fallbackLamp82=Sprite.Create(t,new Rect(0,0,t.width,t.height),Vector2.one*.5f,t.width/2.7f);
         sr.sprite=fallbackLamp82;
         sr.sortingOrder=10;sr.color=new Color(1,.92f,.5f);core=sr;
       }
       if(drift<.1f)go.transform.localScale=Vector3.one*.78f;
       lamps71.Add(new Lamp71{part=core,tag84=id});
   }
 }
}
