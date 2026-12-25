using UnityEngine;
namespace OriHall {
// Hallownest composites 2D actors in a transparent pass. Keep a private depth buffer
// for the live bone rig instead of putting overlapping 3D surfaces into that pass.
internal sealed class Stage {
 readonly Bridge host82;
 readonly Camera lens;
 readonly RenderTexture frame;
 readonly MeshRenderer screen;
 readonly Material ink;
 readonly Mesh panel;
 const float half=6.4f;
 public Stage(Transform owner,int layer){
   host82=owner.GetComponent<Bridge>();
   var cam=new GameObject("Ori | portrait");
   cam.transform.SetParent(owner,false);
   lens=cam.AddComponent<Camera>();lens.enabled=false;
   lens.orthographic=true;lens.orthographicSize=half;lens.aspect=1;
   lens.nearClipPlane=.05f;lens.farClipPlane=20f;
   lens.useOcclusionCulling=false;lens.allowHDR=false;lens.allowMSAA=true;
   lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=Color.clear;
   lens.cullingMask=1<<layer;
   frame=new RenderTexture(704,704,24,RenderTextureFormat.ARGB32);
   frame.antiAliasing=2;frame.useMipMap=true;frame.autoGenerateMips=true;
   frame.filterMode=FilterMode.Trilinear;frame.wrapMode=TextureWrapMode.Clamp;
   frame.name="Ori live 3D";frame.Create();lens.targetTexture=frame;
   panel=new Mesh();panel.name="Ori | theatre";
   panel.vertices=new Vector3[]{new Vector3(-half,-half),new Vector3(-half,half),new Vector3(half,half),new Vector3(half,-half)};
   panel.uv=new Vector2[]{new Vector2(0,0),new Vector2(0,1),new Vector2(1,1),new Vector2(1,0)};
   panel.triangles=new[]{0,1,2,0,2,3};
   panel.colors=new[]{Color.white,Color.white,Color.white,Color.white};
   panel.RecalculateBounds();
   var go=new GameObject("Ori | visible");go.layer=layer;go.transform.SetParent(owner,false);
   go.AddComponent<MeshFilter>().sharedMesh=panel;
   screen=go.AddComponent<MeshRenderer>();
   ink=new Material(Shader.Find("Sprites/Default"));ink.mainTexture=frame;
   screen.sharedMaterial=ink;screen.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   screen.receiveShadows=false;screen.enabled=false;
 }
 public void Hide(){screen.enabled=false;}
 public Vector3 ModelOrigin(Vector3 feet){
   return new Vector3(feet.x,feet.y,-400f);
 }
 public void Show(Vector3 foot,Renderer original,bool blink,Vector3 pan,RenderTexture live,float opacity=1){
   var c=new Vector3(0,.95f,0)+pan;
   lens.transform.position=ModelOrigin(host82==null?foot:host82.PhysicalModel125(foot))+c+new Vector3(0,0,-8);
   if(live==null){
     if(!frame.IsCreated())frame.Create();
     lens.Render();ink.mainTexture=frame;
   }else ink.mainTexture=live;
   screen.transform.position=foot+c+new Vector3(0,0,-.005f);
   screen.sortingLayerID=original.sortingLayerID;screen.sortingOrder=host82&&host82.Layer90?89:original.sortingOrder;
   ink.color=blink?new Color(.65f,.84f,1f,.23f):live==null?new Color(1.04f,1.08f,1.16f,1f):Color.white;
   // Match the knight's shadow flash on the live, fully animated Ori rig.
   float shade=host82==null?0:host82.ShadeTint82;
   if(host82!=null){
     var hue=host82.Palette84;
     if(original.name=="Webbed Knight"||original.name=="Knight Anim")hue=Color.Lerp(hue,Color.white,.34f);
     ink.color*=hue;
   }
   if(shade>0)ink.color*=Color.Lerp(Color.white,new Color(.19f,.17f,.34f,1f),shade);
   float flare=host82==null?0:host82.SpikePulse85;
   screen.transform.localScale=Vector3.one*(1+.17f*flare);
   if(flare>0)ink.color=Color.Lerp(ink.color,new Color(1.52f,1.56f,1.64f,1f),flare);
   if(host82!=null)ink.color=host82.DeathInk103(ink.color);
   if(opacity<1)ink.color*=new Color(1,1,1,opacity);
   screen.enabled=true;
 }
}
}
