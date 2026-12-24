using UnityEngine;

namespace OriHall {
public partial class Bridge {
 // 0.8.3 delegates page selection, pickup auto-navigation and bench entry
 // back to HK's original inventory. No pane or charm flag is suppressed.
 void InstallInventory80(){
   InitPane84();
   Camera.onPreCull+=Illuminate83;
   Camera.onPostRender+=RestoreVignette83;
 }
}
}
