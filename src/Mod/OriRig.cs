using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using UnityEngine;

namespace OriHall {
internal sealed class OriRig {
 sealed class Clip { public float seconds, hz; public int frames; public float[] v; }
 readonly Dictionary<string,Clip> clips=new Dictionary<string,Clip>();
 readonly Transform[] joints,renderBones;
 readonly Transform anchor;
 readonly Transform body;
 readonly SkinnedMeshRenderer skin;
 readonly Mesh mesh;
 readonly Texture2D tex;
 readonly Material material;
 readonly Vector3[] startPos,startScale;
 readonly Quaternion[] startRot;
 readonly int root,pelvis;
 readonly bool[] armChain;
 public Transform Hand {get;private set;}
 Transform palmL,palmR;
 public Vector3 CellPoint93{get{return palmR.TransformPoint(new Vector3(-.44f,-.53f,0));}}
 public Vector3 Palm {
   get {
     if(palmL==null||palmR==null)return Hand.position;
     var pos=Hand.position;
     return (pos-palmL.position).sqrMagnitude<(pos-palmR.position).sqrMagnitude?palmL.position:palmR.position;
   }
 }
 Clip playing,previous134,via134;
 float oldAge134,oldRate134,lastRate134,enter134,exit134;
 bool oldLoop134,lastLoop134,hadAlt134,waitingTarget145;
 internal bool WaitingTarget145{get{return waitingTarget145;}}
 struct Sampler134 {
   public float[] v;public int i,j;public float f;
   public Sampler134(Clip a,float t,bool loop,int stride){
     v=a.v;t=loop?Mathf.Repeat(t,a.seconds):Mathf.Min(a.seconds,t);
     float frame=Mathf.Clamp(t*a.hz,0,a.frames-1);int k=(int)frame;
     i=k*stride;j=Math.Min(k+1,a.frames-1)*stride;f=frame-k;
   }
   public void Apply(int joint,float weight,ref Vector3 p,ref Vector3 s,ref Quaternion r){
     if(v==null||weight<=0)return;
     int a=i+joint*10,b=j+joint*10;
     var pa=Vector3.LerpUnclamped(V(v,a),V(v,b),f);
     var sa=Vector3.LerpUnclamped(V(v,a+7),V(v,b+7),f);
     var qa=new Quaternion(v[a+3],v[a+4],v[a+5],v[a+6]);
     var qb=new Quaternion(v[b+3],v[b+4],v[b+5],v[b+6]);
     p=Vector3.LerpUnclamped(p,pa,weight);s=Vector3.LerpUnclamped(s,sa,weight);
     r=Quaternion.SlerpUnclamped(r,Quaternion.LerpUnclamped(qa,qb,f),weight);
   }
 }
 float age,blend,blendAge,flipDamp;
 bool facing;
 static float Limit(float v,float rest,float cap){
   if(rest<=.001f)return v;
   return Mathf.Clamp(v,rest/cap,rest*cap);
 }
 static bool Locomotion(string key){
   return key.StartsWith("Jump")||key.StartsWith("Run")||key.StartsWith("Fall")||key=="DoubleJump"||key=="CrouchJump"||key=="Crouch"||key=="Idle"||key=="Walk"||key=="Jog"||key=="JogFast";
 }
 public string Current {get;private set;}
 public float CycleTime{get{return playing==null?0:age/Mathf.Max(playing.seconds,.001f);}}
 public float Age{get{return age;}}
 static byte[] Bytes(BinaryReader r){int n=r.ReadInt32();if(n<0||n>20000000)throw new InvalidDataException();var b=r.ReadBytes(n);if(b.Length!=n)throw new EndOfStreamException();return b;}
 static string Text(BinaryReader r){return Encoding.UTF8.GetString(Bytes(r));}
 static float[] Floats(byte[] b){var v=new float[b.Length/4];Buffer.BlockCopy(b,0,v,0,b.Length);return v;}
 static Vector3 V(float[] v,int i){return new Vector3(v[i],v[i+1],v[i+2]);}
 static Transform Node(string name,Transform parent,int layer){
   var go=new GameObject(name);go.layer=layer;go.transform.SetParent(parent,false);return go.transform;
 }
 public OriRig(Transform parent,int layer,bool feather=false){
  anchor=Node("Ori world",parent,layer);body=Node("Rig space",anchor,layer);
  body.localRotation=Quaternion.Euler(0,90,0);
  using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,feather?"leaf.bin":"ori.bin")))){
   if(Text(r)!="OriMotion1") throw new InvalidDataException("OriMotion1");
   int n=r.ReadInt32();
   armChain=new bool[n];joints=new Transform[n];startPos=new Vector3[n];startScale=new Vector3[n];startRot=new Quaternion[n];
   for(int i=0;i<n;i++){
    string name=Text(r);int p=r.ReadInt32();joints[i]=Node(name,p<0?body:joints[p],layer);
    armChain[i]=name.StartsWith("armL_")||name.StartsWith("armR_")||(p>=0&&armChain[p]);
    if(name=="weapon1_JNT")Hand=joints[i];
    if(name=="palmL_joint01_JNT")palmL=joints[i];
    if(name=="palmR_joint01_JNT")palmR=joints[i];
    if(name=="root_JNT")root=i;if(name=="pelvis_JNT")pelvis=i;
   }
   var pos=Floats(Bytes(r));var uv=Floats(Bytes(r));var tri=Bytes(r);
   var bones=Bytes(r);var weights=Floats(Bytes(r));var bind=Floats(Bytes(r));var ids=Bytes(r);
   int count=pos.Length/3;var vertices=new Vector3[count];var texcoords=new Vector2[count];var bw=new BoneWeight[count];
   var colors=new Color32[count];var indices=new int[tri.Length/2];
   for(int i=0;i<count;i++){
    int p=4*i;vertices[i]=V(pos,i*3);texcoords[i]=new Vector2(uv[i*2],uv[2*i+1]);
    bw[i]=new BoneWeight{boneIndex0=bones[p],boneIndex1=bones[p+1],boneIndex2=bones[p+2],boneIndex3=bones[p+3],
      weight0=weights[p],weight1=weights[p+1],weight2=weights[p+2],weight3=weights[p+3]};
    colors[i]=new Color32(255,255,255,255);
   }
   for(int i=0;i<indices.Length;i++)indices[i]=tri[i*2]+tri[i*2+1]*256;
   var mats=new Matrix4x4[ids.Length];var links=new Transform[ids.Length];
   for(int i=0;i<ids.Length;i++){
     links[i]=joints[ids[i]];
     for(int row=0;row<4;row++)for(int col=0;col<4;col++)mats[i][row,col]=bind[i*16+4*row+col];
   }
   mesh=new Mesh();mesh.name="Ori | body";mesh.vertices=vertices;mesh.uv=texcoords;mesh.colors32=colors;mesh.triangles=indices;
   mesh.bindposes=mats;mesh.boneWeights=bw;mesh.RecalculateNormals();mesh.RecalculateBounds();
   tex=new Texture2D(2,2,TextureFormat.RGBA32,true);
   if(!ImageConversion.LoadImage(tex,Bytes(r),true))throw new InvalidDataException("Texture");
   tex.wrapMode=TextureWrapMode.Clamp;tex.filterMode=FilterMode.Trilinear;
   var shader=(feather?Shader.Find("Unlit/Transparent"):Shader.Find("Unlit/Texture"))??Shader.Find("Sprites/Default");
   if(shader==null)throw new Exception("No compatible texture shader");
   material=new Material(shader);material.mainTexture=tex;material.name="Ori | starlight";
   skin=Node("Ori mesh",body,layer).gameObject.AddComponent<SkinnedMeshRenderer>();
   renderBones=links;skin.sharedMesh=mesh;skin.bones=links;skin.rootBone=joints[root];skin.quality=SkinQuality.Bone4;
   skin.sharedMaterial=material;skin.updateWhenOffscreen=true;skin.localBounds=new Bounds(Vector3.zero,Vector3.one*7f);
   skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;skin.receiveShadows=false;
   int total=r.ReadInt32();
   for(int i=0;i<total;i++){
     string key=Text(r);int frames=r.ReadInt32();float seconds=r.ReadSingle(),hz=r.ReadSingle();
     byte[] bytes=r.ReadBytes(frames*n*40);if(bytes.Length!=frames*n*40)throw new EndOfStreamException();
     clips.Add(key,new Clip{seconds=seconds,hz=hz,frames=frames,v=Floats(bytes)});
   }
   if(!feather)ReadRun144(Path.Combine(PublicRuntime.Folder,"run144.bin"),n);
   Bridge.Note("Ready "+count+" vertices, "+total+" clips, "+shader.name+", layer "+layer);
  }
  skin.enabled=false;
 }
 internal void ReadRun144(string fileName,int n){
   using(var r=new BinaryReader(File.OpenRead(fileName))){
     if(r.ReadInt32()!=0x34343144||r.ReadInt32()!=n||r.ReadInt32()!=4)throw new InvalidDataException("D144");
     foreach(var name in new[]{"DashBackwardsStart","DashBackwardsEnd","AirDashBackwardsStart","AirDashBackwardsEnd"}){
       if(Text(r)!=name)throw new InvalidDataException(name);
       int frames=r.ReadInt32();float seconds=r.ReadSingle(),hz=r.ReadSingle();
       if(frames<2||frames>24||hz!=60||!(seconds>0&&seconds<1))throw new InvalidDataException(name);
       byte[] bytes=r.ReadBytes(frames*n*40);
       if(bytes.Length!=frames*n*40)throw new EndOfStreamException();
       clips.Add(name,new Clip{seconds=seconds,hz=hz,frames=frames,v=Floats(bytes)});
     }
     if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("D144 length");
   }
 }
 public void Hide(){skin.enabled=false;}
 // Native skinning uses the original bind matrices for each source mesh.
 public int PoseMatrices(float[] data,int i,Vector3 origin){
   for(int k=0;k<renderBones.Length;k++){
     var m=renderBones[k].localToWorldMatrix;
     data[i++]=m.m00;data[i++]=m.m01;data[i++]=m.m02;data[i++]=m.m03-origin.x;
     data[i++]=m.m10;data[i++]=m.m11;data[i++]=m.m12;data[i++]=m.m13-origin.y;
     data[i++]=m.m20;data[i++]=m.m21;data[i++]=m.m22;data[i++]=m.m23-origin.z;
   }
   return i;
 }
 public float Duration(string key){return clips[key].seconds;}
 public Vector3 RootAt(string key,float sec){
   var clip=clips[key];
   float at=Mathf.Clamp(sec*clip.hz,0,clip.frames-1);int l=(int)at;int r=Math.Min(clip.frames-1,l+1);
   return Vector3.LerpUnclamped(V(clip.v,(l*joints.Length+root)*10),V(clip.v,(r*joints.Length+root)*10),at-l);
 }
 public void Draw(string key,float rate,bool loop,float dt,Vector3 foot,float size,bool right,Renderer source,bool blink,OriRig driver=null,float clock=-1f,string neighbor=null,float weight=0,float yaw89=0,float roll101=0){
  if(!clips.ContainsKey(key)){
    key="Idle";
  }
  bool moving=driver==null&&Locomotion(key);
  if(moving&&right!=facing&&playing!=null)flipDamp=.21f;
  facing=right;flipDamp=Mathf.Max(0,flipDamp-dt);
  // The running/falling blend is one target even when the dominant clip
  // changes. Preserve an unfinished transition into that group.
  bool sameTarget145=driver==null&&playing!=null&&key!=Current&&
      blendAge<blend&&MoonData134.Group(Current)==MoonData134.Group(key);
  if(sameTarget145){
    age=CycleTime*clips[key].seconds;
    Current=key;playing=clips[key];
  }
  if(key!=Current){
    for(int i=0;i<joints.Length;i++){
      var b=joints[i];startPos[i]=b.localPosition;startScale[i]=b.localScale;startRot[i]=b.localRotation;
    }
    if(moving&&playing!=null&&blendAge<.105f&&MoonData134.Group(Current)!=MoonData134.Group(key))flipDamp=.20f;
    // Continue sampling a live source. On interruption the actual composite
    // in startPos/Rot/Scale is already the source for the next transition.
    previous134=blendAge>=blend&&!hadAlt134?playing:null;
    oldAge134=age;oldRate134=lastRate134;oldLoop134=lastLoop134;
    string via;
    blend=MoonData134.Transition(Current,key,out via,out enter134,out exit134);
    via134=null;waitingTarget145=false;
    if(via!=null&&via!=key&&via!=Current&&clips.TryGetValue(via,out via134)){
      blend=via134.seconds;
      if(driver==null){
        // AnimatedCrossfadeInstance.OnPrepare: exit lasts its full duration,
        // including when the middle clip has already reached its final pose.
        // OnRetrievedFromPool +16b..195 only clamps animated blends.
        enter134=Mathf.Max(.01f,enter134);
        exit134=Mathf.Max(.01f,exit134);
        blend=Mathf.Max(enter134,blend-exit134)+exit134;
        waitingTarget145=true;
      }else{
        enter134=Mathf.Min(enter134,blend);
        exit134=Mathf.Min(exit134,blend-enter134);
      }
    }
    if(neighbor!=null&&Current!=null&&key.StartsWith("BowB")&&Current.StartsWith("BowB")&&
       key.Contains("ToCharge")==Current.Contains("ToCharge")&&key.Contains("ooseToIdle")==Current.Contains("ooseToIdle"))blend=0;
    if(key=="OriSleepLoop"&&Current=="Crouch")blend=1.12f;
    if(key=="Crouch"&&Current=="OriSleepLoop")blend=.44f;
    Current=key;playing=clips[key];age=blendAge=0;
  }else age+=dt*rate;
  if(clock>=0)age=clock;
  if(waitingTarget145){
    // OnPrepare +1dd..2f8: state 3 starts the target at its normalized
    // offset (zero for these routes). Never retime an external action clock.
    if(clock<0)age=0;
    // Finish the source before advancing from the middle to the target.
    if(blendAge>=enter134&&blendAge+dt>=via134.seconds-exit134){
      blend=blendAge+dt+exit134;
      waitingTarget145=false;
    }else blend=Mathf.Max(blend,blendAge+dt+exit134);
  }
  if(driver!=null)age=driver.age*playing.seconds/driver.playing.seconds;
  float time=loop?age%playing.seconds:Mathf.Min(age,playing.seconds);
  float t=Mathf.Min(playing.frames-1,time*playing.hz);int frame=(int)t;float u=t-frame;
  blendAge+=dt;
  float f=Blend134.Simple(blendAge,blend);
  lastRate134=rate;lastLoop134=loop;oldAge134+=dt*oldRate134;
  Sampler134 prev=new Sampler134(),middle=new Sampler134();
  float sourceWeight=1-f;
  if(f<1&&via134!=null){
    float left=blend-exit134;
    int state=blendAge<enter134?1:blendAge<left?2:3;
    sourceWeight=Blend134.Source(state,blendAge,enter134);
    f=Blend134.Target(state,blendAge-left,exit134);
    middle=new Sampler134(via134,blendAge,false,joints.Length*10);
  }
  if(sourceWeight>0&&previous134!=null)prev=new Sampler134(previous134,oldAge134,oldLoop134,joints.Length*10);
  hadAlt134=weight>0&&neighbor!=null;

  Clip alt=null;int ix=0,iy=0;float uu=0;
  if(weight>0&&neighbor!=null&&clips.TryGetValue(neighbor,out alt)){
    bool sync=loop&&MoonData134.Group(key)==MoonData134.Group(neighbor);
    float at=Mathf.Clamp((sync?time*alt.seconds/playing.seconds:time)*alt.hz,0,alt.frames-1);int ia=(int)at;uu=at-ia;
    ix=ia*joints.Length*10;iy=Math.Min(ia+1,alt.frames-1)*joints.Length*10;
  }
  bool throwing=key.StartsWith("ChakramThrow")||key.StartsWith("ChakramCatch");
  float[] rest=(moving||throwing)?clips["Idle"].v:null;
  int stride=joints.Length*10;int a=frame*stride,bp=Math.Min(frame+1,playing.frames-1)*stride;
  float[] v=playing.v;
  for(int i=0;i<joints.Length;i++,a+=10,bp+=10){
    var b=joints[i];
    var pos=Vector3.LerpUnclamped(V(v,a),V(v,bp),u);
    var scale=Vector3.LerpUnclamped(V(v,a+7),V(v,bp+7),u);
    var qa=new Quaternion(v[a+3],v[a+4],v[a+5],v[a+6]);
    var qb=new Quaternion(v[bp+3],v[bp+4],v[bp+5],v[bp+6]);
    var rot=Quaternion.LerpUnclamped(qa,qb,u);
    if(alt!=null){
      var av=alt.v;
      pos=Vector3.LerpUnclamped(pos,Vector3.LerpUnclamped(V(av,ix),V(av,iy),uu),weight);
      scale=Vector3.LerpUnclamped(scale,Vector3.LerpUnclamped(V(av,ix+7),V(av,iy+7),uu),weight);
      var ar=new Quaternion(av[ix+3],av[ix+4],av[ix+5],av[ix+6]);
      var br=new Quaternion(av[iy+3],av[iy+4],av[iy+5],av[iy+6]);
      rot=Quaternion.SlerpUnclamped(rot,Quaternion.LerpUnclamped(ar,br,uu),weight);
      ix+=10;iy+=10;
    }
    if(f<1){
      var origin=startPos[i];var scale0=startScale[i];var rot0=startRot[i];
      prev.Apply(i,1,ref origin,ref scale0,ref rot0);
      middle.Apply(i,1-sourceWeight,ref origin,ref scale0,ref rot0);
      pos=Vector3.LerpUnclamped(origin,pos,f);scale=Vector3.LerpUnclamped(scale0,scale,f);
      rot=Quaternion.SlerpUnclamped(rot0,rot,f);
    }
    if(moving&&i>pelvis){
      int j=i*10;
      float cap=flipDamp>0?1.28f:1.59f;
      var basePos=V(rest,j);
      // Authored smear keys should not be held through a chain of short turn/jump blends.
      if(basePos.sqrMagnitude>.0001f)pos=Vector3.ClampMagnitude(pos,basePos.magnitude*cap+.045f);
      scale=new Vector3(Limit(scale.x,rest[j+7],cap),Limit(scale.y,rest[j+8],cap),Limit(scale.z,rest[j+9],cap));
    }
    if(throwing&&armChain[i]){
      // Keep the authored rotations. Compress only the extreme stretch
      // keys in the elbow, palm, fingers and their matching skin drivers.
      int k=i*10;float length=V(rest,k).magnitude;
      float r=pos.magnitude;
      if(length>.001f&&r>length){
        float stretch=(r-length)/length;
        pos*=length*(1+.40f*stretch/(.40f+stretch))/r;
      }
      scale=new Vector3(Limit(scale.x,rest[k+7],1.39f),Limit(scale.y,rest[k+8],1.39f),Limit(scale.z,rest[k+9],1.39f));
    }
    b.localPosition=pos;b.localScale=scale;b.localRotation=rot;
  }
  body.localRotation=Quaternion.AngleAxis(roll101,Vector3.forward)*Quaternion.Euler(0,90+yaw89,0);
  anchor.localScale=new Vector3(right?size:-size,size,size*.33f);
  body.localPosition=Vector3.zero;
  var offset=anchor.InverseTransformPoint(joints[root].position);
  var hip=anchor.InverseTransformPoint(joints[pelvis].position)-offset;
  // The monument moves the whole body. Ignore the attacker’s root displacement.
  if(key=="PinRavage"||key=="KuSaveGame"||key=="ElevatorScare"){offset+=hip;hip=Vector3.zero;}
  offset.x+=hip.x-Mathf.Clamp(hip.x,-.18f,.18f);
  if(key!="Teleport"&&key!="TeleportStart"&&key!="TeleportLoop")
    offset.y+=hip.y-Mathf.Clamp(hip.y,-.42f,.22f);
  body.localPosition=driver==null?-offset:driver.body.localPosition;
  anchor.position=foot+new Vector3(0,.575f*size,-.04f);
  skin.sortingLayerID=source.sortingLayerID;skin.sortingOrder=source.sortingOrder;
  if(material.HasProperty("_Color"))material.color=blink?new Color(1.4f,1.5f,1.6f,.45f):new Color(1.09f,1.12f,1.22f,1);
  skin.enabled=!blink||material.HasProperty("_Color");
 }
}
}
