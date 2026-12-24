using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Rendering;
namespace OriHall {
internal sealed partial class SpiritLight {
 // The source shaders run unchanged in a private D3D11 command list. The host
 // only has to place this transparent additive surface in Hollow Knight's sort order.
 internal const int HitFloats=13,HitEnd=2+72*HitFloats;
 internal const int PathBase=HitEnd+2+564*2,PathFloats=50,PathCount=24;
 sealed class MoonSurface {
   [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true,ExactSpelling=true)]
   static extern IntPtr LoadLibraryExW(string file,IntPtr h,uint flags);
   [DllImport("kernel32.dll",CharSet=CharSet.Ansi,ExactSpelling=true)]
   static extern IntPtr GetProcAddress(IntPtr h,string name);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Init(IntPtr target,[In]byte[] data,int size);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int PortraitFn(IntPtr target);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int RitualFn([In]byte[] data,int size);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Submit([In]float[] data,int size);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate IntPtr EventFn();
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int Counter();
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate void CloseFn();
   static IntPtr library;
   static T Bind<T>(string name)where T:class{
     var p=GetProcAddress(library,name);if(p==IntPtr.Zero)throw new MissingMethodException(name);
     return (T)(object)Marshal.GetDelegateForFunctionPointer(p,typeof(T));
   }
   Init init;
   Submit send;
   PortraitFn attach;
   public RenderTexture portrait;
   public bool portraitReady;
   Counter count;
   CloseFn close;
   IntPtr render;
   RenderTexture target;
   MeshRenderer view;
   Mesh mesh;
   Material ink;
   const int W=1344,H=756,Capacity=72,Stride=HitFloats;
   const string AssetDigest="93E430FABB28E071AF30EF7E0CDA94A123B7BE116F96325B6950609367010765";
   const int Actor=PathBase+PathCount*PathFloats;
   const string RitualDigest="F15EF48985CF362695CEEF68D752337946D68165ADA64181254A1B17330842A1";
   public bool ritualReady,cellReady93;
   const string CellDigest="32B0D9BF5C36AC42FDCDD24EBA149D0680C604639BDB2D1DF8753BCC996505DA";
   bool lastRitual;
   readonly float[] data=new float[Actor+2+76*12];
   public bool available,active=true;
   public int submitted;
   float lastDraw=-1;
   int pausedFrame=-1;
   public int Executed{get{return count!=null?count():0;}}
   public void Hide(){if(view!=null)view.enabled=false;}
   void Prepare(){
     string file=Path.Combine(PublicRuntime.Folder,"moon45.bin");
     byte[] pack=File.ReadAllBytes(file);
     using(var sha=SHA256.Create())if(BitConverter.ToString(sha.ComputeHash(pack)).Replace("-","")!=AssetDigest)throw new InvalidDataException("moon45.bin checksum");
     if(!target.IsCreated()&&!target.Create())throw new InvalidOperationException("render texture");
     int rc=init(target.GetNativeTexturePtr(),pack,pack.Length);
     if(rc!=0)throw new InvalidOperationException("D3D11 initialization "+rc);
     cellReady93=ritualReady=false;
     try{
       var extra=File.ReadAllBytes(Path.Combine(PublicRuntime.Folder,"ritual92.bin"));
       using(var sha=SHA256.Create())if(BitConverter.ToString(sha.ComputeHash(extra)).Replace("-","")!=RitualDigest)throw new InvalidDataException("ritual92.bin checksum");
       int result=Bind<RitualFn>("MoonRitual")(extra,extra.Length);
       if(result!=0)throw new InvalidOperationException("MoonRitual "+result);
       ritualReady=true;
       Bridge.Note("Moon92 level272 / core / 4 strips / 4 converge / 17 emitters / 1+3+5+7");
     }catch(Exception e){Bridge.Note("Moon92 using compatibility acquisition. "+e.Message);}
     if(ritualReady)try{
       var cell=File.ReadAllBytes(Path.Combine(PublicRuntime.Folder,"cell93.bin"));
       using(var sha=SHA256.Create())if(BitConverter.ToString(sha.ComputeHash(cell)).Replace("-","")!=CellDigest)throw new InvalidDataException("cell93.bin checksum");
       int rc93=Bind<RitualFn>("MoonCell")(cell,cell.Length);
       if(rc93!=0)throw new InvalidOperationException("MoonCell "+rc93);
       cellReady93=true;Bridge.Note("Moon93 hand pickups 2138 / 2091");
     }catch(Exception e){Bridge.Note("Moon93 pickup unavailable. "+e.Message);}
   }
   void BindPortrait(){
     if(!portrait.IsCreated()&&!portrait.Create())throw new InvalidOperationException("portrait target");
     int code=attach(portrait.GetNativeTexturePtr());
     if(code!=0)throw new InvalidOperationException("portrait "+code);
     Bridge.Note("Moon skinned body 15235 / emission 15244 / leaf 15234+15245");
   }
   public void Start(Transform owner,int layer){
     try{
       if(IntPtr.Size!=8||Application.platform!=RuntimePlatform.WindowsPlayer||SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Direct3D11||
          SystemInfo.graphicsShaderLevel<50||SystemInfo.supportedRenderTargetCount<4||!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf))throw new NotSupportedException(SystemInfo.graphicsDeviceType.ToString());
       var shader=Shader.Find("Legacy Shaders/Particles/Additive");
       if(shader==null||!shader.isSupported)throw new NotSupportedException("compositor");
       if(library==IntPtr.Zero)library=LoadLibraryExW(Path.Combine(PublicRuntime.Folder,"Moon45.native"),IntPtr.Zero,0x900);
       if(library==IntPtr.Zero)throw new InvalidOperationException("Moon45.native load "+Marshal.GetLastWin32Error());
       init=Bind<Init>("MoonInit");send=Bind<Submit>("MoonSubmit");count=Bind<Counter>("MoonCount");
       close=Bind<CloseFn>("MoonClose");render=Bind<EventFn>("MoonEvent")();
       if(render==IntPtr.Zero)throw new InvalidOperationException("callback");
       target=new RenderTexture(W,H,0,RenderTextureFormat.ARGBHalf,RenderTextureReadWrite.Linear);
       target.name="Ori | Moon melee effects";target.filterMode=FilterMode.Bilinear;target.wrapMode=TextureWrapMode.Clamp;
       Prepare();
       attach=Bind<PortraitFn>("MoonPortrait");
       portrait=new RenderTexture(1024,1024,0,RenderTextureFormat.ARGBHalf,RenderTextureReadWrite.Linear);
       portrait.name="Ori | Moon character";portrait.wrapMode=TextureWrapMode.Clamp;portrait.filterMode=FilterMode.Bilinear;
       BindPortrait();
       float x=24f,y=x*H/W;
       mesh=new Mesh();mesh.name="MoonTrail projection";
       // The coarsest emissivity levels extend all the way to the local
       // render target edge. Taper only its empty margin at composition time.
       float[] edges={-1f,-.94f,-.84f,-.78f,.78f,.84f,.94f,1f};
       int side=edges.Length;
       var positions=new Vector3[side*side];var uv=new Vector2[side*side];
       var colors=new Color[side*side];var triangles=new int[(side-1)*(side-1)*6];
       int k=0;
       for(int row=0;row<side;row++)for(int col=0;col<side;col++){
         int id=row*side+col;
         float u=edges[col],v=edges[row];
         positions[id]=new Vector3(u*x,v*y,0);uv[id]=new Vector2(.5f+u*.5f,.5f-v*.5f);
         float fade=Mathf.SmoothStep(0,1,(1-Mathf.Abs(u))/.22f)*Mathf.SmoothStep(0,1,(1-Mathf.Abs(v))/.22f);
         colors[id]=new Color(1,1,1,fade);
         if(row==0||col==0)continue;
         triangles[k++]=id-side-1;triangles[k++]=id-1;triangles[k++]=id;
         triangles[k++]=id-side-1;triangles[k++]=id;triangles[k++]=id-side;
       }
       mesh.vertices=positions;mesh.uv=uv;mesh.colors=colors;mesh.triangles=triangles;mesh.RecalculateBounds();
       var go=new GameObject("Ori | Melee DXBC");go.layer=layer;go.transform.SetParent(owner,false);
       go.AddComponent<MeshFilter>().sharedMesh=mesh;
       ink=new Material(shader);ink.mainTexture=target;ink.SetColor("_TintColor",new Color(.73f,.73f,.73f,1f));
       view=go.AddComponent<MeshRenderer>();view.enabled=false;view.sharedMaterial=ink;
       view.shadowCastingMode=ShadowCastingMode.Off;view.receiveShadows=false;
       available=true;Bridge.Note("Moon45 ready D3D11 / 528 DXBC / 2+4 MRT / "+target.format+" / "+SystemInfo.graphicsDeviceName);
     }catch(Exception e){Fail(e);}
   }
   public void Dispose(){
     available=false;Hide();
     if(close!=null){close();close=null;}
     portraitReady=false;if(portrait!=null){portrait.Release();UnityEngine.Object.Destroy(portrait);portrait=null;}
     if(target!=null){target.Release();UnityEngine.Object.Destroy(target);target=null;}
     if(view!=null)UnityEngine.Object.Destroy(view.gameObject);
     if(mesh!=null)UnityEngine.Object.Destroy(mesh);
     if(ink!=null)UnityEngine.Object.Destroy(ink);
     // The render thread may still own a submitted command list. The Windows
     // module must remain resident for callbacks until process exit.
   }
   void Fail(Exception e){Bridge.Note("Moon45 disabled, keeping legacy trail. "+e.Message);Dispose();}
   struct Instance {
     public Vector2 center;
     public Wave attach;
     public int root,dir,variant;
     public float since,end,size,wall,floor,opacity,angle,stretch,life;
   }
   readonly Instance[] pending=new Instance[Capacity];
   int live,serial;
   public void Clear(){live=0;lastDraw=-1;Hide();}
   public void Begin(int root,Vector2 center,int dir,float size,float born,float floor,float wall,Wave attach,float opacity){
     if(live==Capacity){Array.Copy(pending,1,pending,0,Capacity-1);--live;}
     float life=root==6694?1.76f:root==4901?1.03f:root==4532?1.32f:1.15f;
     pending[live++]=new Instance{root=root,dir=dir,center=center,size=size,variant=serial++&3,
       since=born,end=born+life,floor=floor,wall=wall,attach=attach,opacity=opacity};
     lastDraw=-1;
   }
   public void Flash(int root,Vector2 center,float size,float life,float alpha,float angle,float stretch){
     if(live>=Capacity-10)return;
     float now=Time.time-.006f;
     pending[live++]=new Instance{root=root,center=center,size=size,angle=angle,stretch=stretch,life=life,
       since=now,end=now+life,floor=-1000,wall=1000,opacity=alpha};
     lastDraw=-1;
   }
   public bool Draw(float time,Vector3 feet,Renderer source,Bridge kit,SpiritBlade blade){
     if(!available||!active){Hide();return false;}
     try{
       float clock92=kit==null?-1:kit.AcquisitionTime92;
       bool showCell=kit!=null&&cellReady93&&kit.CellVisible93;
       if(!target.IsCreated()){Prepare();BindPortrait();}
       else if(!portrait.IsCreated())BindPortrait();
       else if(view.enabled&&time==lastDraw&&clock92<0&&!showCell&&!lastRitual&&(kit==null||(!kit.LiveAim&&!kit.LocalHitPause)))return true;
       portraitReady=false;
       int i=2,keep=0;
       for(int j=0;j<live;j++){
         var a=pending[j];
         // Let spear impact play through our hit pause. Menus and Bash still stop it.
         if((a.root==3489||a.root==3491)&&pausedFrame!=Time.frameCount&&kit!=null&&kit.LocalHitPause){
           float extra=Mathf.Max(0,Time.unscaledDeltaTime-Time.deltaTime);
           a.since-=extra;a.end-=extra;
         }
         float age=time-a.since;
         if(time>a.end||age<-.1f)continue;
         pending[keep++]=a;
         Vector2 delta=a.center-(Vector2)feet;
         if(a.root==3712&&kit!=null)delta+=kit.UpperOffset(a.center,age);
         if(a.attach!=null&&a.attach.since==a.since)delta+=a.attach.drift;
         if(Mathf.Abs(delta.x)>32||Mathf.Abs(delta.y)>22)continue;
         // Finish the lifetime remap and discard checks before committing a full hit record.
         float alpha=a.opacity;
         if(a.life>0){
           float u=age/a.life;
           if(a.root==6881){
             // The last authored mesh key ends earlier than the moving dust.
             alpha*=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.21f,1,u));
             delta.x+=a.stretch*Mathf.Max(0,age-.33f)*2.35f;
           }else alpha*=Mathf.Clamp01((1-u)*1.6f);
           if(a.root==4107)age+=.70f;
           if(a.root==6238)age+=17f/60f;
           if(a.root==4991)age+=.042f;
           if(a.root==2477||a.root==7136){
             a.size*=SourceCurves.At(a.root==2477?SourceCurves.BashLeave:SourceCurves.LaunchLeave,age);
             if(a.size<.0001f)continue;
           }
         }
         data[i++]=a.root;data[i++]=age;data[i++]=delta.x;data[i++]=delta.y;
         data[i++]=a.size;data[i++]=a.life>0?a.stretch:a.dir;data[i++]=a.variant;
         data[i++]=a.floor;data[i++]=a.wall;data[i++]=alpha;data[i++]=a.angle;data[i++]=0;data[i++]=0;
       }
       live=keep;
       if(kit!=null)i=kit.AppendRanged(data,i,feet,time);

       if(kit!=null)i=kit.AppendHammerTrace(data,i,feet,time);
       const int offset=2+Stride*Capacity;
       // A single command for the entire timeline, isolated from combat IDs.
       bool casting=ritualReady&&clock92>=0;
       if(casting||showCell){
         i=Math.Min(i,offset-Stride);
         Array.Copy(data,2,data,2+Stride,i-2);
         Array.Clear(data,2,Stride);
         if(casting){data[2]=92272;data[3]=clock92;}
         else kit.AppendCell93(data,feet);
         i+=Stride;
       }
       data[offset]=0;
       if(blade.Visible)blade.Export(data,offset);
       else if(kit!=null)kit.ExportHammer(data,offset);
       data[Actor]=0;
       if(kit!=null)kit.ExportActor(data,Actor,feet);
       if(i==2&&data[offset]==0&&data[Actor]==0){Hide();return live!=0;}
       data[0]=kit!=null&&kit.LiveAim?Time.unscaledTime:time;data[1]=(i-2)/Stride;
       int token=send(data,data.Length*4);
       if(token==-3){Hide();return true;}
       if(token==-2){Hide();return false;}
       if(token<0)throw new InvalidOperationException("recording "+token);
       GL.IssuePluginEvent(render,token);
       portraitReady=data[Actor]!=0;
       ++submitted;lastDraw=time;pausedFrame=Time.frameCount;
       view.transform.position=new Vector3(feet.x,feet.y,feet.z-.053f);
       view.sortingLayerID=source.sortingLayerID;view.sortingOrder=casting?91:source.sortingOrder;
       lastRitual=casting||showCell;
       view.enabled=true;
       return true;
     }catch(Exception e){Fail(e);return false;}
   }
 }
 readonly MoonSurface moon=new MoonSurface();
 public bool MoonOn{get{return moon.active&&moon.available;}}
 public bool MoonCell93{get{return MoonOn&&moon.cellReady93;}}
 public bool MoonAcquisition92{get{return MoonOn&&moon.ritualReady;}}
 public RenderTexture BodyTexture{get{return MoonOn&&moon.portraitReady?moon.portrait:null;}}
 public void ReleaseMoon(){moon.Dispose();}
 public bool ToggleMoon(){moon.Clear();moon.active=!moon.active;return MoonOn;}
 public void Burst44(int root,Vector2 p,float scale,float life,float alpha,float angle,float stretch){
   moon.Flash(root,p,scale,life,alpha,angle,stretch);
 }
 public bool Effect(int root,Vector2 at,int dir,float size,float floor=-1000,float elapsed=.008f,float opacity=1){
   return BeginMoon(root,at,dir,size*Bridge.Size85,floor,Time.time-elapsed,null,opacity);
 }
 bool BeginMoon(int root,Vector2 at,int dir,float size,float floor,float born,Wave attach,float opacity){
   if(!MoonOn)return false;
   const float wall=1000;
   moon.Begin(root,at,dir,size,born,floor,wall,attach,opacity);
   return true;
 }
}
}
