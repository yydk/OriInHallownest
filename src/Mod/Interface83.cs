using System.IO;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 // Keep both native compasses, their reveal criteria, world coordinates,
 // room offsets, and faders. Only replace the rendered image.
 sealed class Compass83 {
   public tk2dSprite original;
   public Renderer source;
   public SpriteRenderer face;
   public bool owned,hidden;
   public void Show(bool yes){
     if(source==null||original==null||face==null)return;
     if(yes&&!owned){hidden=source.forceRenderingOff;owned=true;source.forceRenderingOff=true;}
     if(!yes&&owned){source.forceRenderingOff=hidden;owned=false;}
     face.enabled=yes&&source.enabled&&!hidden;
     if(!yes)return;
     face.color=new Color(1,1,1,original.color.a);
     face.sortingLayerID=source.sortingLayerID;
     face.sortingOrder=source.sortingOrder;
   }
   public void Clear(){
     Show(false);
     if(face!=null)Object.Destroy(face.gameObject);
     face=null;source=null;original=null;
   }
 }
 readonly Compass83 localCompass83=new Compass83(),worldCompass83=new Compass83();
 GameObject lastGameMap83;
 Camera lastHud83;
 Sprite mapSprite83;
 Texture2D mapFace83;
 bool markerFailed83;
 float retryMap83;
 void LoadFace85(){
   if(mapSprite83!=null)return;
   byte[] pixels=File.ReadAllBytes(Path.Combine(PublicRuntime.Folder,"ori-compass.bin"));
   if(pixels.Length!=512*512)throw new InvalidDataException("worldMapPlayerMarker");
   mapFace83=new Texture2D(512,512,TextureFormat.DXT5,false);
   mapFace83.name="Ori | worldMapPlayerMarker";mapFace83.wrapMode=TextureWrapMode.Clamp;
   mapFace83.LoadRawTextureData(pixels);mapFace83.Apply(false,true);
   // The ears are part of the 512px image. Centre the face (254,316
   // from top left) on the native map point, not the texture's centre.
   var pivot=new Vector2(254f/512f,1f-316f/512f);
   mapSprite83=Sprite.Create(mapFace83,new Rect(0,0,512,512),pivot,512,0,SpriteMeshType.FullRect);
 }
 void SetMarker83(Compass83 marker,Transform root){
   marker.Clear();
   if(root==null||markerFailed83)return;
   var tk=root.GetComponent<tk2dSprite>();
   var mesh=root.GetComponent<Renderer>();
   if(tk==null||mesh==null)return;
   LoadFace85();
   // The 512px texture includes the original transparent halo. The ears
   // and face occupy 266px across in the local sharedassets1 #1034.
   var bounds=tk.GetBounds();
   var obj=new GameObject("Ori | Wayward Compass");
   obj.layer=root.gameObject.layer;obj.transform.SetParent(root,false);
   obj.transform.localPosition=new Vector3(0,0,bounds.center.z);
   obj.transform.localScale=Vector3.one*(Mathf.Max(bounds.size.x,bounds.size.y)*512/266f);
   marker.face=obj.AddComponent<SpriteRenderer>();marker.face.enabled=false;
   marker.face.sprite=mapSprite83;marker.original=tk;marker.source=mesh;
 }
 void CompassTick83(HeroController h){
   if(markerFailed83)return;
   if(!ready||h==null||!h.gameObject.activeInHierarchy||!Charm83(2)){
     if(localCompass83.owned)localCompass83.Show(false);
     if(worldCompass83.owned)worldCompass83.Show(false);
     return;
   }
   try{
     var gm=GameManager.instance;
     if(gm==null)return;
     var root=gm.gameMap;
     bool retry=Time.unscaledTime>retryMap83;
     if(root!=null&&(root!=lastGameMap83||retry&&localCompass83.face==null)){
       lastGameMap83=root;
       var map=root.GetComponent<GameMap>();
       SetMarker83(localCompass83,map!=null&&map.compassIcon!=null?map.compassIcon.transform:null);
     }
     if(lastHud83==null||retry&&worldCompass83.face==null){
       var cams=GameCameras.instance;
       if(cams!=null&&cams.hudCamera!=null){
         lastHud83=cams.hudCamera;
         SetMarker83(worldCompass83,lastHud83.transform.Find("Inventory/Map/World Map/Wide Map/Compass Icon"));
       }
     }
     if(retry)retryMap83=Time.unscaledTime+1;
     localCompass83.Show(true);worldCompass83.Show(true);
   }catch(System.Exception e){
     markerFailed83=true;worldCompass83.Clear();localCompass83.Clear();Note("compass83 original retained "+e);
   }
 }
 // Enlarge the game's own darkness aperture during the main render only.
 // No Lantern flags, scripted darkness levels or damage tweens are changed.
 Transform glowMask83;
 Camera glowEye83;
 Vector3 maskScale83;
 Transform cachedMask83;
 SpriteRenderer[] plates83;
 Color[] tint83;
 void Illuminate83(Camera cam){
   if(!enabledOri||!ready||hero==null||(!flash&&Time.time-flashOff>1.5f)||
      cam==null||GameCameras.instance==null||cam!=GameCameras.instance.mainCamera||
      hero.vignette==null||!hero.vignette.enabled||hero.vignette.sprite==null||hero.vignetteFSM==null)return;
   var dark=hero.vignetteFSM.FsmVariables.GetFsmInt("Darkness Level");
   if(dark==null||dark.Value<1)return;
   float radius=FlashReach*GlowRadiusAt(Time.time);
   if(radius<.01f)return;
   var mask=hero.vignette.transform;
   var scale=mask.localScale;
   // HK vignette_large_v01 is opaque at 32x22 texels from its centre.
   // Fit those contours to the same world radius as Flash's damage shell.
   float pixels=hero.vignette.sprite.pixelsPerUnit*radius;
   float x=Mathf.Max(scale.x,pixels/32),y=Mathf.Max(scale.y,pixels/22);
   if(x==scale.x&&y==scale.y)return;
   maskScale83=scale;glowEye83=cam;glowMask83=mask;
   mask.localScale=new Vector3(x,y,scale.z);
   // These two black plates attenuate even the centre of the aperture
   // to 18%. Lift them along with the opening, keeping the outer mask.
   if(cachedMask83!=mask){
     cachedMask83=mask;
     var plates=mask.Find("Darkness Plates");
     plates83=plates==null?new SpriteRenderer[0]:plates.GetComponentsInChildren<SpriteRenderer>(true);
     tint83=new Color[plates83.Length];
   }
   float shade=Mathf.SmoothStep(1,0,radius/FlashReach);
   for(int i=0;i<plates83.Length;i++){
     var plate=plates83[i];if(plate==null)continue;
     var c=plate.color;tint83[i]=c;c.a*=shade;plate.color=c;
   }
 }
 void RestoreVignette83(Camera cam){
   if(glowMask83==null||cam!=glowEye83)return;
   for(int i=0;i<plates83.Length;i++)if(plates83[i]!=null)plates83[i].color=tint83[i];
   if(glowMask83!=null)glowMask83.localScale=maskScale83;
   glowMask83=null;glowEye83=null;
 }
 void ReleaseInterface83(){
   Camera.onPreCull-=Illuminate83;Camera.onPostRender-=RestoreVignette83;
   RestoreVignette83(glowEye83);
   localCompass83.Clear();worldCompass83.Clear();
   if(mapSprite83!=null)Destroy(mapSprite83);
   if(mapFace83!=null)Destroy(mapFace83);
 }
}
}
