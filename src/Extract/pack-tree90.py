"""Bake supplied WotW level272 pieces, retaining transform, UV trim and artist triangles."""
from geom90 import *
import texture2ddecoder as tc,struct
def stream(d,key):
 a=d['m_StreamData']
 if a['size']:
  with (data/a['path']).open('rb')as f:f.seek(a['offset']);return f.read(a['size'])
 return bytes(key)
@lru_cache(3)
def pixels(f,i):
 t=unity(f,i);w=t['m_Width'];h=t['m_Height']; 
 if t['m_TextureFormat']==4:return np.frombuffer(stream(t,t.get('image data')),np.uint8,count=w*h*4).reshape(h,w,4)[:,:,[2,1,0,3]]
 codec={10:tc.decode_bc1,12:tc.decode_bc3,25:tc.decode_bc7}[t['m_TextureFormat']]
 return np.frombuffer(codec(stream(t,t.get('image data')),w,h),np.uint8).reshape(h,w,4)
def texture(g):
 f,k,d=mat(g);p=prop(d,"m_Colors")
 m=pixels(*mref(g));h,w,c=m.shape
 x,y,l,b=np.rint(np.array(list(p['_MainTex_US_ATLAS'].values()))*[w,h,w,h]).astype(int)
 return m[y:y+b,x:x+l,:][:,:,[2,1,0,3]].copy()
def geo(g):
 d=unity(*mesh(g));n=d['m_VertexData']['m_VertexCount']
 raw=stream(d,d['m_VertexData']['m_DataSize'])
 assert len(raw) in (12*n,20*n)
 v=np.frombuffer(raw,'<f2').reshape(n,-1).astype('f')
 assert v.shape[1] in (6,10),(g,v.shape)
 xy=(world(g)@np.stack([*v[:,:2].T,np.zeros(n),np.ones(n)]))[:2].T-world(6043)[:2,3]
 s=np.array(list(prop(mat(g)[2],"m_Colors")['_MainTex_US_ATLAS_ST'].values()))
 uv=(v[:,4:6]-s[:2])/s[2:]
 return np.c_[xy,uv].astype('<f4'),np.frombuffer(bytes(d['m_IndexBuffer']),'<u2')
stripes=[8239,8418,8446,8271]
# Only the four ability streaks are used in 0.9.1. Omit the station tree.
parts=[]
# Undo Moon's DXT1 alpha-key packing for the transparent sprite pass.
def decode(g):
 t=texture(g)
 if unity(*mref(g))['m_TextureFormat']==10:
  rgb=t[:,:,:3].astype('f');key=int(np.argmax(rgb[0,0]));blank=rgb[:,:,key]-np.max(np.delete(rgb,key,axis=2),axis=2)
  t[:,:,3]=np.clip(255-np.maximum(0,blank)*1.08,0,255).astype('u1')
  rgb[:,:,key]-=np.maximum(0,blank-22)
  t[:,:,:3]=np.clip(rgb,0,255).astype('u1')
 return t
def cluster(g):
 # Bone0 linearGradientMaskHorizontal. Bone1 spiritFlameGradientMask.
 v,_=geo(g)
 positions=v[:,:2]
 arr=np.broadcast_to(positions,(181,*positions.shape)).copy()
 u=np.clip((v[:,2]*255).round().astype(int),0,255)
 anchors=[]
 for bone,mid in zip([i for i in components(g)if ids[i][2]==114],[2678,3059]):
  weight=pixels("resources.assets",mid)[128,u,3].astype('f')/255
  tr=obj(bone);target=uf('<I',tr,176)[0]
  anim=next(i for i in components(go(target)) if ids[i][2]==114 and ident(i).startswith("TransformAnimator:"))
  x,o=keys(obj(anim),84);y,_=keys(obj(anim),o)
  xy=np.array([[value(x,t/36),value(y,t/36)] for t in range(181)])
  # Convert authored displacements to the local axes of the stripe.
  mat2=world(go(parent(target)))[:2,:2]
  delta=(xy-xy[0])@mat2.T
  arr+=weight[None,:,None]*delta[:,None,:]
  anchors.append(weight)
 # Bind the two ends of the warped ribbon to the moving actor in HK space.
 start=arr[:,u<6].mean(1);end=arr[:,u>247].mean(1)
 arr-=start[:,None,:]+anchors[0][None,:,None]*(end-start)[:,None,:]
 return arr.astype('<f4')
def emit():
 groups=parts+stripes
 texid={};refs=[]
 for g in groups+[8735,8587,8668,8685]:
  key=(mref(g),tuple(prop(mat(g)[2],"m_Colors")['_MainTex_US_ATLAS'].values()))
  if key not in texid:texid[key]=g
  refs.append(list(texid).index(key))
 with open('tree90.bin','wb') as f:
  def put(fmt,*args):f.write(struct.pack('<'+fmt,*args))
  put('iii',91272,len(texid),len(parts))
  for g in texid.values():
   t=decode(g)
   put('ii',t.shape[1],t.shape[0]);f.write(t.tobytes())
  for j,g in enumerate(groups):
   v,idx=geo(g)
   assert idx.max()<len(v) and np.ptp(v[:,0])>.01 and np.ptp(v[:,1])>.01
   put('iiii',g,refs[j],len(v),len(idx));f.write(v.tobytes());f.write(idx.tobytes())
  put('4i',*refs[-4:])
  ys=keys(obj(23413),204)[0]
  for i in range(442):put('f',value(ys,i/60)-ys[-1][1])
  starts={k:t[0] for k,t,a in timeline(24601)}
  put('4f',*[starts[k]for k in (24571,24613,24888,24599)])
  for g in stripes:f.write(cluster(g).tobytes())
  for j in [484,377]:
   t=unity(S1,j);w,h=t['m_Width'],t['m_Height']
   assert t['m_TextureFormat']==12 and w==h==256
   f.write(stream(t,None)[:w*h])
  print(len(parts),len(texid),f.tell())
if __name__=='__main__':emit()

