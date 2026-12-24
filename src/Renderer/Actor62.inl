// Inside Engine. Consume the live bone pose in local world units, never an image of a pose.
 struct SkinVertex {float pos[3],normal[3];XY uv;byte_t weight[4],index[4];};
 struct LiveVertex {float pos[3],normal[3];XY uv;};
 struct Skin {
   unsigned n,ni,bones;
   float bind[73][16];
   SkinVertex*source;
   ID3D11Buffer *ib;
 };
 static_assert(sizeof(SkinVertex)==40&&sizeof(LiveVertex)==32,"skin data");
 Skin skins[4];
 ID3D11InputLayout*actorLayout;
 ID3D11Buffer*actorVB;
 ID3D11RenderTargetView*portrait;
 ID3D11DepthStencilView*actorZ,*lightZ;
 unsigned portraitSize;
 void dropActor(){
   for(auto&s:skins){
     if(s.source)HeapFree(GetProcessHeap(),0,s.source);
     s.source=nullptr;drop(s.ib);
   }
   drop(actorLayout);drop(actorVB);drop(actorZ);drop(lightZ);drop(portrait);
 }
 int depth(ID3D11DepthStencilView**dest,UINT width,UINT height){
   D3D11_TEXTURE2D_DESC z={};
   z.Width=width;z.Height=height;z.ArraySize=z.SampleDesc.Count=z.MipLevels=1;
   z.Format=DXGI_FORMAT_D32_FLOAT;z.BindFlags=D3D11_BIND_DEPTH_STENCIL;
   ID3D11Texture2D*t=nullptr;TRY(d->CreateTexture2D(&z,nullptr,&t));
   HRESULT hr=d->CreateDepthStencilView(t,nullptr,dest);drop(t);TRY(hr);return 0;
 }
 int setActor(ID3D11Resource*tex){
   CHECK(d&&actorLayout&&tex);
   D3D11_TEXTURE2D_DESC desc={};static_cast<ID3D11Texture2D*>(tex)->GetDesc(&desc);
   CHECK(desc.Width==desc.Height&&desc.Width<=2048&&desc.SampleDesc.Count==1);
   drop(portrait);drop(actorZ);drop(lightZ);
   D3D11_RENDER_TARGET_VIEW_DESC rv={};rv.ViewDimension=D3D11_RTV_DIMENSION_TEXTURE2D;rv.Format=DXGI_FORMAT_R16G16B16A16_FLOAT;
   TRY(d->CreateRenderTargetView(tex,&rv,&portrait));
   portraitSize=desc.Width;
   CHECK(!depth(&actorZ,portraitSize,portraitSize));
   CHECK(!depth(&lightZ,glow[0].w,glow[0].h));
   return 0;
 }
 int loadActor(Reader&r,Draw&x){
   unsigned k=x.id==1668?0:x.id==687?1:x.id==976?2:3;
   auto&s=skins[k];x.size=k;
   CHECK(!s.source&&actorLayout);
   s.n=r.num();s.ni=r.num();s.bones=r.num();
   CHECK(s.n&&s.n<=10000&&s.ni&&s.ni<=50000&&s.ni%3==0&&s.bones==(k<2?73:3));
   CHECK(r.get(s.bind,64*s.bones));
   UINT bytes=s.n*sizeof(SkinVertex);
   s.source=(SkinVertex*)HeapAlloc(GetProcessHeap(),0,bytes);
   CHECK(s.source&&r.get(s.source,bytes));
   for(UINT i=0;i<s.n;i++)for(int j=0;j<4;j++)CHECK(!s.source[i].weight[j]||s.source[i].index[j]<s.bones);
   auto *ib=r.take(s.ni*2);CHECK(ib);
   CHECK(!createBuffer(&s.ib,s.ni*2,D3D11_BIND_INDEX_BUFFER,ib));
   if(!actorVB)CHECK(!createBuffer(&actorVB,10000*sizeof(LiveVertex),D3D11_BIND_VERTEX_BUFFER));
   return 0;
 }
 int actorDraw(Draw&x,const Input&f){
   if(!portrait||!f.actor|| (x.size>=2&&f.leaf!=float(x.root)))return 0;
   bool light=x.size==1;
   auto&s=skins[x.size];
   float matrix[73][12];
   for(unsigned b=0;b<s.bones;b++){
     auto &a=f.pose[b+(x.size<2?0:73)];
     for(int j=0;j<12;j++){
       auto row=&a[j&~3];auto col=&s.bind[b][j&3];
       matrix[b][j]=row[0]*col[0]+row[1]*col[4]+row[2]*col[8]+row[3]*col[12];
     }
   }
   D3D11_MAPPED_SUBRESOURCE mapped={};TRY(ctx->Map(actorVB,0,D3D11_MAP_WRITE_DISCARD,0,&mapped));
   LiveVertex*outVerts=(LiveVertex*)mapped.pData;
   for(unsigned i=0;i<s.n;i++){
     const auto&source=s.source[i];
     LiveVertex v={};v.uv=source.uv;
     auto p=source.pos;auto n=source.normal;
     for(unsigned j=0;j<4;j++)if(source.weight[j]){
       float a=source.weight[j]*(1.f/255);
       auto m=matrix[source.index[j]];
       for(int u=0;u<3;u++,m+=4){
         v.pos[u]+=a*(m[0]*p[0]+m[1]*p[1]+m[2]*p[2]+m[3]);
         v.normal[u]+=a*(m[0]*n[0]+m[1]*n[1]+m[2]*n[2]);
       }
     }
     outVerts[i]=v;
   }
   ctx->Unmap(actorVB,0);
   if(!x.size){
     const float blank[4]={};ctx->ClearRenderTargetView(portrait,blank);
     ctx->ClearDepthStencilView(actorZ,D3D11_CLEAR_DEPTH,1,0);
     ctx->ClearDepthStencilView(lightZ,D3D11_CLEAR_DEPTH,1,0);
   }
   if(light)projection(0,0,1);
   else{
     V vp[23]={};vp[17].x=1/6.4f;vp[18].y=-1/6.4f;vp[19].z=.05f;vp[20]={0,.95f/6.4f,.5f,1};
     ctx->UpdateSubresource(matrices,0,nullptr,vp,0,0);
   }
   UINT stride=sizeof(LiveVertex),off=0;
   ctx->IASetInputLayout(actorLayout);ctx->IASetVertexBuffers(0,1,&actorVB,&stride,&off);
   ctx->IASetIndexBuffer(s.ib,DXGI_FORMAT_R16_UINT,0);
   render(x,s.ni,f.clock);
   ctx->IASetIndexBuffer(indices,DXGI_FORMAT_R16_UINT,0);
   return 0;
 }
