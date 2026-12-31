using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using System.Drawing;
using System.Reflection;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
[assembly:AssemblyVersion("0.9.30.0")]
[assembly:AssemblyTitle("奥日×空洞 · Steam 一键安装")]
[assembly:AssemblyDescription("Steam 本机提取与独立副本安装 · 0.9.30 双入口")]
class InstallForm : Form {
 static Color ink=Color.FromArgb(223,242,246), dim=Color.FromArgb(164,192,207), ice=Color.FromArgb(109,227,212);
 Label status,detail,folder;
 TextBox hk,ori;
 Button findHK,findOri,rescan;
 Button choose;
 Button next,logs;
 ProgressBar bar;
 bool busy,done;
 string lastLog="";
 Label Txt(string s,int x,int y,int w,int h,float size,Color col,bool bold=false){
  var l=new Label{AutoSize=false,Text=s,Location=new Point(x,y),Size=new Size(w,h),ForeColor=col,Font=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular),TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true,UseMnemonic=false};
  Controls.Add(l);return l;
 }
 Button Btn(string text,int x,int y,int w,Color bg,Color fg){
  var b=new Button{FlatStyle=FlatStyle.Flat,Location=new Point(x,y),Size=new Size(w,43),BackColor=bg,ForeColor=fg,Text=text,Cursor=Cursors.Hand,Font=new Font("Microsoft YaHei UI",10,FontStyle.Bold)};
  b.FlatAppearance.BorderSize=0;Controls.Add(b);return b;
 }
 static void OpenFolder(string dir){
  Process.Start(new ProcessStartInfo{FileName=dir,UseShellExecute=true});
 }
 TextBox PathField(int y,string exe,out Button browse){
  var entry=new TextBox{Location=new Point(36,y),Size=new Size(548,30),BackColor=Color.FromArgb(34,56,75),ForeColor=ink,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Microsoft YaHei UI",10)};
  Controls.Add(entry);
  browse=Btn("选择…",594,y-2,98,Color.FromArgb(37,62,82),ink);
  browse.Height=31;
  browse.Click+=delegate{
   using(var dialog=new OpenFileDialog{Title="在游戏文件夹中选择 "+exe,Filter=exe+"|"+exe,CheckFileExists=true,Multiselect=false,RestoreDirectory=true}){
    if(Directory.Exists(entry.Text))dialog.InitialDirectory=entry.Text;
    if(dialog.ShowDialog()==DialogResult.OK)entry.Text=Path.GetDirectoryName(dialog.FileName);
   }
  };
  entry.TextChanged+=delegate{if(!busy&&!done)State();};
  return entry;
 }
 void State(){
  if(hk==null||ori==null||status==null||next==null)return;
  bool valid=!String.IsNullOrWhiteSpace(hk.Text)&&!String.IsNullOrWhiteSpace(ori.Text),reuse=Directory.Exists(Setup.Final);
  status.Text=!valid?"请补充未找到的游戏路径":reuse?"已找到独立副本，可检查已有安装":"准备就绪，点击一键安装后将校验两款游戏";
  next.Text=reuse?"检查已有安装":"一键安装";next.Enabled=valid;
  detail.Text=reuse?"已有安装会保留个人设置和游戏进度。":"安装前请关闭两款游戏。新副本将在第 4 槽预置白宫入口存档。";
 }
 void Editable(bool enabled){
  foreach(Control c in new Control[]{hk,ori,findHK,findOri,rescan,choose})c.Enabled=enabled;
 }
 public InstallForm(){
  Text="奥日×空洞  ·  Steam 一键安装";BackColor=Color.FromArgb(16,31,48);
  Font=new Font("Microsoft YaHei UI",10);AutoScaleMode=AutoScaleMode.None;
  FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
  ClientSize=new Size(730,601);
  Txt("奥日×空洞",32,21,370,49,23,ink,true);
  Txt("0.9.30  /  测试版",492,30,210,32,11,ice,true);
  Txt("自动读取 Steam 游戏库。也可以直接粘贴游戏文件夹路径，或点「选择」找到游戏程序。",35,70,664,28,9.5f,dim);
  Txt("空洞骑士   ·   hollow_knight.exe",35,107,656,25,10.5f,ink,true);
  hk=PathField(138,"hollow_knight.exe",out findHK);
  Txt("精灵与萤火意志   ·   oriwotw.exe",35,182,656,25,10.5f,ink,true);
  ori=PathField(213,"oriwotw.exe",out findOri);
  Txt("不知道装在哪？  打开 Steam → 库 → 右键对应游戏 → 管理 → 浏览本地文件。",35,255,667,25,10,ice,true);
  Txt("在弹出的文件夹按 Alt+D，再按 Ctrl+C，回到这里用 Ctrl+V 粘贴到上方对应栏。",35,282,670,24,9.5f,dim);
  folder=Txt("安装到   "+Setup.Final,35,327,527,26,10,ink,true);
  choose=Btn("更改目录",571,321,120,Color.FromArgb(37,62,82),ink);choose.Height=35;
  choose.Click+=delegate{
   using(var dialog=new FolderBrowserDialog{Description="选择本机英文目录。安装器会新建 "+Setup.FolderName+" 子目录。",SelectedPath=Setup.Parent}){
    if(dialog.ShowDialog()!=DialogResult.OK)return;
    try{Setup.Choose(dialog.SelectedPath);folder.Text="安装到   "+Setup.Final;State();}
    catch(Exception ex){MessageBox.Show(ex.Message,Text);}
   }
  };
  Txt("原游戏与已有 MOD 保持不变。首次安装需 7 GiB 可用空间，可从 GitHub 获取组件。",35,365,660,24,9.5f,dim);
  Txt("离线安装时，请把两个官方 ZIP 与安装器放在一起，无需解压。",35,389,666,25,9.5f,dim);
  rescan=Btn("重新识别",169,529,120,Color.FromArgb(37,62,82),ink);
  rescan.Click+=delegate{Discover();};
  status=Txt("正在读取 Steam 游戏库",35,423,657,27,11,ice,true);
  bar=new ProgressBar{Location=new Point(36,459),Size=new Size(655,8),Maximum=100};
  Controls.Add(bar);
  detail=Txt("请先关闭游戏。安装完成后可自行启动。",35,475,664,29,9.5f,dim);
  logs=Btn("查看日志",36,529,120,Color.FromArgb(37,62,82),ink);
  next=Btn("一键安装",504,529,187,ice,BackColor);next.Enabled=false;
  logs.Click+=delegate{var d=Path.Combine(Setup.Base,"Logs");if(Directory.Exists(d))OpenFolder(d);else MessageBox.Show("完成首次检查后将生成日志。",Text);};
  next.Click+=delegate{if(done){OpenFolder(Setup.Final);return;}Install();};
  Shown+=delegate{Discover();};
  FormClosing+=delegate(object o,FormClosingEventArgs e){if(busy){e.Cancel=true;detail.Text="请等本次操作完成后再关闭窗口。";}};
 }
 void Discover(){
  var test=new Setup();test.DiscoverPaths();
  hk.Text=test.Hollow==null?"":test.Hollow.Root;
  ori.Text=test.Ori==null?"":test.Ori.Root;
  hk.SelectionStart=0;ori.SelectionStart=0;
  State();
  if(test.DiscoveryError.Length>0)detail.Text=test.DiscoveryError.Split('\n')[0].Trim();
 }
 void Signal(int p,string text){
  if(IsDisposed)return;
  BeginInvoke((Action)delegate{if(!busy)return;bar.Value=Math.Max(bar.Value,p);status.Text=text;});
 }
 void Install(){
  if(next.Text=="重新检测"){Discover();return;}
  busy=true;Editable(false);next.Enabled=false;bar.Value=0;status.Text="正在准备安装";detail.Text="安装期间请保持两款游戏关闭。";
  var task=new Setup{HollowInput=hk.Text,OriInput=ori.Text};task.Report=Signal;
  Task.Factory.StartNew(delegate{
   string error=Program.Run(task,"--install");
   BeginInvoke((Action)delegate{
    busy=false;Editable(error!=null);next.Enabled=true;lastLog=task.LastLog;
    if(error!=null){
     status.Text="本次操作已停止";bar.Value=0;next.Text="重试";detail.Text="已有文件与存档保留在原位置。";
     MessageBox.Show(error+"\n\n"+lastLog,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);return;
    }
    done=true;bar.Value=100;
    status.Text=(task.Mode=="install"?"独立副本安装完成":"已有安装检查通过")+"    耗时 "+task.Times["total"].ToString("F1")+" 秒";
    detail.Text=task.Mode=="install"
     ?"Play.exe 为兼容手感。两个测试入口共用存档，附奥日参数调整.exe。"
     :"Play.exe 和完全奥日手感还原测试版.exe 均可读取原有存档。";
    next.Text="打开游戏目录";
   });
  });
 }
}
class Program {
 public static string Run(Setup task,string action){
  try{task.StartLog(action);task.Run(action);task.Finish(true);return null;}
  catch(Exception ex){
   try{task.Write(ex.ToString());task.Finish(false);}catch{}
   return ex.Message;
  }
 }
 [STAThread]static int Main(string[] args){
  string hk="",ori="";
  if(args.Length==4){hk=args[2];ori=args[3];args=args.Take(2).ToArray();}
  if(args.Length==2){
   try{Setup.Choose(args[1]);args=new string[]{args[0]};}catch{return 2;}
  }
  if(args.Length==1&&new[]{"--detect","--install","--verify","--full-verify"}.Contains(args[0])){
   return Run(new Setup{HollowInput=hk,OriInput=ori},args[0])==null?0:1;
  }
  if(args.Length!=0)return 2;
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new InstallForm());return 0;
 }
}


