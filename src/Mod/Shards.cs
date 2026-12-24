using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
namespace OriHall {
public partial class Bridge {
 sealed class Gem {
   public readonly int id,tex;public readonly string name;public readonly float[][] values;
   public Gem(int id,string name,int tex,params float[][] values){
     this.id=id;this.name=name;this.tex=tex;this.values=values;
   }
 }
 readonly Gem[] gems=new Gem[48];
 readonly int[] rank=new int[48];
 readonly bool[] equipped=new bool[48];
 readonly int[][] builds={new int[8],new int[8],new int[8]};
 int preset;
 int[] sockets{get{return builds[preset];}}
 bool blazePlus=true,starPlus=true,sentryPlus=true;
 float SentryRate{get{return sentryPlus?FastSentry:1;}}
 float BowTime{get{return Has(14)?Val(14):1;}}
 float CostFactor{get{return (Has(1)?Val(1):1)*(Charm83(33)?1-Ratio84(Hit81.Twister):1);}}
 static bool Reserved(int id){return id==33||id==23||id==30||id==39;}
 bool Has(int id){return equipped[id]&&!LockCharms105;}
 float Val(int id,int param=0){
   int r=rank[id];
   switch(id){
     case 1:if(param==0)return 1-Ratio84(Hit81.Overload);break;
     case 3:return Add84(Hit81.Wing);
     case 9:if(param==2)return Ratio84(Hit81.Scatter);break;
     case 13:if(param==0)return Add84(Hit81.Reckless1+r);break;
     case 28:return param==0?Add84(Hit81.LastStand):Ratio84(Hit81.Threshold);
     case 32:if(param==0)return Ratio84(Hit81.Bash1+r);break;
     case 35:if(param==0)return Ratio84(Hit81.Briar1+r);break;
     case 40:return param==0?Ratio84(Hit81.Crit1+r):Add84(Hit81.CritAmp);
     case 41:if(param==1)return Add84(Hit81.Surge1+r);break;
     case 43:return Add84(Hit81.Vital1+r);
     case 46:if(param==0)return Ratio84(Hit81.ShardBomb);break;
     case 47:if(param==1||param==2)return Ratio84(param==1?Hit81.ArcNext:Hit81.ArcRest);break;
   }
   return gems[id].values[r][param];
 }
 string GemPath{get{
   return Path.Combine(PublicRuntime.Folder,"shards.txt");
 }}
 static readonly int[] upgradeSkills={1,3,4,6,8};
 static readonly string[] upgradeNames={"震荡猛击","爆炸长矛","回旋星驻留","充能烈焰","哨兵加速"};
 bool Upgraded(int n){return n==1?hammerPlus:n==3?spearPlus:n==4?starPlus:n==6?blazePlus:n==8&&sentryPlus;}
 void Upgrade(int n,bool yes){
   switch(n){case 1:hammerPlus=yes;break;case 3:spearPlus=yes;break;case 4:starPlus=yes;break;
     case 6:blazePlus=yes;break;case 8:sentryPlus=yes;break;}
 }
 void ActivateSet(){
   bool hard=Has(4);
   Array.Clear(equipped,0,48);
   foreach(int k in sockets)if(k>0&&Found81(k))equipped[k]=true;
   if(skill==Skill.Arc&&rapidBow!=Has(14))StopSkill();
   energy=Mathf.Min(pool,energy);
   if(hard&&!Has(4))UndoToughness();
   if(!hard&&Has(4))foreach(var h in FindObjectsOfType<HealthManager>())Toughen(h);
 }
 bool BenchOnly88(){
   if(LockCharms105){PanelTip("护符封印中，无法更换精灵碎片");return false;}
   if(PlayerData.instance!=null&&PlayerData.instance.atBench)return true;
   PanelTip("请坐在长椅上更换精灵碎片");return false;
 }
 void ToggleGem(int id){
   if(id<=0||id>=48||gems[id]==null||Reserved(id))return;
   if(!Found81(id)){PanelTip("未获得");return;}
   if(!BenchOnly88())return;
   int n=Array.IndexOf(sockets,id);
   if(n>=0)sockets[n]=0;
   else{
     int empty=Array.IndexOf(sockets,0);
     if(empty<0||empty>=Capacity81){PanelTip("槽位已满，先点上方的碎片卸下");return;}
     sockets[empty]=id;
   }
   ActivateSet();SaveBuild();selectPulse=Time.unscaledTime;
 }
 void ChangeLevel(int id){
   if(id<1||id>=48||!Found81(id)||gems[id]==null||gems[id].values.Length<=1)return;
   if(MaxRoute105){PanelTip("已升至最高等级");return;}
   if(journey70&&!palace84){PanelTip("前往萨鲁巴的店升级碎片");return;}
   if(!BenchOnly88())return;
   rank[id]=(rank[id]+1)%gems[id].values.Length;
   ActivateSet();SaveBuild();selectPulse=Time.unscaledTime;
 }
 static int[] Numbers(string l,int n){
   string[] tokens=l.Split(',');if(tokens.Length!=n)throw new InvalidDataException("shard fields");
   return Array.ConvertAll(tokens,int.Parse);
 }
 void ReadBuild(){
   if(!File.Exists(GemPath))return;
   try{
     var s=File.ReadAllLines(GemPath);
     if(s.Length!=7||(s[0]!="OriShards1"&&s[0]!="OriShards2"))throw new InvalidDataException("shard schema");
     int pick=int.Parse(s[1]);if(pick<0||pick>=3)throw new InvalidDataException("shard selection");
     int[] lv=Numbers(s[2],48),up=Numbers(s[3],upgradeSkills.Length);
     var sets=new int[3][];
     for(int i=0;i<3;i++){
       sets[i]=Numbers(s[4+i],8);var seen=new HashSet<int>();
       for(int j=0;j<8;j++)if(Reserved(sets[i][j])||s[0]=="OriShards1"&&sets[i][j]==5)sets[i][j]=0;
       foreach(int k in sets[i])if(k!=0&&(k<0||k>=48||gems[k]==null||!seen.Add(k)))throw new InvalidDataException("shard ID");
     }
     for(int j=0;j<up.Length;j++)Upgrade(upgradeSkills[j],up[j]==1);
     foreach(var g in catalog)rank[g.id]=Mathf.Clamp(lv[g.id],0,g.values.Length-1);
     for(int j=0;j<3;j++)builds[j]=sets[j];
     preset=pick;ActivateSet();
   }catch(Exception e){Note("shards load "+e.Message);PanelTip("碎片配置未能读取，暂用空槽");}
 }
 string JoinValues(int[] a){return string.Join(",",Array.ConvertAll(a,x=>x.ToString()));}
 void SaveBuild(){
   if(journey70){
     if(growthReady81&&loaded70&&AtSeat70(PlayerData.instance))gearDirty84=true;
     return;
   }
   try{
     int[] up=Array.ConvertAll(upgradeSkills,x=>Upgraded(x)?1:0);
     string file=GemPath;
     File.WriteAllLines(file+".tmp",new[]{"OriShards2",preset.ToString(),JoinValues(rank),JoinValues(up),JoinValues(builds[0]),JoinValues(builds[1]),JoinValues(builds[2])});
     if(File.Exists(file))File.Replace(file+".tmp",file,null);else File.Move(file+".tmp",file);
   }catch(Exception e){Note("shards write "+e.Message);PanelTip("无法保存碎片配置");}
 }
 void LoadShards(){
   foreach(var g in catalog)gems[g.id]=g;
   using(var r=new BinaryReader(File.OpenRead(Path.Combine(PublicRuntime.Folder,"ori-shards.bin")))){
     if(System.Text.Encoding.ASCII.GetString(r.ReadBytes(8))!="OriGem60")throw new InvalidDataException("shard pack");
     int count=r.ReadInt32();
     for(int i=0;i<count;i++){
       int id=r.ReadInt32(),w=r.ReadInt32(),h=r.ReadInt32(),fmt=r.ReadInt32(),size=r.ReadInt32();
       var t=new Texture2D(w,h,(TextureFormat)fmt,false);t.wrapMode=TextureWrapMode.Clamp;
       t.LoadRawTextureData(r.ReadBytes(size));t.Apply(false,true);gemTex.Add(id,t);
     }
     if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("shard pack length");
   }
   if(!portable102)ReadBuild();
   Note("Shard slots 8 / catalog "+catalog.Length+" / art "+gemTex.Count);
 }
 void InstallShards(){
   InstallCharms83();InstallNative83();
   On.HutongGames.PlayMaker.Actions.SendEventByName.OnEnter+=ZoteTalk89;
   On.tk2dSpriteAnimator.Play_tk2dSpriteAnimationClip_float_float+=PoseZ105;
   On.HutongGames.PlayMaker.Actions.BoolTest.OnEnter+=LiftGuard99;
   On.HutongGames.PlayMaker.Actions.SendEventByName.OnEnter+=LiftCall99;
   On.PlayerData.TakeHealth+=LoseLife;
   On.PersistentBoolItem.Start+=ReadPersistence;
   On.PersistentBoolItem.SaveState+=SavePersistence;
   IL.GeoControl.OnEnable+=SwarmCoin;
   On.HealthManager.Die+=OnKill;
   On.HealthManager.Start+=EnemySpawn;
   On.SetDamageHeroAmount.OnEnter+=Balloon102;
   On.HutongGames.PlayMaker.Actions.SendEventByName.OnEnter+=Spring102;
 }
 void ReleaseShards(){
   ReleaseCharms83();ReleaseNative83();
   On.HutongGames.PlayMaker.Actions.SendEventByName.OnEnter-=ZoteTalk89;
   On.tk2dSpriteAnimator.Play_tk2dSpriteAnimationClip_float_float-=PoseZ105;
   On.HutongGames.PlayMaker.Actions.BoolTest.OnEnter-=LiftGuard99;
   On.HutongGames.PlayMaker.Actions.SendEventByName.OnEnter-=LiftCall99;
   On.PlayerData.TakeHealth-=LoseLife;UndoToughness();
   On.PersistentBoolItem.Start-=ReadPersistence;
   On.PersistentBoolItem.SaveState-=SavePersistence;revived.Clear();
   IL.GeoControl.OnEnable-=SwarmCoin;
   On.HealthManager.Die-=OnKill;
   On.HealthManager.Start-=EnemySpawn;
   On.SetDamageHeroAmount.OnEnter-=Balloon102;
   On.HutongGames.PlayMaker.Actions.SendEventByName.OnEnter-=Spring102;
   RestorePointer();
   foreach(var t in gemTex.Values)if(t!=null)Destroy(t);
 }
}
}
