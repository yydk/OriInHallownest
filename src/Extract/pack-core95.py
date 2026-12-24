"""Copy original complete pickup mip data, without encoding a screenshot."""
from pathlib import Path
from reader import data,readunity,ident
import hashlib,json,struct
src='sharedassets1.assets'
ids=[283,190]
def pack(items):
    output=bytearray(b'OriCore5')
    info=[]
    for i in items:
        m=readunity(i,src)
        w,h,fmt=m['m_Width'],m['m_Height'],m['m_TextureFormat']
        assert fmt==12 and w==h and w<=512
        ref=m['m_StreamData']
        if ref['size']:
            with (data/ref['path']).open('rb') as stream:
                stream.seek(ref['offset'])
                pixels=stream.read(w*h)
        else:pixels=bytes(m['image data'])[:w*h]
        assert len(pixels)==w*h
        output.extend(struct.pack('<ii',i,w))
        output.extend(pixels)
        info.append(dict(file=src,id=i,name=ident(i,src),format=fmt,width=w,height=h,sha256=hashlib.sha256(pixels).hexdigest()))
    return bytes(output),dict(textures=info,sha256=hashlib.sha256(output).hexdigest())
if __name__=='__main__':
    blob,meta=pack(ids)
    Path('core95.bin').write_bytes(blob)
    Path('core95-sources.json').write_text(json.dumps(meta,indent=2),'utf8')
    print(meta)
