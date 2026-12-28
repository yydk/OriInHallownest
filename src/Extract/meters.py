"""Extract enemyHealthBar and genericBossHealthBar from the local game.
The installer and the updater use the same script in their isolated tools folder.
"""
from pathlib import Path
import os,sys,hashlib
root=Path(__file__).resolve().parent
if __name__=='__main__':
 source=Path(sys.argv[1]).resolve()
 assert root==Path.cwd() and source.name=='oriwotw_Data' and source.is_dir()
 assert not root.is_relative_to(source.parent) and not source.is_relative_to(root)
 os.environ.update(WORK=str(root),DATA=str(source),ORI=str(root),OPENBLAS_NUM_THREADS='1')
from reader import *
import texture2ddecoder as tc,numpy as np
r='resources.assets';s='sharedassets3.assets';a='sharedassets1.assets'
z0='sharedassets0.assets'
materials={}
@functools.lru_cache(maxsize=5)
def tex(f,k):
 d=readunity(k,f)
 w,h,fmt=d['m_Width'],d['m_Height'],d['m_TextureFormat']
 st=d['m_StreamData']
 if st['size']:
  stream=(data/st['path']).resolve()
  assert stream.parent==data and stream.suffix.lower()=='.ress'
  with stream.open('rb') as fp:
   fp.seek(st['offset']);buf=fp.read(st['size'])
 else:buf=bytes(d['image data'])
 if fmt in [10,12,25]:
  dec={10:tc.decode_bc1,12:tc.decode_bc3,25:tc.decode_bc7}[fmt]
  a=np.frombuffer(dec(buf,w,h),np.uint8).reshape(h,w,4)[:,:,[2,1,0,3]].copy()
 elif fmt==4:a=np.frombuffer(buf,np.uint8,count=w*h*4).reshape(h,w,4)
 elif fmt==3:a=np.concatenate((np.frombuffer(buf,np.uint8,count=w*h*3).reshape(h,w,3),np.full((h,w,1),255,np.uint8)),axis=-1)
 else:raise ValueError((k,fmt))
 return a
def matinfo(f,i):
 m=readunity(i,f);q=m['m_SavedProperties']
 cols={n:list(v.values()) for n,v in q['m_Colors'] if 'BakedLighting'not in n and 'Dynamic'not in n}
 t={}
 for n,j in q['m_TexEnvs']:
  tx=j['m_Texture'];k=tx['m_PathID']
  if not k:continue
  t[n]=(archive(f)[2][tx['m_FileID']],k,list(j['m_Scale'].values())+list(j['m_Offset'].values()))
 materials[i]=dict(tex=t,col=cols,scalar=dict(q['m_Floats']))
 return cols,t
def atlas(f,i):
 c,t=matinfo(f,i)
 ff,k,_=t['_MainTex']
 pixels=tex(ff,k)
 H,W=pixels.shape[:2]
 x,y,w,h=np.rint(np.asarray(c['_MainTex_US_ATLAS'])*[W,H,W,H]).astype(int)
 u,v,sw,sh=c['_MainTex_US_ATLAS_ST']
 b=pixels[y:y+h,x:x+w]
 return b,(u,v,sw,sh)

def check():
 for f,renderer,mid in [(r,18613,402),(r,18868,1240),(r,19114,1309),(s,5608,718),(s,5609,819),(s,5610,342),(s,5360,980),(s,5446,262),(s,5725,517)]:
  assert ref(f,obj(renderer,f),76)==(f,mid)
 assert ident(32785,r)=='HealthBar:enemyHealthBar'
 assert ident(8266,s)=='BossHealthbar2:genericBossHealthBar'
 sm=obj(32785,r);lg=obj(8266,s)
 assert uf('<ff',sm,228)==(0.,-12.)
 assert uf('<12f',lg,44)==(-19.,0.,0.,0.,-19.,0.,0.,0.,-19.5,0.,-.5,0.)
 assert uf('<ff',lg,116)==(.5,.5)
 assert np.allclose([uf('<f',sm,j)[0] for j in (64,136,120,144)],[.05,.2,2.3531,2.6027],atol=.0001)
def sample(src,u,v,repeat=False):
 h,w,c=src.shape
 x=u*w-.5;y=v*h-.5
 if not repeat:x=np.clip(x,0,w-1);y=np.clip(y,0,h-1)
 i=np.floor(x).astype(np.int32);j=np.floor(y).astype(np.int32)
 x=(x-i)[...,None];y=(y-j)[...,None]
 return ((src[j%h,i%w]*(1-x)+src[j%h,(i+1)%w]*x)*(1-y)+(src[(j+1)%h,i%w]*(1-x)+src[(j+1)%h,(i+1)%w]*x)*y)/255.
def unpack(f,mid):
 arr,st=atlas(f,mid)
 c=materials[mid]['col']
 if c['_DepthFlipScreen'][1]==1:arr=arr.transpose(1,0,2)
 h,w=arr.shape[:2]
 x,y,sw,sh=st;W,H=round(w/sw),round(h/sh)
 assert W<=1400 and H<=600
 rx,ry=round(x*W),round(y*H)
 # Preserve the original transparent borders for mask and glow alignment.
 box=np.zeros((H,W,4),np.float32)
 src=arr.astype(np.float32)/255.
 key=np.clip(src@np.array(c['_Screen']),0.,1.)
 src+=key[...,None]*np.array(c['_ScreenMask'])
 src[:,:,:3]/=np.maximum(src[:,:,3:4],c['_Screen'][3])
 box[ry:ry+h,rx:rx+w]=np.clip(src,0,1)
 return box
def shade(mid,b,phase=0.):
 m=materials[mid];c=m['col'];t=m['tex']
 H,W=b.shape[:2];uv,vv=np.meshgrid((np.arange(W)+.5)/W,(np.arange(H)+.5)/H)
 def read(key,time):
  f,j,st=t[key]
  vel=c.get(key+'_US_ST',(0.,0.))
  return sample(tex(f,j),uv*st[0]+st[2]+vel[0]*time,vv*st[1]+st[3]+vel[1]*time,True)
 # Keep the original material colors and soft-noise modulation. Distortion
 # for the boss band is sampled on a short loop, independent of HP.
 if mid in (819,718):
  shift=read('_DistortionTex',phase)[:,:,[2,3]]*2-1
  dx,dy=c['_DistortionSettings'][:2]
  b=sample(b*255,uv+shift[:,:,0]*dx,vv+shift[:,:,1]*dy)
 q=b*np.array(c['_Color'])
 if '_MultiplyLayerTexture'in t:
  noise=read('_MultiplyLayerTexture',phase)[:,:,:3]
  factor=np.array(c['_MultiplyLayerColor'])
  q[:,:,:3]*=1-factor[3]+noise*factor[:3]*10*factor[3]
 if mid in (718,980,262,517):
  f,j,st=t['_MaskTexture']
  q[:,:,3]*=sample(tex(f,j),uv*st[0]+st[2],vv*st[1]+st[3])[:,:,3]
 return np.rint(np.clip(q,0,1)*255).astype('uint8')

def sparks(insert):
 for j,renderer,mat in [(6842,7081,893),(6880,7104,900)]:
  assert ref(s,obj(renderer,s),76)==(s,mat)
  assert matinfo(s,mat)[1]['_MainTex'][:2]==(r,2989)
 assert np.allclose(uf('<4f',obj(8234,s),88),[0,0,0,1])
 assert np.allclose(uf('<4f',obj(8234,s),116),[1,1,1,0])
 assert np.allclose(uf('<4f',obj(8712,s),88),[0,1,-5,-5])
 src=tex(r,2989)
 assert src.shape==(4096,4096,4)
 for j in range(34):
  tile=j+30;x=tile%8*512;y=(7-tile//8)*512
  rgba=src[y:y+512,x:x+512].astype('f')/255
  rgba[:,:,:3]*=rgba[:,:,3:4]
  # Area filter in premultiplied space. The HUD footprints are 30-80 px.
  m=np.pad(rgba,((2,2),(2,2),(0,0))).reshape(86,6,86,6,4).mean((1,3))
  m[:,:,:3]/=np.maximum(m[:,:,3:4],1e-6)
  m*=materials[893]['col']['_Color']
  p=np.rint(np.clip(m*255,0,255)).astype('uint8')
  X,Y=(1740+(j%3)*98,12+(j//3)*99) if j<30 else (1180+(j-30)*98,836)
  insert('waterSplashC#%d'%tile,X,Y,p)

def pack():
 check()
 sheet=np.zeros((1024,2048,4),np.uint8)
 boxes=[]
 def insert(i,x,y,im):
  h,w=im.shape[:2]
  assert x>0 and y>0 and x+w<2048 and y+h<1024,(i,x,y,w,h)
  assert all(x+w+6<=X or X+W+6<=x or y+h+6<=Y or Y+H+6<=y for X,Y,W,H in boxes)
  sheet[y:y+h,x:x+w]=im
  boxes.append((x,y,w,h))
 for i,y in [(402,8),(1240,88),(1309,168)]:
  b=unpack(r,i);assert b.shape[:2]==(64,256)
  insert(i,1180,y,shade(i,b))
 for i,y in [(718,510),(342,590),(262,675)]:
  b=unpack(s,i)
  if i==262:
   alt=unpack(s,517)
   assert np.allclose(b,alt)
   insert(517,8,y,shade(517,alt))
  else:insert(i,8,y,shade(i,b))
 b=unpack(s,980)
 insert(980,1180,270,shade(980,b))
 b=unpack(s,819)
 for j in range(6):insert(819,8,8+j*83,shade(819,b,j*.24))
 sparks(insert)
 assert len(boxes)==47
 data=bytearray(b'OriBar03')
 for rec in boxes:data+=struct.pack('<4i',*rec)
 data+=sheet.tobytes()
 for f,n in [(r,2448),(a,1761),(a,544),(a,835)]:
  mask=tex(f,n)[:,:,3]
  assert mask.shape in [(256,256),(128,256),(64,64)]
  data+=struct.pack('<ii',*mask.shape[::-1])+mask.tobytes()
 tex.cache_clear()
 expected=json.loads((root/'expected.json').read_text('utf8'))['ori-bars152.bin']
 if hashlib.sha256(data).hexdigest()!=expected:raise ValueError('Unexpected health bar assets')
 with (root/'ori-bars152.bin').open('xb')as output:output.write(data)
if __name__=='__main__':pack()
