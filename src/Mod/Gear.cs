using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using UnityEngine;

namespace OriHall {
// Bake the two animated rigs in the weapon socket's local space. This also
// handles the bow string (its second mesh) and the bow's flying pivot.
internal sealed class Gear {
 sealed class Track {public int n; public float hz; public float[] data;}
 readonly Dictionary<string,Track> clips=new Dictionary<string,Track>();
 readonly Mesh mesh;
 readonly MeshRenderer view;
 readonly Vector3[] points;
 readonly Vector3[] transition;
 string last;
 Vector3 previousTip,transitionTip;
 float changeAt;
 readonly int stride;
 readonly Material material;
 readonly Color tint;
 static string Text(BinaryReader r){return Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));}
 public static Gear[] Load(Transform owner,int layer){
   using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"gear.bin")))){
    if(Text(r)!="Gear2")throw new InvalidDataException("gear.bin");
    return new Gear[]{new Gear(r,owner,layer,true),new Gear(r,owner,layer,false)};
   }
 }
 Gear(BinaryReader r,Transform owner,int layer,bool hammer){
   var go=new GameObject(hammer?"Ori | Spirit Smash":"Ori | Spirit Arc");
   go.transform.SetParent(owner,false);go.layer=layer;
   mesh=new Mesh();mesh.MarkDynamic();
   int n=r.ReadInt32();points=new Vector3[n];transition=new Vector3[n];stride=3+n*3;
   mesh.vertices=points;
   var idx=new int[r.ReadInt32()];for(int i=0;i<idx.Length;i++)idx[i]=r.ReadUInt16();
   var uv=new Vector2[n];
   for(int j=0;j<n;j++)uv[j]=new Vector2(r.ReadSingle()*(hammer?.5f:1),r.ReadSingle());
   mesh.uv=uv;
   mesh.triangles=idx;mesh.bounds=new Bounds(Vector3.zero,new Vector3(18,18,18));
   Color[] colors=new Color[n];for(int i=0;i<n;i++)colors[i]=Color.white;mesh.colors=colors;
   var count=r.ReadInt32();
   for(int i=0;i<count;i++){
    string key=Text(r);var clip=new Track{n=r.ReadInt32(),hz=r.ReadSingle()};
    clip.data=new float[clip.n*stride];Buffer.BlockCopy(r.ReadBytes(clip.data.Length*4),0,clip.data,0,clip.data.Length*4);
    clips.Add(key,clip);
   }
   go.AddComponent<MeshFilter>().sharedMesh=mesh;
   view=go.AddComponent<MeshRenderer>();view.enabled=false;
   view.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;view.receiveShadows=false;
   tint=hammer?new Color(.65f,1.09f,1.57f,.69f):new Color(1.03f,1.19f,1.35f,1.30f);
   material=new Material(Shader.Find("Sprites/Default"));material.mainTexture=Texture2D.whiteTexture;
   view.sharedMaterial=material;
 }
 static Vector3 V(float[] p,int i){return new Vector3(p[i],p[i+1],p[i+2]);}
 public void Texture(Texture2D t){material.mainTexture=t;t.wrapMode=TextureWrapMode.Repeat;}
 Vector3 renderOrigin;
 public void Export(float[] data,int i,float fade){
   if(points.Length!=564&&points.Length!=135)return;
   data[i++]=points.Length==135?6121:4005;data[i++]=Mathf.Clamp01(fade);
   var matrix=view.transform.localToWorldMatrix;
   for(int j=0;j<points.Length;j++){
    Vector3 q=matrix.MultiplyPoint3x4(points[j])-renderOrigin;
    data[i++]=q.x;data[i++]=q.y;
   }
 }
 public void Hide(){last=null;view.enabled=false;}
 public bool Show(Transform hand,string name,float time,Vector3 origin,Vector3 feet,float power,bool floor,out Vector2 head,bool native=false){
   renderOrigin=origin;
   Track t;head=Vector2.zero;
   if(name==null||!clips.TryGetValue(name,out t)){Hide();return false;}
   if(view.transform.parent!=hand)view.transform.SetParent(hand,false);
   var c=tint;c.a*=Mathf.Clamp01(power);material.color=c;
   float index=Mathf.Clamp(t.hz*time,0,t.n-1);int a=(int)index,b=Mathf.Min(t.n-1,a+1);float u=index-a;
   a*=stride;b*=stride;
   var tip=Vector3.Lerp(V(t.data,a),V(t.data,b),u);
   if(last!=name){
      changeAt=last!=null&&points.Length==135?Time.time:-10;
      if(changeAt>=0){Array.Copy(points,transition,points.Length);transitionTip=previousTip;}
      last=name;
    }
    float blend=Mathf.SmoothStep(0,1,Mathf.Clamp01((Time.time-changeAt)/.06f));
    if(blend<1)tip=Vector3.Lerp(transitionTip,tip,blend);
    previousTip=tip;
    var rot=Quaternion.identity;
   // Hallownest's opaque foreground occludes the low part of the swing.
   // Pivot around the real socket when the head is being dragged under the floor.
   Vector3 at=hand.TransformPoint(tip);
   if(floor&&at.y<origin.y+.29f&&tip.sqrMagnitude>.01f){
     var dir=at-hand.position;
     float len=Mathf.Sqrt(dir.x*dir.x+dir.y*dir.y);
     float y=Mathf.Min(origin.y+.29f-hand.position.y,len*.95f);
     if(len>.08f&&Mathf.Abs(dir.x)>.08f){
        float x=Mathf.Sign(dir.x)*Mathf.Sqrt(Mathf.Max(0,len*len-y*y));
        var desired=hand.InverseTransformVector(new Vector3(x,y,dir.z));
        rot=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(tip,desired),Mathf.Clamp01(Mathf.Abs(dir.x)*2));
     }
   }
   view.transform.localRotation=rot;
   head=hand.TransformPoint(rot*tip)-origin+feet;
   for(int i=0;i<points.Length;i++){a+=3;b+=3;points[i]=Vector3.Lerp(V(t.data,a),V(t.data,b),u);if(blend<1)points[i]=Vector3.Lerp(transition[i],points[i],blend);}
   mesh.vertices=points;view.enabled=!native;return true;
 }
}
}
