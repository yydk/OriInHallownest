using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;

// Local-only reconstruction for the supported PC data. The offsets and hashes
// describe the same four AnimationClip objects as the full extraction tool.
// Do not ship any sampled transforms: this reader only consumes local files.
internal static class Backwards {
 const int Nodes=145, Stride=10, FrameBytes=Nodes*Stride*4;
 const string RigHash="354291a4ee3bf36a85fe8c60d6457b7759c4d53d01db4a4b9b4be4223eef9ced";
 internal const string Hash="b4909bd6436b1ddfa50e80c1577948bc649c99f01858d8651ee7441d0aad0eed";
 internal const int Size=359750;
 static void Check(bool ok,string source){
  if(!ok)throw new InvalidDataException("后撤冲刺动作校验失败，请核对本机游戏版本和文件完整性。 "+source);
 }
 static bool Matches(Stream data,string expected){
  using(var sha=SHA256.Create())
   return String.Equals(BitConverter.ToString(sha.ComputeHash(data)).Replace("-",""),expected,StringComparison.OrdinalIgnoreCase);
 }
 static string Text(BinaryReader r){
  int n=r.ReadInt32();Check(n>0&&n<=256,"名称");
  return new UTF8Encoding(false,true).GetString(r.ReadBytes(n));
 }
 static uint PathId(string path){
  uint crc=0xffffffffu;
  foreach(byte b in Encoding.UTF8.GetBytes(path)){
   crc^=b;
   for(int i=0;i<8;i++)crc=(crc>>1)^((crc&1)==0?0u:0xedb88320u);
  }
  return ~crc;
 }
 // The 11 nodes not animated in these clips have their rig defaults in the
 // existing forward dash. Use that local pose so even signed zeros survive.
 static float[] Skeleton(string path,Dictionary<uint,int> index){
  using(var r=new BinaryReader(File.OpenRead(path))){
   var stream=r.BaseStream;
   Check(stream.Length==73349017&&Matches(stream,RigHash),"ori.bin");stream.Position=0;
   Check(Text(r)=="OriMotion1"&&r.ReadInt32()==Nodes,"OriMotion1");
   string[] names=new string[Nodes];
   for(int i=0;i<Nodes;i++){
    string n=Text(r);int p=r.ReadInt32();
    Check(i==0?p==-1:p>=0&&p<i,"骨架层级");
    names[i]=i==0?"":p==0?n:names[p]+"/"+n;
    index.Add(PathId(names[i]),i);
   }
   for(int i=0;i<8;i++)stream.Seek(r.ReadInt32(),SeekOrigin.Current);
   int total=r.ReadInt32();
   for(int i=0;i<total;i++){
    string name=Text(r);int frames=r.ReadInt32();
    r.ReadSingle();r.ReadSingle();
    if(name=="DashForwardStart"){
     float[] rest=new float[Nodes*Stride];
     for(int j=0;j<rest.Length;j++)rest[j]=r.ReadSingle();
     return rest;
    }
    stream.Seek((long)frames*FrameBytes,SeekOrigin.Current);
   }
   throw new InvalidDataException("ori.bin 缺少冲刺骨架");
  }
 }
 struct Key {
  internal double time,a,b,c,d;
  internal double Sample(double t){
   double dt=t-time;return dt>0?((a*dt+b)*dt+c)*dt+d:d;
  }
 }
 struct Track {
  internal int dst,src,count;
 }
 static int I(byte[] b,int pos){return BitConverter.ToInt32(b,pos);}
 static float F(byte[] b,int pos){return BitConverter.ToSingle(b,pos);}
 static void Clip(BinaryWriter output,string path,int offset,int length,string hash,
                  string expectedName,Dictionary<uint,int> index,float[] rest){
  byte[] data;
  using(var r=new BinaryReader(File.OpenRead(path))){
   r.BaseStream.Position=offset;data=r.ReadBytes(length);
  }
  string source=Path.GetFileName(path)+" / "+expectedName;
  // Only decode verified slices. All data-driven lengths below are bounded
  // by the specific AnimationClip version, not by arbitrary user input.
  using(var ms=new MemoryStream(data))Check(data.Length==length&&Matches(ms,hash),source);
  int nameLength=I(data,0),start=(nameLength+7)&~3;
  string name=Encoding.UTF8.GetString(data,4,nameLength);
  Check(name=="ori"+expectedName&&F(data,start+32)==60,source);
  int pos=start+1328,limit=pos+4+4*I(data,pos);pos+=4;
  int sn=I(data,limit),frames=I(data,limit+4),dense=I(data,limit+12),full=I(data,limit+16);
  double rate=F(data,limit+20),begin=F(data,limit+24);
  Check(rate==60&&dense+full==I(data,limit+8)&&I(data,limit+28)==dense*frames,source);
  var keys=new List<Key>[sn];
  for(int i=0;i<sn;i++)keys[i]=new List<Key>();
  while(pos<limit){
   double time=F(data,pos);int n=I(data,pos+4);pos+=8;
   for(int j=0;j<n;j++,pos+=20){
    if(time>=-1e-5&&!Double.IsInfinity(time))
     keys[I(data,pos)].Add(new Key{time=time,a=F(data,pos+4),b=F(data,pos+8),c=F(data,pos+12),d=F(data,pos+16)});
   }
  }
  Check(pos==limit,source);
  int halfBase=limit+32,fullBase=((halfBase+2*dense*frames+3)&~3)+4;
  Check(I(data,fullBase-4)==full*frames,source);
  int constBase=fullBase+4*full*frames+4,constants=I(data,constBase-4);
  var values=new double[sn+dense+full+constants];
  for(int j=0;j<constants;j++)values[sn+dense+full+j]=F(data,constBase+4*j);
  pos=constBase+4*constants;
  double from=F(data,pos),duration=F(data,pos+4)-from;
  int steps=(int)Math.Ceiling(Math.Round(duration*60,3));
  Check(steps>0&&steps<24,source);
  pos+=24;
  foreach(int stride in new[]{4,8,4})pos+=4+stride*I(data,pos);
  pos+=12;
  int bindings=I(data,pos),at=0;pos+=4;
  var tracks=new List<Track>();
  for(int j=0;j<bindings;j++,pos+=28){
   int attr=I(data,pos+4),type=I(data,pos+20);
   if(type==95){at++;continue;} // animator pivot, not a Transform
   int node;
   Check(index.TryGetValue(BitConverter.ToUInt32(data,pos),out node)&&type==4&&attr>=1&&attr<=3,source);
   int cnt=attr==2?4:3;
   tracks.Add(new Track{dst=node*Stride+(attr==1?0:attr==2?3:7),src=at,count=cnt});at+=cnt;
  }
  Check(tracks.Count==402&&at==values.Length,source);
  output.Write(expectedName.Length);output.Write(Encoding.ASCII.GetBytes(expectedName));
  output.Write(steps+1);output.Write((float)duration);output.Write(60f);
  float[] frame=(float[])rest.Clone();
  for(int step=0;step<=steps;step++){
   double t=from+Math.Min(step/60.0,duration);
   for(int j=0;j<sn;j++){
    var ks=keys[j];int k=0;
    while(k+1<ks.Count&&ks[k+1].time<=t+1e-6)k++;
    values[j]=k+1==ks.Count?ks[k].d:ks[k].Sample(t);
   }
   double sample=Math.Min(frames-1,Math.Max(0,(t-begin)*rate));
   int p=(int)sample,q=Math.Min(frames-1,p+1);
   double w=sample-p;
   int l=halfBase+p*dense*2,h=halfBase+q*dense*2;
   for(int j=0;j<dense;j++)
    values[sn+j]=((1-w)*BitConverter.ToUInt16(data,l+2*j)+w*BitConverter.ToUInt16(data,h+2*j))/32767.5-1;
   for(int j=0;j<full;j++)
    values[sn+dense+j]=(1-w)*F(data,fullBase+4*(p*full+j))+w*F(data,fullBase+4*(q*full+j));
   foreach(var tr in tracks){
    int s=tr.src;
    if(tr.count==4){
     if(w>0&&s>=sn&&s+4<=sn+dense){
      int a=l+(s-sn)*2,b=h+(s-sn)*2;double dot=0;
      for(int j=0;j<8;j+=2)dot+=(BitConverter.ToUInt16(data,a+j)-32767.5)*(BitConverter.ToUInt16(data,b+j)-32767.5);
      if(dot<0)for(int j=0;j<4;j++)
       values[s+j]=(1-w)*(BitConverter.ToUInt16(data,a+2*j)/32767.5-1)-w*(BitConverter.ToUInt16(data,b+2*j)/32767.5-1);
     }
     double sq=0;for(int j=0;j<4;j++)sq+=values[s+j]*values[s+j];
     Check(sq>1e-12&&!Double.IsInfinity(sq),source);
     double inv=1/Math.Sqrt(sq);
     for(int j=0;j<4;j++)frame[tr.dst+j]=(float)(values[s+j]*inv);
    }else for(int j=0;j<3;j++)frame[tr.dst+j]=(float)values[s+j];
   }
   foreach(float v in frame)output.Write(v);
  }
 }
 internal static byte[] Read(string dataDirectory,string oriBinPath){
  var index=new Dictionary<uint,int>();
  float[] rig=Skeleton(oriBinPath,index);
  string shared=Path.Combine(dataDirectory,"sharedassets1.assets");
  string resources=Path.Combine(dataDirectory,"resources.assets");
  using(var ms=new MemoryStream(Size))
  using(var output=new BinaryWriter(ms)){
   output.Write(0x34343144);output.Write(Nodes);output.Write(4);
   // Unity serialized AnimationClip IDs 3031, 4258, 3943, 4689.
   Clip(output,shared,249314920,52276,"d444d01d3ec479f4369c9f424f56f081dc287c0d75031992cfc9f1f1138a4884","DashBackwardsStart",index,rig);
   Clip(output,resources,39152600,43392,"469198c724159a49c2cda0e2c27d29d4323584327ca03b4818712506959f03ed","DashBackwardsEnd",index,rig);
   Clip(output,shared,441941416,49448,"85eb9be850a8a3dac2f101ef4d7ae66180a175ba1f14995cfa3f53f6231731ac","AirDashBackwardsStart",index,rig);
   Clip(output,shared,581119912,53032,"3de0ccbba45bbf59ace909a8c7be2ef9ccb67a84b0a99ca30a434ddb4e0c6796","AirDashBackwardsEnd",index,rig);
   output.Flush();ms.Position=0;
   Check(ms.Length==Size&&Matches(ms,Hash),"run144.bin");
   return ms.ToArray();
  }
 }
}
