using UnityEngine;
namespace OriHall {
public partial class Bridge {
 int dreamRoom84=-1;
 PlayMakerFSM birth84,ledge84,wings91;
 Renderer wingsActor91;
 // The Wings switch to a room-local tk2d Knight for Get1/Get2. Follow
 // its anchor only while active. The item FSM still owns the fall and landing.
 bool WingsFilm91(HeroController h){
   if(!wings91||!wingsActor91||!wings91.isActiveAndEnabled||h.cState.dead)return false;
   Mask84(wingsActor91,true);
   string state=wings91.ActiveStateName;
   if(state!="Getting"&&state!="Get1"&&state!="Get2"&&state!="Get End"&&state!="Fall")return false;
   bool dummy=wingsActor91.enabled&&wingsActor91.gameObject.activeInHierarchy;
   bool falling=state=="Fall";
   var anchor=dummy?wingsActor91:native;
   var foot=anchor.transform.position-Vector3.up*.82f;
   rig.Draw(falling?"FallLongLoop":"GetAbilityBLoop",1,true,Time.deltaTime,stage3D.ModelOrigin(foot),Scale,h.cState.facingRight,native,false,null,-1,null,0);
   liveLeaf=0;featherRig.Hide();blade.Hide();
   lumina.Draw(foot,native,Time.deltaTime,false);
   stage3D.Show(foot,anchor,false,Vector3.zero,lumina.BodyTexture);
   native.forceRenderingOff=true;
   return true;
 }
 Renderer entering84,grasp84,fall84;
 string state84;
 float since84;
 static Renderer Actor84(PlayMakerFSM f,string id){
   if(f==null)return null;
   var t=f.transform.Find(id);return t==null?null:t.GetComponent<Renderer>();
 }
 static void Mask84(Renderer r,bool on){if(r!=null)r.forceRenderingOff=on;}
 void RestoreFilm84(){
   ClearFilm101();ClearLift98();ResetTemple88();Mask84(wingsActor91,false);wingsActor91=null;wings91=null;
   Mask84(dreamActor85,false);Mask84(entering84,false);Mask84(grasp84,false);Mask84(fall84,false);
   state84=null;
 }
 bool ReplaceDummy84(HeroController h){
   var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
   if(scene.handle!=dreamRoom84){
     RestoreFilm84();dreamRoom84=scene.handle;
     dreamActor85=null;dreamClip85=null;
     birth84=ledge84=null;entering84=grasp84=fall84=null;
     if(scene.isLoaded){
       // A scene-local stand-in is animated while HeroController is invisible.
       // Only touch this exact live sprite. No video surfaces or boss actors.
       foreach(var root in scene.GetRootGameObjects()){
         BindFilm101(root,scene.name);
         if(scene.name=="RestingGrounds_04"&&root.name=="Dreamer Scene 2"){
           var lift=root.transform.Find("Knight Lift");
           if(lift)liftActor98=lift.GetComponent<Renderer>();
         }
         if(scene.name=="Abyss_21"&&root.name=="Shiny Item DJ"){
           wings91=FSMUtility.LocateFSM(root,"DJ Control");wingsActor91=Actor84(wings91,"Knight Cutscene");
         }
         if(scene.name=="Crossroads_ShamanTemple"&&root.name=="_Props")BindTemple88(root);
         var t=root.name=="Dream Entry"?root.transform:root.transform.Find("Dream Entry");
         if(!t)continue;
         var dummy=t.Find("Knight Dream Arrival");if(!dummy)continue;
         dreamActor85=dummy.GetComponent<Renderer>();dreamClip85=dummy.GetComponent<tk2dSpriteAnimator>();
       }
     }else dreamRoom84=-1;
     if(scene.name=="Dream_Abyss"){
       foreach(var f in Resources.FindObjectsOfTypeAll<PlayMakerFSM>()){
         if(!f||f.gameObject.scene!=scene||f.FsmName!="Control")continue;
         if(f.name=="Entry Cutscene")birth84=f;
         if(f.name=="End Cutscene")ledge84=f;
       }
       entering84=Actor84(birth84,"Dummy");grasp84=Actor84(ledge84,"Dummy");fall84=Actor84(ledge84,"Dummy Over");
     }
   }
   if(Film101(h))return true;
   if(DrawLift98(h))return true;
   if(wingsActor91&&WingsFilm91(h))return true;
   if(templeActor88&&TempleFilm88(h))return true;
   if(dreamActor85!=null){
     bool active=dreamActor85.enabled&&dreamActor85.gameObject.activeInHierarchy&&!h.cState.dead;
     Mask84(dreamActor85,active);
     if(active&&!native.enabled){DrawDream85(h);return true;}
   }
   if(scene.name!="Dream_Abyss")return false;
   Renderer actor=null;
   if(entering84!=null&&entering84.enabled&&entering84.gameObject.activeInHierarchy)actor=entering84;
   if(grasp84!=null&&grasp84.enabled&&grasp84.gameObject.activeInHierarchy)actor=grasp84;
   if(fall84!=null&&fall84.enabled&&fall84.gameObject.activeInHierarchy)actor=fall84;
   if(actor==null||swing!=null||h.cState.dead){RestoreFilm84();return false;}
   bool entry=actor==entering84;
   var source=entry?birth84:ledge84;string st=source.ActiveStateName;
   if(string.IsNullOrEmpty(st)||st=="Idle"||st=="Init"||entry&&(st=="End"||!st.StartsWith("Climb")&&st!="Input 4"&&st!="Input 5")){
     RestoreFilm84();return false;
   }
   var b=actor.bounds;
   if(b.size.sqrMagnitude<.0001f){RestoreFilm84();return false;}
   if(st!=state84){
     state84=st;since84=Time.time;
   }
   Mask84(entering84,entry);Mask84(grasp84,!entry);Mask84(fall84,!entry);
   string key;float age=Time.time-since84;
   Vector3 foot=new Vector3(b.center.x,b.min.y,actor.transform.position.z);
   if(entry){
     key=st=="Climb 3"?"EdgeClamber":st=="Climb 2"||st=="Input 5"?"CrouchWalk":"Crouch";
     foot.y=b.max.y-1.13f;
   }else{
     bool drop=actor==fall84||st=="Fall"||b.center.y<225;
     key=drop?"FallLongLoop":st=="Clamber Up"?"EdgeClamber":"GrabWall";
     foot.y=b.max.y-1.73f;
   }
   var origin=stage3D.ModelOrigin(foot);
   rig.Draw(key,1,key!="EdgeClamber",Time.deltaTime,origin,Scale,true,native,false,null,key=="EdgeClamber"?Mathf.Min(age,.43f):-1,null,0);
   liveLeaf=0;featherRig.Hide();blade.Hide();
   lumina.Draw(foot,native,Time.deltaTime,false);
   stage3D.Show(foot,actor,false,Vector3.zero,lumina.BodyTexture);
   native.forceRenderingOff=true;
   return true;
 }
 // Non-item rooms may not have the UI Msg Get Item prefab in memory.
 // Keep the same acquisition animation, icon and acknowledgement in that case.
 bool UsingFallback84{get{return Acquiring81&&openedGift81&&ourLock81&&missingCard101&&(!ritual90||ending90<0);}}
 void FallbackGift84(Camera cam){
   if(ending90>=0&&ritual90)return;
   if(!UsingFallback84||!kitReady||!enabledOri||cam!=hudCamera||cam==null)return;
   var g=Pair137?pair137:gifts81[currentGift81];
   GL.PushMatrix();
   try{
     UIReady();GL.LoadPixelMatrix(0,DisplayWidth,Screen.height,0);
     float s=PageSize;
     Box(0,0,DisplayWidth,Screen.height,new Color(.002f,.005f,.022f,.93f));
     Mark(icons[17],At(0,.365f),s*1.08f,new Color(.11f,.28f,.54f,.46f));
     IconGlow(At(0,.329f),s*.264f);
     var img=currentGift81=="hasDash"&&dashArt90?dashArt90:currentGift81=="hasDoubleJump"&&wingsArt90?wingsArt90:g.icon<0?gemTex[gems[-g.icon].tex]:icons[g.icon];
     if(Pair137&&dashArt90){
       Mark(icons[12],At(-.108f,.329f),s*.186f,Color.white);
       Mark(dashArt90,At(.108f,.329f),s*.186f,Color.white);
     }else if(Trio91&&wingsArt90&&dashArt90){
       Mark(wingsArt90,At(-.215f,.329f),s*.186f,Color.white);
       Mark(icons[12],At(0,.329f),s*.186f,Color.white);
       Mark(dashArt90,At(.215f,.329f),s*.186f,Color.white);
     }else Mark(img,At(0,.329f),s*.205f,Color.white);
     PageWords(0,.134f,Prefix84(currentGift81,g),.029f,pearl);
     PageWords(0,.506f,g.title,.051f,Color.white);LightLine(0,.593f,.63f);
     PageWords(0,.668f,GiftLine88(g,false),.029f,pearl);PageWords(0,.733f,GiftLine88(g,true),.029f,pearl);
     PageWords(0,.882f,Label93(4)+"    继续",.024f,ice);
   }finally{EndPaint();GL.PopMatrix();}
 }
}
}
