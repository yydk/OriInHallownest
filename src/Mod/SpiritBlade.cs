using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace OriHall {
internal class SpiritBlade {
 // Vertex samples are from the original animated sword, in local grip coordinates.
 sealed class Track {public float[] data;public int count;public float hz;}
 readonly Dictionary<string,Track> db=new Dictionary<string,Track>();
 readonly int stride;
 readonly Mesh metal,glow;
 readonly MeshRenderer swordFX,slashFX;
 readonly Vector3[] points,fx=new Vector3[384];
 readonly Color[] colors;
 readonly Color[] ink=new Color[384];
 readonly Material shader;
 int cursor;
 public Vector2 Start,End;
 public bool Visible;
 public float Brightness;
 Vector3 renderOrigin;
 public void Export(float[] buffer,int index){
   if(!Visible||points.Length!=290)return;
   buffer[index++]=4782;buffer[index++]=Brightness;
   Matrix4x4 m=swordFX.transform.localToWorldMatrix;
   for(int j=0;j<points.Length;j++){
    Vector3 q=m.MultiplyPoint3x4(points[j])-renderOrigin;
    buffer[index++]=q.x;buffer[index++]=q.y;
   }
 }
 static MeshRenderer Create(Transform p,string name,Mesh mesh,Material mat,int layer){
   var obj=new GameObject(name);obj.layer=layer;obj.transform.SetParent(p,false);
   obj.AddComponent<MeshFilter>().sharedMesh=mesh;
   var renderer=obj.AddComponent<MeshRenderer>();renderer.sharedMaterial=mat;
   renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   renderer.receiveShadows=false;renderer.enabled=false;
   return renderer;
 }
 public SpiritBlade(Transform owner,int layer){
  shader=new Material(Shader.Find("Sprites/Default"));shader.mainTexture=Texture2D.whiteTexture;
  using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"sword.bin")))){
    if(System.Text.Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()))!="Sword1")throw new InvalidDataException();
    int count=r.ReadInt32();points=new Vector3[count];colors=new Color[count];stride=7+3*count;
    int[] indices=new int[r.ReadInt32()];for(int j=0;j<indices.Length;j++)indices[j]=r.ReadUInt16();
    metal=new Mesh();metal.name="Spirit Edge";metal.MarkDynamic();metal.vertices=points;metal.triangles=indices;
    metal.uv=new Vector2[count];metal.bounds=new Bounds(Vector3.zero,Vector3.one*16);
    int moves=r.ReadInt32();
    for(int i=0;i<moves;i++){
      string name=System.Text.Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));
      var tr=new Track();tr.count=r.ReadInt32();tr.hz=r.ReadSingle();
      tr.data=new float[tr.count*stride];var b=r.ReadBytes(tr.data.Length*4);Buffer.BlockCopy(b,0,tr.data,0,tr.data.Length*4);
      db.Add(name,tr);
    }
  }
  glow=new Mesh();glow.name="Spirit Edge | light";glow.MarkDynamic();
  glow.vertices=fx;glow.uv=new Vector2[fx.Length];
  var idx=new int[fx.Length*3/2];
  for(int i=0,k=0;i<fx.Length;i+=4,k+=6){
   idx[k]=i;idx[k+1]=i+1;idx[k+2]=i+2;idx[k+3]=i;idx[k+4]=i+2;idx[k+5]=i+3;
  }
  glow.triangles=idx;glow.bounds=new Bounds(Vector3.zero,Vector3.one*22);
  swordFX=Create(owner,"Light blade",metal,shader,layer);
  slashFX=Create(owner,"Slash and contact",glow,shader,layer);
  swordFX.sortingOrder=3;slashFX.sortingOrder=2;
 }
 public void Hide(){swordFX.enabled=slashFX.enabled=false;Visible=false;}
 int Sample(Track tr,float f){return Math.Min(Math.Max(0,(int)f),tr.count-1)*stride;}
 // World hit sweep uses the same grip and tip as the rendered rig.
 public void Line(string name,int frame,int sign,Vector2 foot,float scale,out Vector2 grip,out Vector2 tip){
  var tr=db[name];int i=Sample(tr,frame);var a=tr.data;
  grip=foot+new Vector2(sign*a[i],a[i+1]+.575f)*scale;
  tip=foot+new Vector2(sign*a[i+2],a[i+3]+.575f)*scale;
 }
 readonly RaycastHit2D[] obstructions=new RaycastHit2D[12];
 public bool ClipToTerrain(Vector2 from,ref Vector2 to,out RaycastHit2D surface){
   surface=default(RaycastHit2D);var path=to-from;float length=path.magnitude;
   if(length<.01f)return false;
   var dir=path/length;
   int n=Physics2D.RaycastNonAlloc(from,dir,obstructions,length+.55f,1<<8);
   for(int i=0;i<n;i++){
     var b=obstructions[i];
     if(b.collider==null||b.collider.isTrigger||b.distance<.001f)continue;
     if(surface.collider==null||b.distance<surface.distance)surface=b;
   }
   if(surface.collider==null)return false;
   if(surface.distance<length)to=from+dir*(surface.distance+.012f);
   return true;
 }
 void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color A,Color B,Color C,Color D){
   if(cursor+4>fx.Length)return;
   fx[cursor]=a;fx[cursor+1]=b;fx[cursor+2]=c;fx[cursor+3]=d;
   ink[cursor++]=A;ink[cursor++]=B;ink[cursor++]=C;ink[cursor++]=D;
 }
 void Streak(Vector3 a,Vector3 b,float width,Color color,float taper=1f){
   var v=b-a;var n=new Vector3(-v.y,v.x,0).normalized*(width*Bridge.Size85);
   var empty=new Color(color.r,color.g,color.b,0);
   Quad(a-n,b-n*taper,b,a,empty,empty,color,color);
   Quad(a,b,b+n*taper,a+n,color,color,empty,empty);
 }
 public void Render(Transform hand,Vector3 palm,string name,float frame,bool live,int sign,Vector3 origin,Vector3 foot,bool native,Vector2 reachAxis,float reachLimit){
   renderOrigin=origin;
   cursor=0;Visible=false;bool show=name!=null&&db.ContainsKey(name);
   swordFX.enabled=show&&!native;
   if(show){
     var tr=db[name];float f=frame*tr.hz/60;
     int i=Sample(tr,f),j=Sample(tr,f+1);float t=f-(int)f;
     var a=tr.data;var tip=Vector3.Lerp(V(a,i+4),V(a,j+4),t);
     var l=tip.magnitude;
     if(swordFX.transform.parent!=hand)swordFX.transform.SetParent(hand,false);
     swordFX.transform.localScale=Vector3.one;
     // Both weapon rigs use a guard socket. Keep the grip on the animated
     // palm across the hand switch without moving the combat collider.
     var shift=palm-hand.position;
     float reach=shift.magnitude;
     if(reach>1.45f)shift*=1.45f/reach;
     swordFX.transform.position=hand.position+shift;
     // The finisher and downstrike stretch the sword beyond the shorter
     // sweep. Keep the grip on the palm, and trim only excess extension.
     if(reachLimit>0){
       float grip=Vector2.Dot(swordFX.transform.position-origin,reachAxis);
       float length=Vector2.Dot(swordFX.transform.TransformVector(tip),reachAxis);
       if(length>.001f&&grip+length>reachLimit)
         swordFX.transform.localScale=Vector3.one*Mathf.Clamp((reachLimit-grip)/length,.05f,1);
     }
     float fade=Mathf.Clamp01((tr.count-frame)/3f)*Mathf.Clamp01((frame+1)/2.5f);
     for(int k=0;k<points.Length;k++){
       int p=7+k*3;
       points[k]=Vector3.Lerp(V(a,i+p),V(a,j+p),t);
       float b=Mathf.Clamp01(points[k].magnitude/Mathf.Max(.15f,l));
       colors[k]=new Color(.57f+b*.34f,.83f+.17f*b,1f,fade);
     }
     Vector3 start=swordFX.transform.position-origin,end=swordFX.transform.TransformPoint(tip)-origin;
     metal.vertices=points;metal.colors=colors;
     start.z=end.z=-.29f;
     if(l>.1f){
      Visible=true;Start=start;End=end;Brightness=fade*(live?1:.67f);
      if(!native){
      Streak(start,end,.32f,new Color(.31f,.76f,1,.26f*fade),.35f);
      Streak(start,end,.096f,new Color(.87f,1,1,fade),.15f);
      // The animated weapon joint is at the guard. Bridge to whichever hand
      // holds it in this pose (Ori changes hands during some thrusts).
      Vector3 handle=palm-origin;handle.z=start.z;
      if((start-handle).sqrMagnitude<1.85f){
        Streak(handle,start,.078f,new Color(.53f,.81f,1f,fade),1.25f);
        Streak(handle,start,.027f,new Color(.81f,1,1,fade));
      }
      var cross=Vector3.Cross((end-start).normalized,Vector3.forward);
      Streak(start-cross*.185f,start+cross*.185f,.064f,new Color(.77f,.95f,1,fade));
      }
     }
   }
   slashFX.enabled=cursor>0;
   if(cursor>0){
    Array.Clear(fx,cursor,fx.Length-cursor);
    glow.vertices=fx;glow.colors=ink;
    slashFX.transform.position=origin;
   }
 }
 static Vector3 V(float[] a,int i){return new Vector3(a[i],a[i+1],a[i+2]);}
}
}
