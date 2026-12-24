// D3D11 bridge for the supplied sword and hammer materials. No HLSL substitutes.
// A deferred context records isolated draws. Only Unity's render event touches
// the game's immediate context, with D3D11 state restoration requested.
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <d3d11.h>
#include <stdint.h>
#include <math.h>
#include <string.h>
#ifdef OFFSCREEN_TEST
#include <stdio.h>
#endif
#define API extern "C" __declspec(dllexport)
#define TRY(x) do { if(FAILED(x))return -__LINE__; }while(0)
#define CHECK(x) do{if(!(x))return -__LINE__;}while(0)
namespace {
typedef unsigned char byte_t;
template<class T> void drop(T*&p){if(p){p->Release();p=nullptr;}}
struct Reader {
 const byte_t *p;size_t remaining;
 const byte_t* take(size_t n){if(n>remaining)return nullptr;auto ptr=p;p+=n;remaining-=n;return ptr;}
 bool get(void*o,size_t n){auto ptr=take(n);if(!ptr)return false;memcpy(o,ptr,n);return true;}
 unsigned num(){unsigned n=0;get(&n,4);return n;}
};
struct V {float x,y,z,w;};
struct XY {float x,y;};
struct Particle {
 float position[3],normal[3],binormal[3],tangent[3];
 V color;
 float life,initial,width,initialWidth,distance;
};
static float saturate(float f){return f<0?0:f>1?1:f;}
static float lerp(float x,float y,float t){return x+(y-x)*t;}
const unsigned COUNT=256,MAX_SPARKS=16384;
struct Hit{float root,age,x,y,scale,sign,seed,floor,wall,opacity,angle,speed,gravity;};
struct Input{float clock,count;Hit hits[72];float weapon,fade;XY pos[564];XY history[24][25];float actor,leaf,pose[76][12];};
struct Vertex{float x,y,u,v;uint32_t color;};
struct Trail{
 float start,duration,inner,lifetime,interval,size,dual,end;
 XY a[49],b[49];float width[129],alpha[129];
};
struct Pass{
 UINT vs,ps;unsigned char buffers[12],textures[24],sample[16];
};
struct Range{unsigned first,count;};
struct Draw{
 unsigned root,id,structured,blend;
 int clock;unsigned passes;
 float globals[192];V mat[128];
 Pass pass[2];Trail trail;
 float delay;unsigned variants,frames,size;
 Range ranges[512];Vertex* billboards;
 unsigned meshCount;V* profile;
};
static_assert(sizeof(Particle)==84&&sizeof(Trail)==1848&&sizeof(Vertex)==20&&sizeof(Input)==16728&&sizeof(Pass)==60,"binary layout");
static XY readPath(const XY *p,float u){
 float v=saturate(u)*48;int i=v>=48?47:int(v);
 return {lerp(p[i].x,p[i+1].x,v-i),lerp(p[i].y,p[i+1].y,v-i)};
}
static float value(const float* p,float u){
 float v=saturate(u)*128;int i=v>=128?127:int(v);return lerp(p[i],p[i+1],v-i);
}
// Head-relative game positions, sampled at 75 Hz by the fixed-step bridge.
// Rebuild normals from adjacent samples, including turns caused by wind.
static XY pointAt(const XY *track,float seconds){
 float v=saturate(seconds*(75.f/24))*24;int i=v>=24?23:int(v);
 return {lerp(track[i].x,track[i+1].x,v-i),lerp(track[i].y,track[i+1].y,v-i)};
}
static XY sideAt(const XY *track,float seconds){
 auto a=pointAt(track,seconds+.008f),b=pointAt(track,seconds-.008f);
 float x=a.y-b.y,y=b.x-a.x,inv=1.f/fmaxf(.0001f,sqrtf(x*x+y*y));
 return {x*inv,y*inv};
}
static int bombTrail(Particle* out,const Draw& draw,const Hit& h,const XY* path){
 const Trail& l=draw.trail;
 float span=fminf(l.lifetime,.32f),age=fminf(span,h.speed);
 if(!path||age<=.0001f)return 0;
 int steps=int(ceilf(age/l.interval));if(steps<2)steps=2;if(steps>=int(COUNT))steps=COUNT-1;
 float d=0;
 for(int j=0;j<=steps;j++){
   float ago=age*(1.f-float(j)/steps),u=ago/span;
   auto p=pointAt(path,ago),n=sideAt(path,ago);
   Particle& e=out[j];
   e.position[0]=p.x;e.position[1]=p.y;e.binormal[0]=n.x;e.binormal[1]=n.y;
   e.initial=l.lifetime;e.life=e.initial*(1-u);
   e.initialWidth=l.size*h.scale;e.width=e.initialWidth*value(l.width,u)*(1-.65f*u);
   e.color={1,1,1,value(l.alpha,u)*h.opacity*saturate((1-u)*5)};
   if(j){float x=p.x-out[j-1].position[0],y=p.y-out[j-1].position[1];d+=sqrtf(x*x+y*y);}
   e.distance=d;
 }
 return d>.002f?steps+1:0;
}
// Emit chronological MoonTrailParticle records. For two targets the connecting
// line gives width and binormal; for one path use the 2D tangent normal.
static int makeTrail(Particle* p,const Draw& draw,const Hit& h){
 const Trail& l=draw.trail;
 float age=h.age-l.start;
 if(age<=0||age>l.duration+l.end*l.lifetime)return 0;
 float stop=fminf(l.duration,age);
 if(draw.id==161){
  for(int i=1;i<=48;i++)if(l.a[i].y*h.scale<h.floor-.35f){
   stop=fminf(stop,l.duration*(i-1)/48.f);break;
  }
 }
 if(stop<.00001f)return 0;
 int steps=int(ceilf(stop/l.interval));if(steps>=int(COUNT))steps=COUNT-1;
 float distance=0,area=0;bool live=false;
 for(int i=0;i<=steps;i++){
  float t=fminf(i*l.interval,stop),r=t/l.duration;
  XY a=readPath(l.a,r),b=readPath(l.b,t/l.inner);
  float u=saturate((age-t)/l.lifetime);
  float alpha=value(l.alpha,u)*h.opacity;
  XY m=a;float dx,dy,width;
  if(l.dual>0){
   m={(a.x+b.x)*.5f,(a.y+b.y)*.5f};
   dx=a.x-b.x;dy=a.y-b.y;width=sqrtf(dx*dx+dy*dy);
  }else{
   XY before=readPath(l.a,r-.006f),after=readPath(l.a,r+.006f);
   dx=before.y-after.y;dy=after.x-before.x;width=l.size;
  }
  float inv=1/fmaxf(1.e-5f,sqrtf(dx*dx+dy*dy));
  dx*=inv;dy*=inv;
  if(h.floor>-100&&draw.id!=161){
   alpha*=saturate((m.y*h.scale-h.floor+.72f)*1.5f);
  }
  alpha*=saturate((h.wall-fmaxf(m.x,a.x)*h.scale+.42f)*2.7f);
  if(draw.root==3506){
   // The authored path starts behind the feet below the terrain cut.
   // Ease its rear edge into view instead of exposing the square end cap.
   float opening=saturate((r-.205f)/.21f);
   alpha*=opening*opening*(3-2*opening);
   width*=.36f+.64f*opening;
  }
  if(alpha>.001f)live=true;
  Particle &e=p[i];
  e.position[0]=m.x*h.scale*((draw.root==4107||draw.root==6231||draw.root==2413||draw.root==2345)?h.sign:1.f);e.position[1]=m.y*h.scale;
  e.binormal[0]=dx;e.binormal[1]=dy;
  e.color={1,1,1,alpha};e.life=l.lifetime*(1-u);e.initial=l.lifetime;
  e.initialWidth=width*h.scale;e.width=e.initialWidth*value(l.width,u);
  if(i){float x=e.position[0]-p[i-1].position[0],y=e.position[1]-p[i-1].position[1];distance+=sqrtf(x*x+y*y);area+=x*dy-y*dx;}
  e.distance=distance;
 }
 // The source fragment shaders solve an inverse bilinear map and depend on
 // winding. Keep the authored U direction even for counter-clockwise sweeps.
 if(area<0)for(int i=0;i<(steps+1)/2;i++){Particle q=p[i];p[i]=p[steps-i];p[steps-i]=q;}
 return live&&distance>.00001f?steps+1:0;
}
struct Surface{
 ID3D11Texture2D *tex;
 ID3D11RenderTargetView *rt;
 ID3D11ShaderResourceView *srv;
 UINT w,h;
 int setup(ID3D11Device*d,UINT x,UINT y){
  w=x;h=y;
  D3D11_TEXTURE2D_DESC t={};t.Width=x;t.Height=y;t.MipLevels=t.ArraySize=t.SampleDesc.Count=1;
  t.Format=DXGI_FORMAT_R16G16B16A16_FLOAT;t.BindFlags=D3D11_BIND_RENDER_TARGET|D3D11_BIND_SHADER_RESOURCE;
  TRY(d->CreateTexture2D(&t,nullptr,&tex));
  TRY(d->CreateRenderTargetView(tex,nullptr,&rt));TRY(d->CreateShaderResourceView(tex,nullptr,&srv));return 0;
 }
 void clear(){drop(srv);drop(rt);drop(tex);}
};
struct Engine {
 ID3D11Device*d;
 ID3D11DeviceContext *ctx;
 ID3D11RenderTargetView *out;
 ID3D11VertexShader*vs[768]; ID3D11PixelShader*ps[768];
 ID3D11InputLayout*layout;
 ID3D11Buffer*vertices,*model,*fog;
 Draw draws[704+38];UINT drawCount;Vertex sprites[MAX_SPARKS];
 ID3D11SamplerState*samplers[2];
 ID3D11RasterizerState*raster;
 ID3D11BlendState*normal,*emit,*plus,*addRGB,*arrowAlpha,*modulate,*premul;
 ID3D11Buffer*globals,*camera,*matrices,*mat,*post,*particles,*indices;
 ID3D11ShaderResourceView*particleView,*images[256];
 ID3D11Buffer*chBuffer[3];
 ID3D11ShaderResourceView*chView[3],*lifeTable;
 unsigned w,h;
 Surface base,mask,glow[4],pyramid[7],tmp[7],merged;

 float gain,remap,divider,rtScale,ceiling,clipBottom,clipLeft,clipRight;
 #include "Actor62.inl"
 #include "Ritual92.inl"
 void cleanup(){
   ready93=ready92=false;
   dropActor();
   for(auto &j:draws)if(j.billboards){HeapFree(GetProcessHeap(),0,j.billboards);j.billboards=nullptr;}
   for(auto &j:draws)if(j.profile){HeapFree(GetProcessHeap(),0,j.profile);j.profile=nullptr;}
   drop(ctx);drop(out);drop(vertices);drop(model);drop(fog);drop(layout);drop(raster);drop(normal);drop(addRGB);drop(arrowAlpha);drop(modulate);drop(premul);drop(emit);drop(plus);
   for(auto &s:vs)drop(s);for(auto &s:ps)drop(s);
   for(auto &i:images)drop(i);for(auto &s:samplers)drop(s);
   drop(globals);drop(camera);drop(matrices);drop(mat);drop(post);drop(particleView);drop(particles);drop(indices);
   for(auto &v:chView)drop(v);for(auto &b:chBuffer)drop(b);drop(lifeTable);
   base.clear();mask.clear();merged.clear();
   for(auto &g:glow)g.clear();for(auto &p:pyramid)p.clear();for(auto &t:tmp)t.clear();drop(d);
 }
 int createBuffer(ID3D11Buffer**b,unsigned bytes,UINT flags=0,const void* data=nullptr){
   D3D11_BUFFER_DESC desc={};desc.ByteWidth=bytes;desc.Usage=data?D3D11_USAGE_IMMUTABLE:D3D11_USAGE_DEFAULT;
   if(flags==D3D11_BIND_SHADER_RESOURCE||flags==D3D11_BIND_VERTEX_BUFFER){desc.Usage=D3D11_USAGE_DYNAMIC;desc.CPUAccessFlags=D3D11_CPU_ACCESS_WRITE;}
   desc.BindFlags=flags?flags:UINT(D3D11_BIND_CONSTANT_BUFFER);
   if(flags==D3D11_BIND_SHADER_RESOURCE){desc.MiscFlags=D3D11_RESOURCE_MISC_BUFFER_STRUCTURED;desc.StructureByteStride=sizeof(Particle);}
   D3D11_SUBRESOURCE_DATA src={data,0,0};TRY(d->CreateBuffer(&desc,data?&src:nullptr,b));return 0;
 }
 int image(Reader&r,unsigned n){
   UINT x=1,y=1,levels=1,fmt=0;uint32_t white=0xffffffff;
   D3D11_SUBRESOURCE_DATA sub[16]={{&white,4,0}};
   if(n==253)white=0xff000000;else if(n>0){
     x=r.num();y=r.num();levels=r.num();fmt=r.num();auto len=r.num();
     CHECK(x>0&&x<=8192&&y>0&&y<=8192&&levels&&levels<=14&&(fmt==4||fmt==10||fmt==12||fmt==25));
     auto start=r.p;
     for(UINT i=0;i<levels;i++){
       UINT pitch=(((x>>i)+3)/4);if(!pitch)pitch=1;pitch*=fmt==10?8:16;
       UINT lines=((y>>i)+3)/4;if(!lines)lines=1;
       if(fmt==4){pitch=4*((x>>i)?(x>>i):1);lines=(y>>i)?(y>>i):1;}
       auto p=r.take(lines*pitch);CHECK(p);sub[i]={p,pitch,0};
     }
     CHECK(size_t(r.p-start)==len);
   }
   D3D11_TEXTURE2D_DESC t={};t.Width=x;t.Height=y;t.ArraySize=t.SampleDesc.Count=1;t.MipLevels=levels;
   t.Format=(!fmt||fmt==4)?DXGI_FORMAT_R8G8B8A8_UNORM:fmt==10?DXGI_FORMAT_BC1_UNORM:fmt==12?DXGI_FORMAT_BC3_UNORM:DXGI_FORMAT_BC7_UNORM;
   t.Usage=D3D11_USAGE_IMMUTABLE;t.BindFlags=D3D11_BIND_SHADER_RESOURCE;
   ID3D11Texture2D *tex=nullptr;TRY(d->CreateTexture2D(&t,sub,&tex));
   auto hr=d->CreateShaderResourceView(tex,nullptr,&images[n]);drop(tex);TRY(hr);return 0;
 }
 int setup(ID3D11Resource*target,const byte_t*bytes,int len){
   CHECK(target&&bytes&&len>100&&memcmp(bytes,"Moon4502",8)==0);
   Reader r{bytes+8,size_t(len-8)};
   target->GetDevice(&d);CHECK(d&&d->GetFeatureLevel()>=D3D_FEATURE_LEVEL_11_0);
   D3D11_RESOURCE_DIMENSION dim;target->GetType(&dim);CHECK(dim==D3D11_RESOURCE_DIMENSION_TEXTURE2D);
   D3D11_TEXTURE2D_DESC rd={};static_cast<ID3D11Texture2D*>(target)->GetDesc(&rd);
   w=rd.Width;h=rd.Height;
   CHECK(w>=320&&h>=256&&w<=1408&&h<=1024&&rd.SampleDesc.Count==1);
   D3D11_RENDER_TARGET_VIEW_DESC outdesc={};outdesc.ViewDimension=D3D11_RTV_DIMENSION_TEXTURE2D;outdesc.Format=DXGI_FORMAT_R16G16B16A16_FLOAT;
   TRY(d->CreateRenderTargetView(target,&outdesc,&out));TRY(d->CreateDeferredContext(0,&ctx));
   CHECK(r.get(&gain,4)&&r.get(&remap,4)&&r.get(&divider,4)&&r.get(&rtScale,4)&&r.get(&ceiling,4));
   CHECK(rtScale>0&&rtScale<=1);
   UINT programs=r.num(),imagesN=r.num();drawCount=r.num();
   CHECK(programs>=6&&programs<=768&&imagesN<=252&&drawCount<=704);
   basePrograms103=programs;baseImages103=imagesN;
   for(UINT ix=0;ix<programs;ix++){
    UINT kind=r.num(),len0=r.num();auto b=r.take(len0);CHECK(b&&len0>32&&kind<4);
    if(kind==1){TRY(d->CreatePixelShader(b,len0,nullptr,&ps[ix]));continue;}
    TRY(d->CreateVertexShader(b,len0,nullptr,&vs[ix]));
    if(kind==3&&!actorLayout){
     D3D11_INPUT_ELEMENT_DESC sig[]={
      {"POSITION",0,DXGI_FORMAT_R32G32B32_FLOAT,0,0,D3D11_INPUT_PER_VERTEX_DATA,0},
      {"TEXCOORD",0,DXGI_FORMAT_R32G32_FLOAT,0,24,D3D11_INPUT_PER_VERTEX_DATA,0},
      {"NORMAL",0,DXGI_FORMAT_R32G32B32_FLOAT,0,12,D3D11_INPUT_PER_VERTEX_DATA,0}};
     TRY(d->CreateInputLayout(sig,3,b,len0,&actorLayout));
    }
    if(kind==2&&!layout){
     D3D11_INPUT_ELEMENT_DESC signature[]={
      {"POSITION",0,DXGI_FORMAT_R32G32_FLOAT,0,0,D3D11_INPUT_PER_VERTEX_DATA,0},
      {"TEXCOORD",0,DXGI_FORMAT_R32G32_FLOAT,0,8,D3D11_INPUT_PER_VERTEX_DATA,0},
      {"COLOR",0,DXGI_FORMAT_R8G8B8A8_UNORM,0,16,D3D11_INPUT_PER_VERTEX_DATA,0}};
     TRY(d->CreateInputLayout(signature,3,b,len0,&layout));
    }
   }
   CHECK(layout);
   for(UINT j=0;j<=imagesN;j++){int rv=image(r,j);if(rv)return rv;}
   CHECK(!image(r,253));
   byte_t blend[704];CHECK(r.get(blend,drawCount));
   for(UINT j=0;j<drawCount;j++){
    Draw &x=draws[j];
    x.blend=blend[j];CHECK(x.blend<=6);x.root=r.num();x.id=r.num();x.structured=r.num();
    CHECK(r.get(&x.clock,4));x.passes=r.num();
    CHECK(x.structured<=7&&x.clock<192&&x.passes>=1&&x.passes<=2);
    CHECK(r.get(x.globals,sizeof x.globals)&&r.get(x.mat,sizeof x.mat)&&r.get(x.pass,x.passes*sizeof(Pass)));
    for(UINT q=0;q<x.passes;q++){
     auto& p=x.pass[q];
     CHECK(p.vs<programs&&p.ps<programs&&vs[p.vs]&&ps[p.ps]);
     for(auto i:p.buffers)CHECK(i<6||i==255);
     for(auto i:p.sample)CHECK(i<2);
    }
    if(x.structured==7){CHECK(!loadActor(r,x));continue;}
    if(x.structured==1){
     CHECK(r.get(&x.trail,sizeof(Trail)));
     CHECK(x.trail.interval>.0001f&&x.trail.duration>0&&x.trail.lifetime>0&&x.trail.inner>0);
    }else if(x.structured==6){
     CHECK(x.root==5308&&x.id==830&&!lifeTable);
     CHECK(r.get(&x.trail.size,4)&&r.get(&x.trail.lifetime,4)&&x.trail.lifetime>.001f);
     V keys[129];CHECK(r.get(keys,sizeof keys));
     D3D11_TEXTURE2D_DESC td={};
     td.Width=129;td.Height=td.ArraySize=td.SampleDesc.Count=td.MipLevels=1;
     td.Format=DXGI_FORMAT_R32G32B32A32_FLOAT;td.BindFlags=D3D11_BIND_SHADER_RESOURCE;td.Usage=D3D11_USAGE_IMMUTABLE;
     D3D11_SUBRESOURCE_DATA init={keys,sizeof keys,0};
     ID3D11Texture2D*t0=nullptr;
     TRY(d->CreateTexture2D(&td,&init,&t0));
     HRESULT hr=d->CreateShaderResourceView(t0,nullptr,&lifeTable);drop(t0);TRY(hr);
     for(int b=0;b<3;b++){
       D3D11_BUFFER_DESC bd={};bd.StructureByteStride=b==0?36:b==1?52:32;
       UINT count=b?1:64;bd.ByteWidth=bd.StructureByteStride*count;
       bd.BindFlags=D3D11_BIND_SHADER_RESOURCE;bd.MiscFlags=D3D11_RESOURCE_MISC_BUFFER_STRUCTURED;
       bd.Usage=D3D11_USAGE_DYNAMIC;bd.CPUAccessFlags=D3D11_CPU_ACCESS_WRITE;
       TRY(d->CreateBuffer(&bd,nullptr,&chBuffer[b]));
       D3D11_SHADER_RESOURCE_VIEW_DESC sd={};sd.ViewDimension=D3D11_SRV_DIMENSION_BUFFER;sd.Buffer.NumElements=count;
       TRY(d->CreateShaderResourceView(chBuffer[b],&sd,&chView[b]));
     }
    }else if(x.structured==5){
     unsigned count=r.num();x.meshCount=r.num();
     CHECK(count>0&&count<=564&&x.meshCount>0&&x.meshCount<=MAX_SPARKS&&x.meshCount%3==0);
     x.size=count;
     CHECK(x.root!=6121||(x.id==677&&count==87)||(x.id==117&&count==48));
      XY uv[564];CHECK(r.get(uv,count*sizeof(XY)));
     x.profile=(V*)HeapAlloc(GetProcessHeap(),0,x.meshCount*sizeof(V));CHECK(x.profile);
     for(unsigned j=0;j<x.meshCount;j++){
      uint16_t idx;CHECK(r.get(&idx,2)&&idx<count);
      x.profile[j]={uv[idx].x,uv[idx].y,float(idx),0};
     }
    }else if(x.structured==4){
     CHECK(r.get(&x.delay,4));x.variants=r.num();
     CHECK(r.get(&x.trail.interval,4)&&r.get(x.trail.width,sizeof x.trail.width));
     CHECK(x.variants&&x.variants<=8&&x.trail.interval>.001f&&x.delay>0);
    }else{
     if(x.structured==3){
      x.meshCount=r.num();CHECK(x.meshCount>0&&x.meshCount<=4096&&x.meshCount%3==0);
      x.profile=(V*)HeapAlloc(GetProcessHeap(),0,x.meshCount*sizeof(V));
      CHECK(x.profile&&r.get(x.profile,x.meshCount*sizeof(V)));
     }
     CHECK(r.get(&x.delay,4));x.variants=r.num();x.frames=r.num();x.size=r.num();
     CHECK(x.variants&&x.variants<=4&&x.frames&&x.frames<=120&&x.size<=2000000);
     unsigned cursor=0;
     for(UINT k=0;k<x.variants*x.frames;k++){
       UINT count=r.num();CHECK(count<=MAX_SPARKS&&count%3==0);
       x.ranges[k]={cursor,count};cursor+=count;
     }
     CHECK(cursor==x.size);
     x.billboards=(Vertex*)HeapAlloc(GetProcessHeap(),0,cursor*sizeof(Vertex));
     CHECK(x.billboards&&r.get(x.billboards,cursor*sizeof(Vertex)));
    }
   }
   CHECK(r.remaining==0);
   CHECK(base.setup(d,w,h)==0&&mask.setup(d,w,h)==0);
   const UINT gw=UINT(w*rtScale+.5f),gh=UINT(h*rtScale+.5f);
   for(auto &g:glow)CHECK(g.setup(d,gw,gh)==0);
   CHECK(merged.setup(d,gw,gh)==0);
   for(unsigned i=0;i<7;i++){
      UINT x=gw>>i,y=gh>>i;if(x<2)x=2;if(y<2)y=2;
      CHECK(tmp[i].setup(d,x,y)==0&&pyramid[i].setup(d,x,y)==0);
   }
   CHECK(!createBuffer(&globals,768)&&!createBuffer(&camera,144)&&!createBuffer(&matrices,368)&&!createBuffer(&mat,2048)&&!createBuffer(&post,256));
   CHECK(!createBuffer(&particles,sizeof(Particle)*COUNT,D3D11_BIND_SHADER_RESOURCE));
   D3D11_SHADER_RESOURCE_VIEW_DESC sv={};sv.ViewDimension=D3D11_SRV_DIMENSION_BUFFER;sv.Buffer.NumElements=COUNT;
   TRY(d->CreateShaderResourceView(particles,&sv,&particleView));
   V identity[20]={{1,0,0,0},{0,1,0,0},{0,0,1,0},{0,0,0,1}},neutral[256]={};
   CHECK(!createBuffer(&vertices,MAX_SPARKS*sizeof(Vertex),D3D11_BIND_VERTEX_BUFFER));
   CHECK(!createBuffer(&model,sizeof(identity),0,identity)&&!createBuffer(&fog,sizeof(neutral),0,neutral));
   UINT16 idx[6*COUNT];for(int i=0;i<COUNT;i++){
     const int order[]={0,1,2,2,1,3};for(int k=0;k<6;k++)idx[6*i+k]=4*i+order[k];
   }
   CHECK(!createBuffer(&indices,sizeof idx,D3D11_BIND_INDEX_BUFFER,idx));
   for(int k=0;k<2;k++){
    D3D11_SAMPLER_DESC s={};s.AddressU=s.AddressV=s.AddressW=k?D3D11_TEXTURE_ADDRESS_CLAMP:D3D11_TEXTURE_ADDRESS_WRAP;
    s.Filter=D3D11_FILTER_MIN_MAG_MIP_LINEAR;s.ComparisonFunc=D3D11_COMPARISON_NEVER;s.MaxLOD=D3D11_FLOAT32_MAX;s.MaxAnisotropy=1;
    TRY(d->CreateSamplerState(&s,&samplers[k]));
   }
   D3D11_RASTERIZER_DESC rs={};rs.FillMode=D3D11_FILL_SOLID;rs.CullMode=D3D11_CULL_NONE;rs.DepthClipEnable=TRUE;rs.ScissorEnable=TRUE;
   TRY(d->CreateRasterizerState(&rs,&raster));
   D3D11_BLEND_DESC bs={};auto &a=bs.RenderTarget[0];
   a.BlendEnable=TRUE;a.SrcBlend=D3D11_BLEND_SRC_ALPHA;a.DestBlend=D3D11_BLEND_INV_SRC_ALPHA;a.BlendOp=a.BlendOpAlpha=D3D11_BLEND_OP_ADD;
   a.SrcBlendAlpha=D3D11_BLEND_ONE;a.DestBlendAlpha=D3D11_BLEND_INV_SRC_ALPHA;a.RenderTargetWriteMask=15;
   bs.IndependentBlendEnable=TRUE;auto& b=bs.RenderTarget[1];b=a;
   b.SrcBlend=D3D11_BLEND_ONE;b.DestBlend=D3D11_BLEND_INV_SRC_COLOR;b.BlendOpAlpha=D3D11_BLEND_OP_MAX;b.DestBlendAlpha=D3D11_BLEND_ONE;b.RenderTargetWriteMask=9;
   TRY(d->CreateBlendState(&bs,&normal));
   // ShaderLab color masks are ARGB bits (1,2,4,8), D3D11 uses RGBA.
   b.RenderTargetWriteMask=11;
   TRY(d->CreateBlendState(&bs,&arrowAlpha));
   a.SrcBlend=D3D11_BLEND_DEST_COLOR;a.DestBlend=D3D11_BLEND_SRC_COLOR;
   TRY(d->CreateBlendState(&bs,&modulate));
   a.SrcBlend=D3D11_BLEND_SRC_ALPHA;a.DestBlend=D3D11_BLEND_INV_SRC_ALPHA;b.RenderTargetWriteMask=9;
   a.SrcBlend=D3D11_BLEND_ONE;
   TRY(d->CreateBlendState(&bs,&premul));
   a.SrcBlend=D3D11_BLEND_SRC_ALPHA;a.DestBlend=D3D11_BLEND_ONE;
   a.RenderTargetWriteMask=7;b.RenderTargetWriteMask=8;
   TRY(d->CreateBlendState(&bs,&addRGB));
   a.RenderTargetWriteMask=15;bs.IndependentBlendEnable=FALSE;a.DestBlend=D3D11_BLEND_ONE;
   TRY(d->CreateBlendState(&bs,&emit));a.SrcBlend=D3D11_BLEND_ONE;a.RenderTargetWriteMask=7;
   TRY(d->CreateBlendState(&bs,&plus));return 0;
 }

 void target(UINT x,UINT y,ID3D11RenderTargetView**rt,UINT n,ID3D11BlendState *b){
   D3D11_VIEWPORT vp={0,0,float(x),float(y),0,1};
   D3D11_RECT rect={LONG(x*clipLeft),0,LONG(ceilf(x*clipRight)),LONG(ceilf(y*clipBottom))};
   ctx->RSSetScissorRects(1,&rect);
   ctx->RSSetViewports(1,&vp);ctx->OMSetRenderTargets(n,rt,nullptr);ctx->OMSetBlendState(b,nullptr,0xffffffff);
 }
 void fullscreen(int shader,ID3D11ShaderResourceView**inputs,UINT count,ID3D11RenderTargetView*r,UINT x,UINT y,V params={},bool additive=false){
   target(x,y,&r,1,additive?plus:nullptr);
   V uniform[16]={};uniform[0]=uniform[2]={1,1,0,0};
   uniform[1]=params;uniform[5]={1,ceiling,0,0};uniform[15]={1,1,remap,divider};
   ctx->UpdateSubresource(post,0,nullptr,uniform,0,0);
   ctx->VSSetConstantBuffers(0,1,&post);ctx->PSSetConstantBuffers(0,1,&post);
   ctx->VSSetShader(vs[shader==2?0:1],nullptr,0);ctx->PSSetShader(ps[shader],nullptr,0);
   ctx->PSSetShaderResources(0,count,inputs);ctx->PSSetSamplers(0,1,&samplers[1]);
   ctx->Draw(3,0);
   ID3D11ShaderResourceView*empty[7]={};ctx->PSSetShaderResources(0,count,empty);
 }

 void projection(float x,float y,float sign,float angle=0){
   V vp[23]={};
   float s=2.f/48.f,v=s*w/h;
   float c=cosf(angle),d=sinf(angle);
   vp[17].x=c*sign*s;vp[17].y=d*sign*v;vp[18].x=-d*s;vp[18].y=c*v;vp[19].z=.05f;vp[20]={x*s,y*v,.5f,1};
   ctx->UpdateSubresource(matrices,0,nullptr,vp,0,0);
 }
 void render(Draw& x,UINT count,float clock){
   if(x.clock>=0)x.globals[x.clock]=clock;
   ctx->UpdateSubresource(globals,0,nullptr,x.globals,0,0);
   ctx->UpdateSubresource(mat,0,nullptr,x.mat,0,0);
   if(x.structured==6){
     ID3D11ShaderResourceView*lut[]={lifeTable,images[0],images[0],images[0],chView[0],chView[1],chView[2]};
     ID3D11SamplerState*sm[]={samplers[1],samplers[1],samplers[1],samplers[1]};
     ctx->VSSetSamplers(0,4,sm);
     ctx->IASetInputLayout(nullptr);ctx->VSSetShaderResources(0,7,lut);
   }else if(x.structured==1){
     ctx->IASetInputLayout(nullptr);ctx->VSSetShaderResources(0,1,&particleView);
   }else if(x.structured!=7){
     UINT stride=sizeof(Vertex),offset=0;
     ctx->IASetInputLayout(layout);ctx->IASetVertexBuffers(0,1,&vertices,&stride,&offset);
   }
   for(UINT k=0;k<x.passes;k++){
     const Pass& p=x.pass[k];
     if(x.structured==7){
       if(x.size==1){
         if(!k)continue; // The proxy's base pass has Src=Zero, Dst=One.
         ID3D11RenderTargetView*dst[]={glow[0].rt,glow[1].rt,glow[2].rt,glow[3].rt};
         target(glow[0].w,glow[0].h,dst,4,nullptr);ctx->OMSetRenderTargets(4,dst,lightZ);
       }else{
         target(portraitSize,portraitSize,&portrait,1,normal);ctx->OMSetRenderTargets(1,&portrait,actorZ);
       }
     }else if(!k){ID3D11RenderTargetView*dest[]={base.rt,mask.rt};// Scene-multiply variants depend on the host's opaque color; keep
       // the local light contribution for these when operating offscreen.
       auto mix=x.blend==1?addRGB:x.blend==3?arrowAlpha:x.blend==4?premul:x.blend==5?modulate:normal;
       target(w,h,dest,2,mix);}
     else {ID3D11RenderTargetView*dest[]={glow[0].rt,glow[1].rt,glow[2].rt,glow[3].rt};target(glow[0].w,glow[0].h,dest,4,emit);}
     ctx->VSSetShader(vs[p.vs],nullptr,0);ctx->PSSetShader(ps[p.ps],nullptr,0);
     ID3D11Buffer*table[]={globals,camera,matrices,mat,model,fog},*slots[12]={};
     for(int i=0;i<12;i++)if(p.buffers[i]!=255)slots[i]=table[p.buffers[i]];
     ctx->VSSetConstantBuffers(0,6,slots);ctx->PSSetConstantBuffers(0,6,slots+6);
     ID3D11ShaderResourceView*tex[24]={};ID3D11SamplerState*sample[16];
     for(int i=0;i<24;i++){
       unsigned char ix=p.textures[i];
       tex[i]=ix==254&&k?mask.srv:images[ix];
     }
     for(int i=0;i<16;i++)sample[i]=samplers[p.sample[i]];
     ctx->PSSetShaderResources(0,24,tex);ctx->PSSetSamplers(0,16,sample);
     if(x.structured==7)ctx->DrawIndexed(count,0,0);else if(x.structured==1||x.structured==6)ctx->DrawIndexed(6*(count-1),0,0);else ctx->Draw(count,0);
     if(k){ID3D11ShaderResourceView*empty[24]={};ctx->PSSetShaderResources(0,24,empty);}
   }
   if(x.structured==6){ID3D11ShaderResourceView*nil[7]={};ctx->VSSetShaderResources(0,7,nil);}
   if(x.structured==1){ID3D11ShaderResourceView*nil=nullptr;ctx->VSSetShaderResources(0,1,&nil);}
 }
 // Instances of both travelling fronts share a vertex upload per material.
 // Offsets are in world units, so a change of facing cannot drag old spikes.
 int flush(Draw& x,UINT n,float clock){
   D3D11_MAPPED_SUBRESOURCE mapped={};TRY(ctx->Map(vertices,0,D3D11_MAP_WRITE_DISCARD,0,&mapped));
   memcpy(mapped.pData,sprites,n*sizeof(Vertex));ctx->Unmap(vertices,0);
   projection(0,0,1);render(x,n,clock);return 0;
 }
 // Live hammer samples use the second position (scale,sign) as the
 // rotation center. Resample around that moving pivot and apply #15193.
 UINT hammerTrace(Draw& x,const Input& f){
   const Hit*last=nullptr;UINT n=0;
   for(int i=0;i<int(f.count);i++){
    const Hit&b=f.hits[i];if(b.root!=3639||b.age>x.delay)continue;
    const Hit*a=last;last=&b;if(!a)continue;
    float ax=a->x-a->scale,ay=a->y-a->sign,bx=b.x-b.scale,by=b.y-b.sign;
    float ra=hypotf(ax,ay),rb=hypotf(bx,by);
    if(ra<.001f||rb<.001f||hypotf(a->scale-b.scale,a->sign-b.sign)>4)continue;
    float start=atan2f(ay,ax),angle=atan2f(ax*by-bx*ay,ax*bx+ay*by);
    if(fabsf(angle)>2.6f)continue;
    int pieces=int(ceilf(hypotf(a->x-b.x,a->y-b.y)*x.variants));
    if(pieces>24)pieces=24;
    Vertex prev[2];
    for(int j=0;pieces>0&&j<=pieces;j++){
     float t=float(j)/pieces,r=lerp(ra,rb,t),cx=lerp(a->scale,b.scale,t),cy=lerp(a->sign,b.sign,t);
     float u=saturate(1-lerp(a->age,b.age,t)/x.delay);
     float width=value(x.trail.width,u),s=sinf(start+angle*t),c=cosf(start+angle*t);
     Vertex edge[2];
     for(int k=0;k<2;k++){
      float d=r+(k-.5f)*width;
      edge[k]={cx+c*d,cy+s*d,u,float(k),0xffffffff};
     }
     if(j){
      sprites[n++]=prev[0];sprites[n++]=prev[1];sprites[n++]=edge[0];
      sprites[n++]=edge[0];sprites[n++]=prev[1];sprites[n++]=edge[1];
     }
     prev[0]=edge[0];prev[1]=edge[1];
    }
   }
   return n;
 }
 // MeshTrail reads the current circular buffer, strip metadata and lifetime LUT
 // from the vertex stage. Input points are ordered oldest first in world space.
 int chakram(Draw&x,const Input&f,bool&any){
   struct Point{float x,y,z,dx,dy,dz,speed,t,distance;};
   Point list[64]={};unsigned count=0;float span=0;
   for(unsigned i=0;i<(unsigned)f.count&&count<64;i++){
     const Hit&a=f.hits[i];if(a.root!=5308||a.age<0||a.age>x.trail.lifetime)continue;
     float dist=0;
     if(count){
       float dx=a.x-list[count-1].x,dy=a.y-list[count-1].y;
       dist=sqrtf(dx*dx+dy*dy);
       if(dist<.012f)continue;
     }
     span+=dist;
     list[count++]={a.x,a.y,0,0,0,0,a.speed,a.age/x.trail.lifetime,span};
   }
   if(count<2)return 0;
   for(unsigned j=0;j<count;j++){
     Point&a=list[j?j-1:0];Point&b=list[j+1<count?j+1:j];
     float dx=b.x-a.x,dy=b.y-a.y;
     float mag=fmaxf(.0001f,sqrtf(dx*dx+dy*dy));
     list[j].dx=-dy/mag;list[j].dy=dx/mag;
   }
   uint32_t uv[13]={},state[8]={};state[7]=count-1;
   const void*src[]={list,uv,state};
   for(int b=0;b<3;b++){
      D3D11_MAPPED_SUBRESOURCE tmpMap={};
      TRY(ctx->Map(chBuffer[b],0,D3D11_MAP_WRITE_DISCARD,0,&tmpMap));
      memcpy(tmpMap.pData,src[b],b==0?sizeof(list):b==1?sizeof(uv):sizeof(state));
      ctx->Unmap(chBuffer[b],0);
   }
   x.mat[29]={x.trail.size,64,1,float(count-1)};
   x.mat[30]={0,fmaxf(.01f,span),60,0};
   float original=x.mat[25].w;
   // The narrow strip composites onto a transparent local target.
   x.mat[25].w=original*12;
   projection(0,0,1);render(x,count,f.clock);any=true;
   x.mat[25].w=original;
   return 0;
 }
 int build(const Input&f,ID3D11CommandList**cmd){
   CHECK(f.count>=0&&f.count<=72);
   bool any=false;clipBottom=clipRight=1;clipLeft=0;ctx->ClearState();
   ctx->RSSetState(raster);ctx->IASetPrimitiveTopology(D3D11_PRIMITIVE_TOPOLOGY_TRIANGLELIST);
   ctx->IASetIndexBuffer(indices,DXGI_FORMAT_R16_UINT,0);
   const float blank[4]={};
   ctx->ClearRenderTargetView(base.rt,blank);ctx->ClearRenderTargetView(mask.rt,blank);
   for(auto&g:glow)ctx->ClearRenderTargetView(g.rt,blank);
   V cam[9]={};cam[5]={1,.01f,20,.05f};cam[6]={float(w),float(h),1+1.f/w,1+1.f/h};
   ctx->UpdateSubresource(camera,0,nullptr,cam,0,0);
   if(f.actor&&portrait)for(unsigned j=0;j<drawCount;j++)if(draws[j].structured==7){
     CHECK(!actorDraw(draws[j],f));any=true;
   }
   for(unsigned j=0;j<drawCount;j++){
    auto&x=draws[j];UINT n=0;if(x.structured==7)continue;
    // Dry rooms do not supply a water surface or Ori's glow-unmask target.
    if((x.root==5418&&(x.id==18||x.id==745||x.id==697))||
       (x.root==5636&&(x.id==390||x.id==1255))||
       (x.root==4489&&x.id==1074)||(x.root==3610&&x.id==207))continue;
    // Inactive GameObjects in both projectile prefabs: sharedSingleSnowParticleA,
    // trail (2). The sentry also has a disabled tmpUnoptimizedSettings branch.
    if((x.root==6231&&(x.id==1078||x.id==1307))||
       (x.root==2413&&(x.id==855||x.id==877))||(x.root==6950&&x.id==1516))continue;
    // Disabled glow, mask and sub-prefabs. In particular a full-screen
    // lens from the unused branch stacks three times on close contacts.
    if((x.root==3028&&(x.structured==2||x.id==1113||x.id==1372||x.id==890||x.id==48))||
       (x.root==5762&&(x.id==155||x.id==1173))||
       // 440 is a PointLightMaskModifier, not a world-space sprite.
       (x.root==2345&&(x.id==440||x.id==549||x.id==1313||x.id==1009)))continue;
    // Inactive arrow/tip/sharedSingleSnowParticleA, outside defaultVisuals.
    if(x.root==3475&&x.id==1087)continue;
    if(x.structured==6){CHECK(!chakram(x,f,any));continue;}
    if(x.structured==5){
      if(f.weapon!=float(x.root)||f.fade<=0)continue;
      for(UINT q=0;q<x.meshCount;q++){
       const V& v=x.profile[q];XY p=f.pos[unsigned(v.z)+(x.root==6121&&x.id==117?87:0)];
       sprites[n++]={p.x,p.y,v.x,v.y,0xffffffff};
      }
      float saved=x.mat[25].w;x.mat[25].w=saved*saturate(f.fade);
      int result=flush(x,n,f.clock);x.mat[25].w=saved;CHECK(!result);
      any=true;continue;
    }
    if(x.structured==4){
      n=hammerTrace(x,f);
      if(n){any=true;CHECK(flush(x,n,f.clock)==0);}
      continue;
    }
    for(int k=0;k<int(f.count);k++){
     const Hit &a=f.hits[k];
     if(a.root!=float(x.root)||a.age<0||a.opacity<=0)continue;
     // 3489 / timeline 21240 / ActivateAnimator 22402. spikeHitLarge is a two-frame flash.
     if(x.root==3489&&x.id==1252&&a.age>=2.f/60.f)continue;
#ifdef OFFSCREEN_TEST
      if(a.seed>10000&&a.seed!=10000+x.id)continue;
#endif
     const bool ball=x.root==6231||x.root==2413||x.root==2345;
     const XY *track=ball&&a.seed>=1&&a.seed<=5?f.history[int(a.seed)-1]:nullptr;
     const XY *flight=(x.root==2460||x.root==7515)&&a.seed>=6&&a.seed<=24?f.history[int(a.seed)-1]:nullptr;
     if(x.structured==1){
      Particle p[COUNT]={};int length=ball?bombTrail(p,x,a,track):makeTrail(p,x,a);if(length<2)continue;
      // Only clip the source pixels. The bloom still spills around contact.
      clipBottom=a.floor>-100?saturate(.5f-(a.y+a.floor-.10f)/27.f):1.f;
      if(a.sign<0)clipLeft=saturate(.5f+(a.x-a.wall-.08f)/48.f);
      else clipRight=saturate(.5f+(a.x+a.wall+.08f)/48.f);
      any=true;projection(a.x,a.y,(x.root==4107||ball)?1:a.sign,ball?0:a.angle);
      x.mat[29]={0,float(length),float(COUNT),0};
      x.mat[30]={fmaxf(p[0].distance,p[length-1].distance),1,0,0};
      x.mat[31]={0,0,0,0};x.mat[32]={0,0,-35,1};
      D3D11_MAPPED_SUBRESOURCE mapped={};TRY(ctx->Map(particles,0,D3D11_MAP_WRITE_DISCARD,0,&mapped));memcpy(mapped.pData,p,length*sizeof(Particle));ctx->Unmap(particles,0);
      V original=x.mat[25];
      if(x.root==3506&&x.id==717){
       // The second HDR material peaks at 8.54 before composition.
       // Normalize exposure only here. Leave the detail pass intact.
       x.mat[25]={original.x*.158f,original.y*.158f,original.z*.158f,original.w*.18f};
      }
      render(x,length,f.clock);x.mat[25]=original;clipBottom=clipRight=1;clipLeft=0;
     }else{
      if(a.age<x.delay)continue;
      UINT frame=UINT((a.age-x.delay)*60);
      if(x.structured==2&&(x.frames==1||x.root==4489||x.root==6881||x.root==4579||x.root==5418))
        frame=(x.root==4489||frame>=x.frames)?x.frames-1:frame;
      if(frame>=x.frames)continue;
      float co=cosf(a.angle),si=sinf(a.angle);
      auto place=[&](float dx,float dy,float u,float v,uint32_t col){
       if(flight&&x.root==2460){
         // Unity TrailRenderer 15187. UVs and the original material follow
         // the projectile's complete arc, including the last bend at contact.
         float t=saturate(-dx/a.scale),ago=t*a.speed;
         auto p=pointAt(flight,ago),normal=sideAt(flight,ago);
         float w=dy*(1-.88f*t);
         return Vertex{a.x+p.x+w*normal.x,a.y+p.y+w*normal.y,u,v,col};
       }
       float X=dx*((x.root==4991&&x.id!=28)||ball?1:a.sign);
       if(x.root==4991&&x.id==28&&a.sign<=.02f)X=0;
       return Vertex{a.x+co*X-si*dy,a.y+si*X+co*dy,u,v,col};
      };
      // Both sprite quads and mesh flames are baked on the same 23-unit/s
      // axis. Map centres onto the live arc, rotating the local basis without
      // bending individual flames. Discard samples older than the history.
      auto arc=[&](float mx,float dx,float dy,float u,float v,uint32_t col){
         float ago=fmaxf(0,-mx/23.f);
         float age=fminf(.32f,fminf(a.speed,ago));
         XY pos=pointAt(track,age),side=sideAt(track,age);
         float d=dx-mx*a.scale;
         if(age<.001f){pos={co*mx*a.scale,si*mx*a.scale};side={-si,co};}
         float fade=saturate((.32f-ago)*9);
         col=(col&0x00ffffff)|(uint32_t((col>>24)*fade)<<24);
         return Vertex{a.x+pos.x+side.y*d+side.x*dy,a.y+pos.y-side.x*d+side.y*dy,u,v,col};
      };
      Range seg=x.ranges[frame+x.frames*(UINT(a.seed)%x.variants)];
      if(!seg.count)continue;
      if(x.structured==3){
       // Recover each planar particle's transformed vertices and UVs from
       // its three baked basis points. No particle simulation on game frames.
       for(UINT b=0;b<seg.count;b+=3){
        const Vertex *p=x.billboards+seg.first+b;
        if(n+x.meshCount>MAX_SPARKS){CHECK(flush(x,n,f.clock)==0);n=0;}
        for(UINT j=0;j<x.meshCount;j++){
         const V& l=x.profile[j];
         float px=p[0].x+(p[1].x-p[0].x)*l.x+(p[2].x-p[0].x)*l.y;
         float py=p[0].y+(p[1].y-p[0].y)*l.x+(p[2].y-p[0].y)*l.y;
         float sx=px*a.scale,sy=py*a.scale;
         // Project the two world decals onto the local ground plane.
         if(x.id==706||x.id==1645){sx*=.64f;sy=sy*.095f-.51f;}
         float u=p[0].u+(p[1].u-p[0].u)*l.z+(p[2].u-p[0].u)*l.w;
         float v=p[0].v+(p[1].v-p[0].v)*l.z+(p[2].v-p[0].v)*l.w;
         auto col=p[0].color;
          col=(col&0x00ffffff)|(uint32_t((col>>24)*saturate(a.opacity))<<24);
          sprites[n++]=track?arc(p[0].x,sx,sy,u,v,col):place(sx,sy,u,v,col);
        }
       }
       continue;
      }
      if(x.structured==2){
       // Static Uber meshes use _Color.w in UnityPerMaterial, unlike
       // the per-particle path. Bullet glow has one shared scale timeline.
       float opacity=a.opacity*float(x.billboards[seg.first].color>>24)/127;
       if(x.root==6950&&x.id==131)opacity*=a.gravity;
       if(x.id!=1484){
         if(a.floor>-100&&x.root==3519)opacity*=.9f;
          // Keep the core visible. These two point lights normally have a separate scene mask.
          if((x.root==2413&&x.id==514)||(x.root==6231&&x.id==1244))opacity*=.18f;
          if((x.root==2413&&x.id==1229)||(x.root==6231&&x.id==587))opacity*=.60f;
         if(a.wall<10)opacity*=saturate(a.wall/5);
       }
       if(n+seg.count>MAX_SPARKS){CHECK(flush(x,n,f.clock)==0);n=0;}
       for(UINT i=0;i<seg.count;i++){
        Vertex v=x.billboards[seg.first+i];
        sprites[n++]=place(v.x*a.scale,v.y*a.scale,v.u,v.v,0xffffffff);
       }
       if(x.id!=1484){
        float saved=x.mat[25].w;x.mat[25].w=saved*opacity;
        int result=flush(x,n,f.clock);x.mat[25].w=saved;CHECK(!result);
        any=true;n=0;
       }
       continue;
      }
      if(n+seg.count>MAX_SPARKS){CHECK(flush(x,n,f.clock)==0);n=0;}
      float uMin=8,vMin=8;
      if(x.root==6950&&x.id==813)for(UINT j=0;j<seg.count;j++){
        auto v=x.billboards[seg.first+j];uMin=fminf(uMin,v.u);vMin=fminf(vMin,v.v);
      }
      for(UINT i=0;i<seg.count;i++){
       Vertex v=x.billboards[seg.first+i];
       if(x.root==6950&&x.id==813){
         // The Unity cache already animated UVs before the old sheet index
         // was added. Rebase the cell once. Keep half a texel inside its edges.
         // The emitter is fixed in the world. Undo the offline cache's
         // 0.4 units/s carrier on this one looping, persistent particle.
         v.x+=float(frame)*(.4f/60);
         int k=int(a.speed*40)%12;
         v.u=(k%4+.003f+.994f*saturate((v.u-uMin)*4))*.25f;
         v.v=(2-k/4+.003f+.994f*saturate((v.v-vMin)*3))/3;
       }
       float sx=v.x*a.scale,sy=v.y*a.scale;
       float opacity=a.opacity*saturate((a.wall-sx+.42f)*2);
       if(a.floor>-100)opacity*=saturate((sy-a.floor+.42f)*2.4f);
       if(x.root==6950&&x.id==813){
         float fold=sinf(float(int(a.speed*40)%12)*.26179939f);
         opacity*=.41f-.22f*fold*fold;
       }
       v.color=(v.color&0x00ffffff)|(uint32_t((v.color>>24)*saturate(opacity))<<24);
       if(track&&seg.count%6==0){
         // Move the centre of each baked quad from the 23 units/s cache
         // axis to its past world location, retaining its shape and velocity.
         const Vertex* q=x.billboards+seg.first+6*(i/6);
         float mx=(q[0].x+q[1].x+q[2].x+q[3].x+q[4].x+q[5].x)/6.f;
         sprites[n++]=arc(mx,sx,sy*.64f,v.u,v.v,v.color);
       }else if(flight&&x.root==7515&&seg.count%6==0){
         // The original emission-over-distance particle cache moves at 50.
         // Move the whole billboard as a unit so the faster live arrow does
         // not stretch the sprite into a row of disconnected dashes.
         const Vertex* q=x.billboards+seg.first+6*(i/6);
         float mx=(q[0].x+q[1].x+q[2].x+q[3].x+q[4].x+q[5].x)/6;
         float ago=fmaxf(0,-mx/50.f);
         float t=saturate(ago/a.speed);
         auto p=pointAt(flight,ago),normal=sideAt(flight,ago);
         float d=(v.x-mx)*a.scale;
         float side=sy*(.67f-.44f*t);
         float fade=(1-t*t)*saturate((1-t-a.gravity*.7f)*4);
         v.color=(v.color&0x00ffffff)|(uint32_t((v.color>>24)*fade)<<24);
         sprites[n++]={a.x+p.x+normal.y*d+normal.x*side,a.y+p.y-normal.x*d+normal.y*side,v.u,v.v,v.color};
       }else sprites[n++]=place(sx,sy,v.u,v.v,v.color);
      }
     }
    }
    if(n){any=true;CHECK(flush(x,n,f.clock)==0);}
   }
   bool acquiring=ready92&&f.count>=1&&f.hits[0].root==92272&&f.hits[0].age>=0&&f.hits[0].age<7.35f;
   if(ready93&&f.count&&(f.hits[0].root==93210||f.hits[0].root==93211)){
     CHECK(!draw92(f.hits[0].age,&f.hits[0]));any=true;
   }
   if(acquiring){CHECK(!draw92(f.hits[0].age));any=true;}
   if(!any){
     ID3D11CommandList*empty=nullptr;TRY(ctx->FinishCommandList(FALSE,&empty));drop(empty);return 1;
   }
   ctx->ClearRenderTargetView(merged.rt,blank);
   if(acquiring)compose92(f.hits[0].age);
   else{
   // Preserve the existing, cheaper merged filter outside the cutscene.
   for(auto &s:glow)fullscreen(3,&s.srv,1,merged.rt,merged.w,merged.h,{},true);
   ID3D11ShaderResourceView*chain[7]={};Surface *source=&merged;
   for(int i=0;i<7;i++){
     Surface &hor=tmp[i], &vert=pyramid[i];
     fullscreen(2,&source->srv,1,hor.rt,hor.w,hor.h,{1.f/source->w,0,1,1});
     fullscreen(2,&hor.srv,1,vert.rt,vert.w,vert.h,{0,1.f/hor.h,1,1});
     chain[i]=vert.srv;source=&vert;
   }
   fullscreen(4,chain,7,merged.rt,merged.w,merged.h);
   }
   fullscreen(3,&base.srv,1,out,w,h);
   fullscreen(5,&merged.srv,1,out,w,h,{},true);
   TRY(ctx->FinishCommandList(FALSE,cmd));
   return 0;
 }
};
Engine gpu={};
void* volatile jobs[8]={};
volatile LONG submitted=0,executed=0;
void __stdcall renderEvent(int index){
  if(index<0||index>=8)return;
  auto *list=static_cast<ID3D11CommandList*>(InterlockedExchangePointer(&jobs[index],nullptr));
  if(!list)return;
  ID3D11Device*d=nullptr;ID3D11DeviceContext*c=nullptr;
  list->GetDevice(&d);d->GetImmediateContext(&c);
  c->ExecuteCommandList(list,TRUE);
  drop(c);drop(d);drop(list);InterlockedIncrement(&executed);
}
}
API int MoonInit(ID3D11Resource*target,const byte_t*bytes,int size){
 gpu.cleanup();int status=gpu.setup(target,bytes,size);
 if(status)gpu.cleanup();return status;
}
API int MoonPortrait(ID3D11Resource*target){return gpu.setActor(target);}
API int MoonCell(const byte_t*bytes,int size){return gpu.load92(bytes,size,true);}
API int MoonRitual(const byte_t*bytes,int size){return gpu.load92(bytes,size);}
API void MoonClose(){gpu.cleanup();}
API void* MoonEvent(){return (void*)&renderEvent;}
API int MoonCount(){return int(executed);}
API int MoonSubmit(const Input*frame,int size){
 if(!gpu.ctx||!frame||size!=sizeof(Input))return -1;
 ID3D11CommandList*job=nullptr;
 int status=gpu.build(*frame,&job);if(status==1)return -3;if(status)return status;
 for(int i=0;i<8;i++)if(!InterlockedCompareExchangePointer(&jobs[i],job,nullptr)){
   InterlockedIncrement(&submitted);return i;
 }
 drop(job);return -2;
}

#ifdef OFFSCREEN_TEST
int dump(ID3D11Texture2D*tex,ID3D11DeviceContext*c,const char*file){
 D3D11_TEXTURE2D_DESC rd;tex->GetDesc(&rd);rd.Usage=D3D11_USAGE_STAGING;rd.CPUAccessFlags=D3D11_CPU_ACCESS_READ;rd.BindFlags=0;
 ID3D11Texture2D *stage=nullptr;TRY(gpu.d->CreateTexture2D(&rd,nullptr,&stage));
 c->CopyResource(stage,tex);D3D11_MAPPED_SUBRESOURCE m={};TRY(c->Map(stage,0,D3D11_MAP_READ,0,&m));
 FILE *fp=fopen(file,"wb");CHECK(fp);fwrite(&rd.Width,4,1,fp);fwrite(&rd.Height,4,1,fp);
 for(unsigned y=0;y<rd.Height;y++)fwrite((byte_t*)m.pData+y*m.RowPitch,8,rd.Width,fp);
 fclose(fp);c->Unmap(stage,0);drop(stage);return 0;
}
int run(){
 ID3D11Device*d=nullptr;ID3D11DeviceContext*ctx=nullptr;
 D3D_FEATURE_LEVEL level;
 TRY(D3D11CreateDevice(nullptr,D3D_DRIVER_TYPE_HARDWARE,nullptr,0,nullptr,0,D3D11_SDK_VERSION,&d,&level,&ctx));
 Surface out={};CHECK(!out.setup(d,1344,756));
 FILE *pack=fopen("moon45.bin","rb");CHECK(pack);fseek(pack,0,SEEK_END);int len=ftell(pack);rewind(pack);
 auto bytes=(byte_t*)malloc(len);CHECK(bytes&&fread(bytes,1,len,pack)==(size_t)len);fclose(pack);
 int rv=MoonInit(out.tex,bytes,len);free(bytes);if(rv)return rv;
 if(FILE *extra=fopen("ritual92.bin","rb")){
   fseek(extra,0,SEEK_END);len=ftell(extra);rewind(extra);
   bytes=(byte_t*)malloc(len);CHECK(bytes&&fread(bytes,1,len,extra)==(size_t)len);fclose(extra);
   rv=MoonRitual(bytes,len);free(bytes);if(rv)return rv;
 }
 FILE *f=fopen("samples.f32","rb");CHECK(f);
 Input sample;int i=0;char filename[64];
 while(fread(&sample,sizeof sample,1,f)){
   int slot=MoonSubmit(&sample,sizeof sample);if(slot==-3){const float dark[4]={};ctx->ClearRenderTargetView(out.rt,dark);}else if(slot<0)return slot;
   renderEvent(slot);sprintf(filename,"%02d-final.half",i);CHECK(!dump(out.tex,ctx,filename));
   if(i==3){
     CHECK(!dump(gpu.base.tex,ctx,"base.half"));CHECK(!dump(gpu.mask.tex,ctx,"mask.half"));
     CHECK(!dump(gpu.merged.tex,ctx,"merged.half"));
     for(int j=0;j<4;j++){sprintf(filename,"slice%d.half",j);CHECK(!dump(gpu.glow[j].tex,ctx,filename));}
   }
   i++;
 }
 fclose(f);printf("FL=%x, submitted %ld, executed %ld\n",(int)level,submitted,executed);
 MoonClose();out.clear();drop(ctx);drop(d);return 0;
}
int main(){int status=run();printf("result %d\n",status);return status;}
#endif
