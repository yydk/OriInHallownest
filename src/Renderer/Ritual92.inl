// Local level272 acquisition timeline, sharing the actor's linear HDR surfaces.
// Geometry and particle data have their own archive indices, separate from
// combat material IDs. This code is included inside Engine.
 struct Control92 {float alpha,dissolve,x0,y0,x1,y1;};
 struct Track92 {
   unsigned kind;
   byte_t tex[4],wrap[4];
   Control92 frames[512];
 };
 static constexpr unsigned drawCount92=26;
 Track92 timeline92[drawCount92+12];
 V curves92[442];
 unsigned spread92[4];
 bool ready92,ready93;
 // The separate acquisition packs refer to the original 526 programs and
 // 156 images. Extra world effects live before the packs in GPU memory.
 unsigned basePrograms103,baseImages103;
 byte_t texture103(byte_t i){
   if(i<=156||i>=253)return i;
   unsigned shifted=baseImages103+(i-156);
   return shifted<=252?byte_t(shifted):byte_t(255);
 }
 int load92(const byte_t *bytes,int len,bool cells=false){
   CHECK(d&&ctx&&(drawCount==662||drawCount==668)&&basePrograms103>=526&&baseImages103>=156&&(cells?ready92&&!ready93:!ready92)&&bytes&&len>36&&memcmp(bytes,cells?"Moon9301":"Moon9201",8)==0);
   Reader r{bytes+8,size_t(len-8)};
   unsigned programs=r.num(),maps=r.num(),num=r.num();
   unsigned start=basePrograms103+(cells?21:0),base=baseImages103+(cells?9:0);
   CHECK(start<=768&&base<=252&&(cells||(programs==21&&maps==9)));
   CHECK(programs<=768-start&&maps<=252-base&&num==(cells?12:drawCount92));
   if(!cells)
   CHECK(r.get(spread92,sizeof spread92)&&r.get(curves92,sizeof curves92));
   for(unsigned ix=start;ix<start+programs;ix++){
     unsigned kind=r.num(),sz=r.num();auto code=r.take(sz);
     CHECK(!vs[ix]&&!ps[ix]&&code&&sz>32&&(kind==1||kind==2));
     if(kind==1){TRY(d->CreatePixelShader(code,sz,nullptr,&ps[ix]));}
     else{TRY(d->CreateVertexShader(code,sz,nullptr,&vs[ix]));}
   }
   for(unsigned &s:spread92){
     CHECK(s<768);
     if(!cells&&s>=526)s+=basePrograms103-526;
     CHECK(s<768&&ps[s]);
   }
   for(unsigned j=base+1;j<=base+maps;j++){CHECK(!images[j]&&!image(r,j));}
   for(unsigned j=cells?drawCount92:0;j<num+(cells?drawCount92:0);j++){
     auto &x=draws[drawCount+j];auto &q=timeline92[j];
     x.id=r.num();x.blend=r.num();q.kind=r.num();x.structured=8;
     CHECK((cells?q.kind==4&&(x.blend<=1||x.blend==5):q.kind<=3&&x.blend<=1)&&r.get(&x.clock,4)&&x.clock>=-1&&x.clock<192);
     x.passes=r.num();CHECK(x.passes==1||x.passes==2);
     CHECK(r.get(x.globals,sizeof x.globals)&&r.get(x.mat,sizeof x.mat)&&r.get(x.pass,x.passes*sizeof(Pass)));
     for(unsigned k=0;k<x.passes;k++){
       auto &p=x.pass[k];CHECK(p.vs<768&&p.ps<768);
       if(p.vs>=526)p.vs+=basePrograms103-526;
       if(p.ps>=526)p.ps+=basePrograms103-526;
       CHECK(p.vs<768&&p.ps<768&&vs[p.vs]&&ps[p.ps]);
       for(byte_t &i:p.textures){CHECK(i>=253||i<=156||baseImages103+(i-156)<=252);i=texture103(i);}
       for(byte_t i:p.buffers)CHECK(i<6||i==255);
       for(byte_t i:p.sample)CHECK(i<2);
       for(byte_t i:p.textures)CHECK(i>=253||images[i]);
     }
     CHECK(r.get(q.tex,4)&&r.get(q.wrap,4));
     for(int k=0;k<4;k++){q.tex[k]=texture103(q.tex[k]);CHECK(q.tex[k]<254&&images[q.tex[k]]&&q.wrap[k]<2);}
     CHECK(r.get(&x.delay,4)&&x.delay>=0&&x.delay<=7.35f);
     x.frames=r.num();x.size=r.num();x.meshCount=r.num();
     CHECK(x.frames>=2&&x.frames<=512&&x.size&&x.size%3==0&&x.size<=1000000);
     CHECK(x.meshCount<=4096&&x.meshCount%3==0);
     if(q.kind){
       CHECK(!x.meshCount&&x.size<=MAX_SPARKS&&r.get(q.frames,x.frames*sizeof(Control92)));
     }else{
       if(x.meshCount){
         x.profile=(V*)HeapAlloc(GetProcessHeap(),0,sizeof(V)*x.meshCount);
         CHECK(x.profile&&r.get(x.profile,sizeof(V)*x.meshCount));
       }
       unsigned cursor=0;
       for(unsigned k=0;k<x.frames;k++){
         unsigned n=r.num();CHECK(n<=MAX_SPARKS&&n%3==0&&n+cursor<=x.size);
         CHECK(!x.meshCount||(n/3)*x.meshCount<=MAX_SPARKS);
         x.ranges[k]={cursor,n};cursor+=n;
       }
       CHECK(cursor==x.size);
     }
     x.billboards=(Vertex*)HeapAlloc(GetProcessHeap(),0,sizeof(Vertex)*x.size);
     CHECK(x.billboards&&r.get(x.billboards,x.size*sizeof(Vertex)));
   }
   CHECK(!r.remaining);if(cells)ready93=true;else ready92=true;return 0;
 }
 int draw92(float t,const Hit*cell=nullptr){
   CHECK(ready92&&t>=0&&t<7.35f);
   auto global=curves92[unsigned(t*60)];
   unsigned start=cell?(cell->root==93210?26:31):0;
   unsigned end=cell?(start==26?31:38):drawCount92;
   for(unsigned j=start;j<end;j++){
     auto&x=draws[drawCount+j];auto&q=timeline92[j];
     float s=(t-x.delay)*60;
     if(s<0||s>=x.frames)continue;
     unsigned i=unsigned(s),count=0;
     V color=x.mat[25];float size=1;
     if(q.kind){
       auto &a=q.frames[i];auto &b=q.frames[i+1<x.frames?i+1:i];
       float f=s-i,opacity=lerp(a.alpha,b.alpha,f);
       if(opacity<=.001f)continue;
       if(cell)size=opacity*cell->scale;else x.mat[25].w=color.w*opacity;
       if(q.kind<3)x.mat[q.kind==1?57:51].w=lerp(a.dissolve,b.dissolve,f);
       if(q.kind==1){
         x.mat[37]={lerp(a.x0,b.x0,f),lerp(a.y0,b.y0,f),0,0};
         x.mat[41]={lerp(a.x1,b.x1,f),lerp(a.y1,b.y1,f),0,0};
         x.globals[92]=global.y;x.globals[93]=global.z;x.globals[100]=global.w;
       }
       if(q.kind==1||cell){
         ID3D11ShaderResourceView*tex[4];ID3D11SamplerState*sm[4];
         for(int k=0;k<4;k++){tex[k]=images[q.tex[k]];sm[k]=samplers[q.wrap[k]];}
         ctx->VSSetShaderResources(0,4,tex);ctx->VSSetSamplers(0,4,sm);
       }
       count=x.size;memcpy(sprites,x.billboards,sizeof(Vertex)*count);
     }else{
       auto seg=x.ranges[i];if(!seg.count)continue;
       const Vertex*src=x.billboards+seg.first;
       if(!x.meshCount){count=seg.count;memcpy(sprites,src,sizeof(Vertex)*count);}
       else for(unsigned k=0;k<seg.count;k+=3){
         auto p=src+k;
         for(unsigned m=0;m<x.meshCount;m++){
           auto h=x.profile[m];
           sprites[count++]={
             p[0].x+(p[1].x-p[0].x)*h.x+(p[2].x-p[0].x)*h.y,
             p[0].y+(p[1].y-p[0].y)*h.x+(p[2].y-p[0].y)*h.y,
             p[0].u+(p[1].u-p[0].u)*h.z+(p[2].u-p[0].u)*h.w,
             p[0].v+(p[1].v-p[0].v)*h.z+(p[2].v-p[0].v)*h.w,p[0].color};
         }
       }
     }
     // The cinematic rig already moves the local surface up and down.
     if(cell)for(unsigned k=0;k<count;k++){
       sprites[k].x=cell->x+sprites[k].x*size;
       sprites[k].y=cell->y+sprites[k].y*size;
     }else for(unsigned k=0;k<count;k++)sprites[k].y+=.88f;
     int status=flush(x,count,t);x.mat[25]=color;CHECK(!status);
     if(q.kind==1||cell){ID3D11ShaderResourceView *nil[4]={};ctx->VSSetShaderResources(0,4,nil);}
   }
   return 0;
 }
 void compose92(float t){
   // PC high. Apply the matching spread to each emissive target, without
   // merging the near light and distant bloom into one blur.
   float original=remap;
   remap*=1.f+curves92[unsigned(t*60)].x*.65f;
   for(unsigned band=0;band<4;band++){
     ID3D11ShaderResourceView*chain[7]={};Surface *source=&glow[band];
     unsigned levels=1+band*2;
     for(unsigned i=0;i<levels;i++){
       Surface &hor=tmp[i],&vert=pyramid[i];
       fullscreen(2,&source->srv,1,hor.rt,hor.w,hor.h,{1.f/source->w,0,1,1});
       fullscreen(2,&hor.srv,1,vert.rt,vert.w,vert.h,{0,1.f/hor.h,1,1});
       chain[i]=vert.srv;source=&vert;
     }
     fullscreen(spread92[band],chain,levels,merged.rt,merged.w,merged.h,{},true);
   }
   remap=original;
 }
