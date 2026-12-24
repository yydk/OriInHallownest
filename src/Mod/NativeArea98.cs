using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // Deepnest_01b has two overlapping controllers at the same origin. Both
 // wait for contact, but only top2 has the three native trigger shapes.
 // Attach the same bounds to the empty controller once the hero is ready.
 void ReadyArea98(On.AreaTitleController.orig_DoPlay orig,AreaTitleController c){
   if(enabledOri&&Practice&&c&&c.waitForTrigger&&c.areaEvent=="DEEPNEST"&&
      c.doorTrigger=="top1"&&c.gameObject.scene.name=="Deepnest_01b"&&
      !c.GetComponent<Collider2D>()&&hero&&hero.GetEntryGateName()==c.doorTrigger){
     foreach(var go in c.gameObject.scene.GetRootGameObjects()){
       if(go==c.gameObject||go.name!="Area Title Controller"||!go.GetComponent<AreaTitleController>())continue;
       foreach(var source in go.GetComponents<BoxCollider2D>()){
         if(!source.isTrigger||!source.enabled)continue;
         var shape=c.gameObject.AddComponent<BoxCollider2D>();
         shape.isTrigger=true;
         shape.offset=c.transform.InverseTransformPoint(source.transform.TransformPoint(source.offset));
         shape.size=source.size;
       }
       break;
     }
   }
   orig(c);
 }
}
}
