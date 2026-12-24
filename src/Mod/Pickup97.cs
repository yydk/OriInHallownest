using System.Collections.Generic;
using UnityEngine;

namespace OriHall {
public partial class Bridge {
 sealed class ItemReach97 {
   public BoxCollider2D box;
   public Vector2 size,offset;
   public float extra;
   public bool adjusted;
   public void Set(bool small){
     if(adjusted==small)return;
     adjusted=small;
     // Preserve the top and both side edges. The art and the native inspect
     // state machine, including its grounded check and UP input, stay intact.
     box.size=small?size+Vector2.up*extra:size;
     box.offset=small?offset-Vector2.up*(extra*.5f):offset;
   }
 }
 readonly List<ItemReach97> itemReach97=new List<ItemReach97>();
 void TrackPickup97(GameObject go,string fsm){
   if(!journey70||palace84||(fsm!="inspect"&&fsm!="Inspect")||!go||go.name!="Inspect Region")return;
   var parent=go.transform.parent;
   if(!parent||!(parent.name=="Super Dash Get"||FSMUtility.LocateFSM(parent.gameObject,"Shiny Control")))return;
   var c=go.GetComponent<BoxCollider2D>();
   if(!c||!c.isTrigger)return;
   for(int i=0;i<itemReach97.Count;i++)if(itemReach97[i].box==c)return;
   float sy=c.transform.TransformVector(Vector3.up).y;
   if(sy<=.001f)return;
   // Compensate for the missing tenth of the hero hull and a small contact
   // tolerance in world units, including scaled pedestals and pooled drops.
   float height=baseHull85.y>0?baseHull85.y:1.28f;
   var entry=new ItemReach97{box=c,size=c.size,offset=c.offset,extra=(height*(1-Size85)+.06f)/sy};
   itemReach97.Add(entry);
   entry.Set(CoreRoute95);
 }
 void RefreshPickups97(bool release){
   bool on=!release&&CoreRoute95;
   for(int i=itemReach97.Count-1;i>=0;i--){
     var t=itemReach97[i];
     if(t.box)t.Set(on);
     if(release||!t.box)itemReach97.RemoveAt(i);
   }
 }
}
}
