using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using System.Collections.Generic;
[assembly:AssemblyTitle("奥日×空洞 · 参数调整")]
[assembly:AssemblyVersion("0.9.31.0")]
namespace OriHall {
internal sealed class Editor:Form {
 static readonly Color ink=Color.FromArgb(20,41,65),muted=Color.FromArgb(73,97,117),teal=Color.FromArgb(0,108,114),paper=Color.FromArgb(241,246,250);
 readonly DataGridView grid=new DataGridView();
 readonly ComboBox mode=new ComboBox(),stack=new ComboBox();
 readonly TextBox query=new TextBox();
 readonly Label folder=new Label(),detail=new Label(),status=new Label(),scope=new Label();
 readonly Button[] tabs=new Button[3];
 Button save,reset,stepDown,stepUp;
 Profile p;
 int tab;
 bool loading;
 string message="";
 bool Shared{get{return tab==2;}}
 int Mode{get{return Math.Max(mode.SelectedIndex,0);}}
 static void Place(Control parent,Control c,int x,int y,int w,int h){
  c.SetBounds(x,y,w,h);parent.Controls.Add(c);
 }
 static Label Caption(Control parent,string text,int x,int y,int w,int h,Color color,Label use=null){
  var l=use??new Label();l.UseMnemonic=false;l.AutoEllipsis=true;l.ForeColor=color;l.Text=text;
  l.TextAlign=ContentAlignment.MiddleLeft;Place(parent,l,x,y,w,h);return l;
 }
 static Button ActionButton(Control parent,string text,int x,int y,int width,int height,Action handler,bool primary=false){
  var b=new Button{Text=text,BackColor=primary?teal:Color.White,ForeColor=primary?Color.White:ink,Cursor=Cursors.Hand,FlatStyle=FlatStyle.Flat};
  b.FlatAppearance.BorderColor=primary?teal:Color.FromArgb(198,214,224);
  b.Click+=delegate{handler();};Place(parent,b,x,y,width,height);return b;
 }
 static void Combo(Control c,ComboBox box,string[] values,int x,int y,int w){
  box.DropDownStyle=ComboBoxStyle.DropDownList;box.IntegralHeight=true;
  box.Items.AddRange(values);box.SelectedIndex=0;Place(c,box,x,y,w,32);
 }
 internal Editor(string root){
  Text="奥日×空洞   /   参数调整   ·   0.9.31 测试版";Font=new Font("Microsoft YaHei UI",10f);
  AutoScaleMode=AutoScaleMode.None;StartPosition=FormStartPosition.CenterScreen;BackColor=paper;
  ClientSize=new Size(964,652);MinimumSize=new Size(820,480);KeyPreview=true;
  var header=new Panel{BackColor=ink};Place(this,header,0,0,964,75);header.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;
  Caption(header,"奥日×空洞    参数调整",22,5,385,36,Color.White).Font=new Font(Font.FontFamily,15,FontStyle.Bold);
  Caption(header,"0.9.31   /   测试版",290,11,326,28,Color.FromArgb(130,222,213));
  Caption(header,"请选择已安装的 0.9.31 独立副本",24,39,767,27,Color.FromArgb(194,214,229),folder).Anchor=header.Anchor;
  ActionButton(header,"选择游戏…",820,19,120,36,Pick).Anchor=AnchorStyles.Right|AnchorStyles.Top;
  string[] titles={"移动与连击","技能判定","伤害与回能"};
  for(int i=0;i<3;i++){int n=i;tabs[i]=ActionButton(this,titles[i],22+i*121,91,118,36,delegate{SelectPage(n);});}
  Combo(this,mode,new[]{"兼容手感测试版","完全奥日手感还原测试版"},409,94,237);
  var findLabel=Caption(this,"搜索",674,91,47,35,muted);findLabel.Anchor=AnchorStyles.Top|AnchorStyles.Right;
  Place(this,query,723,95,217,29);query.Anchor=AnchorStyles.Top|AnchorStyles.Right;
  Caption(this,"",24,131,625,31,muted,scope);
  Combo(this,stack,DamageOptions81.Modes87,721,131,219);stack.Visible=false;stack.Anchor=AnchorStyles.Top|AnchorStyles.Right;
  var rule=Caption(this,"增伤规则",641,129,80,31,muted);rule.Visible=false;rule.Anchor=stack.Anchor;
  stack.VisibleChanged+=delegate{rule.Visible=stack.Visible;};
  grid.AllowUserToAddRows=false;grid.AllowUserToDeleteRows=false;grid.AllowUserToResizeRows=false;
  grid.MultiSelect=false;grid.AutoGenerateColumns=false;grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
  grid.BorderStyle=BorderStyle.None;grid.BackgroundColor=Color.White;grid.GridColor=Color.FromArgb(224,233,240);
  grid.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal;grid.RowHeadersVisible=false;
  grid.EnableHeadersVisualStyles=false;grid.EditMode=DataGridViewEditMode.EditOnKeystrokeOrF2;
  grid.ColumnHeadersBorderStyle=DataGridViewHeaderBorderStyle.None;
  grid.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(220,232,241);
  grid.ColumnHeadersDefaultCellStyle.ForeColor=ink;grid.ColumnHeadersDefaultCellStyle.SelectionBackColor=Color.FromArgb(220,232,241);
  grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(6,0,0,0);grid.ColumnHeadersHeight=36;
  grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
  grid.RowTemplate.Height=34;grid.DefaultCellStyle.Padding=new Padding(6,0,0,0);grid.DefaultCellStyle.ForeColor=ink;
  grid.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(249,251,253);
  grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(211,240,237);grid.DefaultCellStyle.SelectionForeColor=ink;
  var names=new[]{"分类","参数","当前值","单位","默认值","允许范围","说明"};
  int[] widths={86,192,107,61,92,141,205};
  for(int i=0;i<names.Length;i++)grid.Columns.Add(new DataGridViewTextBoxColumn{
   Name="c"+i,HeaderText=names[i],ReadOnly=i!=2,Width=widths[i],SortMode=DataGridViewColumnSortMode.NotSortable,
   AutoSizeMode=i==6?DataGridViewAutoSizeColumnMode.Fill:DataGridViewAutoSizeColumnMode.None});
  grid.Columns[2].DefaultCellStyle.Font=new Font(Font,FontStyle.Bold);
  grid.Columns[2].DefaultCellStyle.ForeColor=teal;grid.Columns[2].DefaultCellStyle.SelectionForeColor=teal;
  Place(this,grid,22,166,918,325);grid.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top|AnchorStyles.Bottom;
  var bottom=new Panel();Place(this,bottom,0,493,964,159);bottom.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Bottom;
  Caption(bottom,"",24,2,914,46,ink,detail).Anchor=header.Anchor;
  stepDown=ActionButton(bottom,"－",22,52,44,34,delegate{Step(-1);});
  stepUp=ActionButton(bottom,"＋",69,52,44,34,delegate{Step(1);});
  reset=ActionButton(bottom,"单项默认",125,52,106,34,delegate{Defaults(false);});
  ActionButton(bottom,"本页默认",241,52,106,34,delegate{Defaults(true);});
  ActionButton(bottom,"重新读取",358,52,106,34,delegate{if(p!=null&&Discard())Open(p.game);});
  save=ActionButton(bottom,"保存更改",768,50,172,39,SaveChanges,true);save.Anchor=AnchorStyles.Top|AnchorStyles.Right;
  Caption(bottom,"",24,93,914,29,teal,status).Anchor=header.Anchor;
  Caption(bottom,"双击当前值输入数字，或选中一行后用 ＋ / － 微调。保存前自动备份，游戏内按 F5 重新读取。",24,121,920,28,muted).Anchor=header.Anchor;
  Resize+=delegate{
   int shrink=Math.Max(0,964-ClientSize.Width);
   query.Width=Math.Max(74,217-shrink);
   query.Left=ClientSize.Width-24-query.Width;findLabel.Left=query.Left-49;
   mode.Width=Math.Min(237,findLabel.Left-mode.Left-9);
   scope.Width=rule.Left-40;folder.Width=ClientSize.Width-190;
   grid.Columns[1].Width=192-shrink/4;
   grid.Columns[5].Width=141-shrink/12;
  };
  grid.CellValidating+=delegate(object o,DataGridViewCellValidatingEventArgs e){
   if(!loading&&p!=null&&e.ColumnIndex==2&&grid.IsCurrentCellInEditMode)
    e.Cancel=!TryEntry(grid.Rows[e.RowIndex],Convert.ToString(e.FormattedValue),false);
  };
  grid.CellParsing+=delegate(object o,DataGridViewCellParsingEventArgs e){
   if(loading||p==null||e.ColumnIndex!=2)return;
   var row=grid.Rows[e.RowIndex];
   TryEntry(row,Convert.ToString(e.Value),true);
   e.Value=Current((int)row.Tag);e.ParsingApplied=true;
  };
  grid.CellEndEdit+=delegate(object o,DataGridViewCellEventArgs e){if(!loading&&e.RowIndex>=0)RefreshAll();};
  grid.SelectionChanged+=delegate{if(!loading)Info();};
  grid.CellDoubleClick+=delegate(object sender,DataGridViewCellEventArgs e){
   if(e.RowIndex>=0){grid.CurrentCell=grid.Rows[e.RowIndex].Cells[2];grid.BeginEdit(true);}
  };
  mode.SelectedIndexChanged+=delegate{if(!loading)Fill();};
  query.TextChanged+=delegate{if(!loading)Fill();};
  stack.SelectedIndexChanged+=delegate{if(!loading&&p!=null){p.damage.stacking=stack.SelectedIndex;UpdateCount();}};
  FormClosing+=delegate(object sender,FormClosingEventArgs e){if(!Discard())e.Cancel=true;};
  KeyDown+=delegate(object sender,KeyEventArgs e){
   if(e.Control&&e.KeyCode==Keys.S){e.SuppressKeyPress=true;SaveChanges();}
   if(e.Control&&e.KeyCode==Keys.F){e.SuppressKeyPress=true;query.Focus();query.SelectAll();}
  };
  Fill();
  if(File.Exists(Path.Combine(Profile.Locate(root),"OriInHallownest.install")))Open(root);
  else Shown+=delegate{if(p==null)Pick();};
 }
 bool Discard(){
  return FinishEdit()&&(p==null||p.Count==0||MessageBox.Show(this,"放弃尚未保存的更改？",Text,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes);
 }
 void Alert(string text){MessageBox.Show(this,text,Text,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
 void Pick(){
  if(!Discard())return;
  using(var pick=new OpenFileDialog{Title="请选择 0.9.31 的 Play.exe 或完全奥日手感还原测试版.exe",Filter="游戏入口|Play.exe;"+Profile.Motion,RestoreDirectory=true}){
   if(pick.ShowDialog(this)==DialogResult.OK)Open(Path.GetDirectoryName(pick.FileName));
  }
 }
 void Open(string root,string note="已读取当前配置"){
  try{p=new Profile(root);folder.Text=p.game;message=note;Fill();}
  catch(Exception e){Alert(e.Message);}
 }
 void SaveChanges(){
  if(p==null||!FinishEdit()||p.Count==0)return;
  try{
   int count=p.Count;string backup=p.Save();
   Open(p.game,"已保存 "+count+" 项。按 F5 生效。备份在模组目录的 参数备份\\"+Path.GetFileName(backup));
  }catch(Exception e){Alert(e.Message);}
 }
 void SelectPage(int page){
  if(!FinishEdit())return;
  tab=page;loading=true;query.Clear();loading=false;Fill();
 }
 bool Match(string s){return s.IndexOf(query.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0;}
 void Fill(){
  loading=true;
  try{
   for(int i=0;i<3;i++){tabs[i].BackColor=i==tab?ink:Color.White;tabs[i].ForeColor=i==tab?Color.White:ink;}
   mode.Enabled=!Shared;stack.Visible=Shared;stack.Enabled=p!=null;
   grid.Rows.Clear();
   scope.Text=Shared?"两个入口共用。百分比按技能基准计算，下方预览采用初始骨钉。":
    tab==0?"仅调整所选入口。倍率相乘，建议每次小幅调整。":"仅调整所选入口。1 倍为此入口原有范围，视觉特效可能与判定不同。";
   grid.Columns[6].HeaderText=Shared?"基础预览":"说明";
   if(p!=null){
    stack.SelectedIndex=p.damage.stacking;
    if(!Shared)foreach(var r in Parameters138.rows){
     bool range=(int)r.id>=(int)Tune138.BashRange;
     if(range!=(tab==1)||!Match(r.title+" "+r.hint+" "+r.id))continue;
     Add((int)r.id,range?"判定":r.id==Tune138.SwordGapMs?"连击":"移动",r.title,r.Unit,r.Format(r.Default(Mode==1)),r.Format(r.min)+" – "+r.Format(r.max));
    }else foreach(var r in DamageOptions81.rows){
     if(Match(r.title+" "+r.description+" "+r.group+" "+r.id))Add((int)r.id,r.group,r.title,r.unit,r.Input(r.initial),r.Input(r.min)+" – "+r.Input(r.max));
    }
   }
   if(grid.Rows.Count>0)grid.CurrentCell=grid.Rows[0].Cells[2];
  }finally{loading=false;}
  Info();UpdateCount();
 }
 void Add(int i,string group,string name,string unit,string basic,string limits){
  var row=grid.Rows[grid.Rows.Add(group,name,"",unit,basic,limits,"")];row.Tag=i;RefreshRow(row);
 }
 string Current(int i){
  if(Shared)return DamageOptions81.rows[i].Input(p.damage.percent[i]);
  var r=Parameters138.rows[i];return r.Format(p.feel[Mode][r.id]);
 }
 void RefreshRow(DataGridViewRow row){
  int i=(int)row.Tag;
  row.Cells[2].Value=Current(i);
  bool changed=Shared?p.damage.percent[i]!=p.prior.percent[i]:p.feel[Mode][(Tune138)i]!=p.initial[Mode][(Tune138)i];
  row.Cells[2].Style.BackColor=changed?Color.FromArgb(253,239,202):Color.FromArgb(230,247,244);
  row.Cells[2].Style.SelectionBackColor=changed?Color.FromArgb(250,226,166):Color.FromArgb(178,227,221);
  row.Cells[6].Value=Shared?DamageOptions81.rows[i].Preview(p.damage.Nail(0),p.damage.percent[i],p.damage):Parameters138.rows[i].hint;
  if(!loading){Info();UpdateCount();}
 }
 void Info(){
  var row=grid.CurrentRow;reset.Enabled=stepDown.Enabled=stepUp.Enabled=row!=null;
  if(row==null){detail.Text=p==null?"打开游戏入口即可读取配置。":"本页没有匹配的参数。";return;}
  int i=(int)row.Tag;
  detail.Text=Shared?DamageOptions81.rows[i].title+"    "+DamageOptions81.rows[i].description+"    ·    预览  "+row.Cells[6].Value:
    Parameters138.rows[i].title+"    "+Parameters138.rows[i].hint;
 }
 void UpdateCount(){
  int n=p==null?0:p.Count;save.Enabled=p!=null;save.Text=n>0?"保存 "+n+" 项更改":"保存更改";
  status.Text=n>0?"有 "+n+" 项尚未保存，其中 "+p.DamageCount+" 项由两个入口共用。":message;
 }
 bool FinishEdit(){
  if(grid.IsCurrentCellInEditMode&&grid.EditingControl!=null&&!TryEntry(grid.CurrentRow,grid.EditingControl.Text,false))return false;
  return grid.EndEdit();
 }
 bool TryEntry(DataGridViewRow row,string input,bool apply){
  int i=(int)row.Tag;
  string value=input.Trim().Replace('。','.').Replace('．','.');
  if(value==Current(i))return true;
  if(Shared){
   int n;if(DamageOptions81.rows[i].Read(value,out n)){if(apply)p.damage.percent[i]=n;return true;}
  }else{
   var r=Parameters138.rows[i];decimal n;
   if(decimal.TryParse(value,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out n)&&n>=(decimal)r.min&&n<=(decimal)r.max&&decimal.Round(n,r.id==Tune138.SwordGapMs?0:4)==n){
    if(apply)p.feel[Mode][r.id]=(float)n;return true;
   }
  }
  status.Text="数值超限或小数位数过多。请输入 "+row.Cells[5].Value+" 之间的数字，按 Esc 可取消。";return false;
 }
 void RefreshAll(){
  loading=true;foreach(DataGridViewRow row in grid.Rows)RefreshRow(row);loading=false;Info();UpdateCount();
 }
 void Step(int sign){
  if(!FinishEdit()||grid.CurrentRow==null)return;
  int i=(int)grid.CurrentRow.Tag;
  if(Shared){
   var r=DamageOptions81.rows[i];int step=r.unit=="格"?r.places/100:r.places;
   p.damage.percent[i]=Math.Min(r.max,Math.Max(r.min,p.damage.percent[i]+sign*step));
  }else{
   var r=Parameters138.rows[i];float step=r.id==Tune138.SwordGapMs?5:.05f;
   p.feel[Mode][r.id]=Math.Min(r.max,Math.Max(r.min,(float)Math.Round(p.feel[Mode][r.id]+sign*step,4)));
  }
  RefreshAll();
 }
 void Defaults(bool page){
  if(!FinishEdit()||grid.CurrentRow==null)return;
  if(page&&MessageBox.Show(this,"恢复当前列表中 "+grid.Rows.Count+" 项的默认值？"+(Shared&&query.Text.Trim()==""?"同时恢复增伤规则。":"")+"\n保存后生效。",Text,MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
  foreach(DataGridViewRow row in grid.Rows){
   if(!page&&row!=grid.CurrentRow)continue;
   int i=(int)row.Tag;
   if(Shared)p.damage.percent[i]=DamageOptions81.rows[i].initial;
   else p.feel[Mode][(Tune138)i]=Parameters138.rows[i].Default(Mode==1);
  }
  if(page&&Shared&&query.Text.Trim()=="")stack.SelectedIndex=new DamageOptions81().stacking;
  RefreshAll();
 }
 [STAThread] static int Main(string[] args){
  string root=AppDomain.CurrentDomain.BaseDirectory;
  if(args.Length==1&&args[0]=="--check"){try{new Profile(root);return 0;}catch{return 2;}}
  Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
  Application.Run(new Editor(root));return 0;
 }
}
}
