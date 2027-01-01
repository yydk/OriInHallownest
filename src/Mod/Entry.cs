using System;
using System.IO;
using System.Reflection;
using Modding;
using UnityEngine;

namespace OriHall {
 public sealed class OriInHallownest : Mod {
  // Upgrades keep the Unity profile of the original standalone installation.
  static bool IsolatedProduct(string name){
   return name=="Ori Hall 0919"||name=="Ori Hall 0920"||name=="Ori Hall 0921"||name=="Ori Hall 0922"||name=="Ori Hall 0923"||name=="Ori Hall 0924"||name=="Ori Hall 0925"||name=="Ori Hall 0926"||name=="Ori Hall 0927"||name=="Ori Hall 0928"||name=="Ori Hall 0929"||name=="Ori Hall 0930"||name=="Ori Hall 0931";
  }
  public override string GetVersion(){return "0.9.31";}
  internal static string GameVersion(){
   var f=typeof(Constants).GetField("GAME_VERSION",BindingFlags.Static|BindingFlags.Public);
   return f!=null?Convert.ToString(f.GetValue(null)):Application.version;
  }
  internal static int Api(){
   var f=typeof(ModHooks).GetField("_modVersion",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic);
   return f!=null&&f.IsLiteral&&f.FieldType==typeof(int)?(int)f.GetRawConstantValue():0;
  }
  public override void Initialize(){
   if(started)return;
   string game=GameVersion(), unity=Application.unityVersion;
   string dir=Directory.GetParent(Application.dataPath).FullName;
   string folder=Path.GetDirectoryName(typeof(OriInHallownest).Assembly.Location);
   int api=Api();Version version;
   var core=typeof(Constants).Assembly;
   var info="Ori "+GetVersion()+" / HK "+game+" / Unity "+unity+" / API "+api;
   if(!Version.TryParse(game,out version)||version<new Version(1,5,12620)||!unity.StartsWith("6000.")||
      (api!=0&&api<78)||IntPtr.Size!=8||!IsolatedProduct(Application.productName)||
      core.GetType("TMProOld.TextMeshPro",false)==null||core.GetType("HeroVibrationController",false)==null||
      !File.Exists(Path.Combine(dir,"OriInHallownest.install"))||
      !File.Exists(Path.Combine(folder,"portable.flag"))){
     LogError(info+" / unsupported installation");return;
   }
   try{
    Log(info+" / Modern");
    PublicRuntime.Install(folder,game);
    started=true;
    Log("Ori Modern ready");
    UnityEngine.Debug.Log("[Ori] OIH 0.9.31 initialized");
   }catch(Exception ex){LogError(info+" / "+ex.GetBaseException().ToString());throw;}
  }
  static bool started;
 }
}
