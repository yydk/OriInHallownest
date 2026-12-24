"""Extract WotW SpellUIBindingItem (sharedassets3:2012) atlas masks.
Retain the atlas trims for placement in the HK orthographic HUD."""
from moon_sources import *
import texture2ddecoder as tc
file='sharedassets3.assets'
out=bytearray(b"OriHUD50")
records=[]
for rid,mat in [(5244,187),(5254,899),(5258,46),(5266,228),(6977,343)]:
 assert ref(file,obj(rid,file),76)==(file,mat)
 m=readunity(mat,file);q=m['m_SavedProperties'];props=dict(q['m_Colors'])
 y=dict(q['m_TexEnvs'])['_MainTex']['m_Texture'];fid=archive(file)[2][y["m_FileID"]];j=y["m_PathID"]
 d=readunity(j,fid);assert d['m_TextureFormat']==10
 width,height=d["m_Width"],d["m_Height"];st=d['m_StreamData']
 with (data/st['path']).open('rb') as stream:
  stream.seek(st['offset']);a=stream.read(st['size'])
 rgba=np.frombuffer(tc.decode_bc1(a,width,height),np.uint8).reshape(height,width,4)
 x,y,w,h=np.rint(np.array(list(props['_MainTex_US_ATLAS'].values()))*[width,height,width,height]).astype(int)
 trim=list(props['_MainTex_US_ATLAS_ST'].values())
 # BC1 atlases pack the greyscale mask in B. Restore trimmed borders.
 W,H=round(w/trim[2]),round(h/trim[3]);i,k=round(W*trim[0]),round(H*trim[1])
 result=np.zeros((H,W),np.uint8)
 result[k:k+h,i:i+w]=rgba[y:y+h,x:x+w,0]
 out.extend(struct.pack('<II',W,H)+result.tobytes())
 records.append(dict(renderer=rid,material=mat,tex=j,source=fid,sha256=sha(a),rect=list(map(int,[x,y,w,h])),trim=trim,color=props['_Color']))
 print(mat,j,W,H)
(base/'ori-hud.bin').write_bytes(out)
(base/'hud-sources.json').write_text(json.dumps(dict(sha256=sha(out),masks=records),indent=2),'utf-8')
