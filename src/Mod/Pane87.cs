using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 float bookAlpha87=1;
 int navSlot87=-1,repeatDir87;
 float repeatAt87;
 Vector2 oldMouse87;
 bool keyboard87,confirm87;
 SpriteRenderer divider87;
 Transform selector87;
 // Inventory now freezes scaled time. Native Inv and Charms both use the
 // unscaled FadeGroup clock. Keep the setting local to Ori's two pages.
 static readonly System.Reflection.FieldInfo pageClock115=typeof(FadeGroup).GetField(
   "isRealtime",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public);
 // Only borrow the artwork, never duplicate another pane's equip/input FSM.
 SpriteRenderer CopyArt87(Transform source,Transform dest){
   var src=source.GetComponent<SpriteRenderer>();
   var go=new GameObject(source.name);go.layer=source.gameObject.layer;
   go.transform.SetParent(dest,false);
   go.transform.localPosition=source.localPosition;go.transform.localRotation=source.localRotation;go.transform.localScale=source.localScale;
   var sr=go.AddComponent<SpriteRenderer>();sr.sprite=src.sprite;sr.sharedMaterial=src.sharedMaterial;
   sr.flipX=src.flipX;sr.flipY=src.flipY;sr.sortingLayerID=src.sortingLayerID;sr.sortingOrder=src.sortingOrder;
   sr.color=new Color(1,1,1,0);sr.enabled=false;return sr;
 }
 void MakeTrim87(FadeGroup fade,PlayMakerFSM book,out SpriteRenderer divider87,out Transform selector87){
   var origin=book.FsmVariables.GetFsmGameObject("Charm Pane").Value;
   var src=origin?origin.GetComponent<FadeGroup>():null;
   if(src){
     fade.fadeInTime=src.fadeInTime;fade.fadeOutTime=src.fadeOutTime;fade.fadeOutTimeFast=src.fadeOutTimeFast;
   }
   if(pageClock115!=null)pageClock115.SetValue(fade,true);
   var pane=fade.transform;
   var line=origin?origin.transform.Find("Equipped Charms/Inv_0017_divider"):null;
   if(line&&line.GetComponent<SpriteRenderer>())divider87=CopyArt87(line,pane);
   else divider87=pane.gameObject.AddComponent<SpriteRenderer>();
   var art=new List<SpriteRenderer>{divider87};
   selector87=new GameObject("Shard Selection").transform;selector87.SetParent(pane,false);
   var cursor=origin?origin.transform.Find("Cursor"):null;
   if(cursor)foreach(var tag in new[]{"TL","TR","BR","BL"}){
     var corner=cursor.Find(tag);var mark=corner?corner.Find("Sprite"):null;
     if(!mark||!mark.GetComponent<SpriteRenderer>())continue;
     var part=new GameObject(tag).transform;part.SetParent(selector87,false);
     part.localRotation=corner.localRotation;part.localScale=corner.localScale;part.localPosition=corner.localPosition;
     art.Add(CopyArt87(mark,part));
   }
   fade.spriteRenderers=art.ToArray();
 }
 void PositionTrim87(){
   if(!selector87||!divider87||!hudCamera)return;
   divider87.forceRenderingOff=upgradePage;selector87.gameObject.SetActive(!upgradePage);
   if(upgradePage)return;
   int i=System.Array.IndexOf(shardOrder,focusId);
   var v=navSlot87>=0?Socket(navSlot87):Grid(Mathf.Max(0,i));
   MoveCursor99(selector87,v,navSlot87>=0?1.13f:1.02f);
 }
 void MoveCursor99(Transform cursor,Vector2 v,float size){
   var anchor=cursor.parent.parent;
   var camera=GameCameras.instance.hudCamera;
   if(!camera)return;
   // The equipment overlay has its own orthographic size. Position the
   // native cursor in the actual HK HUD camera, relative to the shared border.
   var center=camera.WorldToViewportPoint(anchor.position);
   Vector3 screen=new Vector3(.5f+(v.x-.5f*DisplayWidth)/Screen.height/camera.aspect,1-v.y/Screen.height,center.z);
   Vector3 local=anchor.InverseTransformPoint(camera.ViewportToWorldPoint(screen));
   local.z=-4.5f;cursor.localPosition=local;
   float pulse=Mathf.Clamp01(1-(Time.unscaledTime-selectPulse)*7);
   cursor.localScale=Vector3.one*(size+.15f*pulse);
 }
 bool Action87{get{return Accept131||Key(KeyCode.Return);}}
 void BeginNavigation87(){
   navSlot87=-1;repeatDir87=0;oldMouse87=Pointer;keyboard87=PadMode93;confirm87=Action87;
   if(System.Array.IndexOf(shardOrder,focusId)<0)focusId=shardOrder[0];
   PositionTrim87();
 }
 int Nearest87(int r,float x){
   int best=rows87[r];
   for(int i=best+1;i<rows87[r+1];i++)if(Mathf.Abs(Grid(i).x-x)<Mathf.Abs(Grid(best).x-x))best=i;
   return best;
 }
 bool Navigate87(bool left,bool right){
   if(LockCharms105)navSlot87=-1;
   int dir=PanelPad130(Panel130.Book);
   if(dir!=0)oldMouse87=Pointer;
   if(left||right||(Pointer-oldMouse87).sqrMagnitude>1){keyboard87=false;oldMouse87=Pointer;}
   if(!PadMode93&&dir==0)dir=Key(KeyCode.A)?-1:Key(KeyCode.D)?1:
       Key(KeyCode.W)?-2:Key(KeyCode.S)?2:0;
   bool act=Action87,press=act&&!confirm87;confirm87=act;
   bool move=dir!=0&&(dir!=repeatDir87||Time.unscaledTime>=repeatAt87);
   if(move)repeatAt87=Time.unscaledTime+(dir==repeatDir87?.105f:.34f);
   repeatDir87=dir;
   if(move||press){
     keyboard87=true;selectPulse=Time.unscaledTime;
     int i=System.Array.IndexOf(shardOrder,focusId);
     if(move&&upgradePage){
       plusIndex=(plusIndex+(dir<0?4:1))%5;
     }else if(move&&navSlot87>=0){
       int slot=navSlot87;
       if(dir==2){i=Nearest87(0,Socket(slot).x);navSlot87=-1;}
       else if(Mathf.Abs(dir)==1){
         do{slot+=dir;}while(slot>=0&&slot<Capacity81&&sockets[slot]==0);
         if(slot>=0&&slot<Capacity81)navSlot87=slot;
         else{NativeBook84.SendEvent(dir<0?"MOVE PANE L":"MOVE PANE R");return true;}
       }
     }else if(move){
       int row=Row87(i);
       if(Mathf.Abs(dir)==1){
         if(i+dir<rows87[row]||i+dir>=rows87[row+1]){NativeBook84.SendEvent(dir<0?"MOVE PANE L":"MOVE PANE R");return true;}
         i+=dir;
       }else if(row==0&&dir<0){
         if(!LockCharms105)for(int j=0;j<Capacity81;j++)if(sockets[j]>0&&(navSlot87<0||Mathf.Abs(Socket(j).x-Grid(i).x)<Mathf.Abs(Socket(navSlot87).x-Grid(i).x)))navSlot87=j;
       }else i=Nearest87(Mathf.Clamp(row+(dir<0?-1:1),0,3),Grid(i).x);
     }
     if(upgradePage){
       int id=upgradeSkills[plusIndex];
       if(press&&journey70)PanelTip(GearTip91(id,plusIndex));
       else if(press){Upgrade(id,!Upgraded(id));SaveBuild();}
     }else{
       focusId=underMouse=navSlot87>=0?sockets[navSlot87]:shardOrder[i];
       if(press){ToggleGem(focusId);navSlot87=-1;}
     }
   }
   if(Key(KeyCode.Alpha1)||Key(KeyCode.Alpha2)||Key(KeyCode.Alpha3))keyboard87=false;
   return keyboard87;
 }
}
}
