from reader import *
import lz4.block
@functools.lru_cache(None)
def compiled(file,oid):
 s=readunity(oid,file);b=lz4.block.decompress(bytes(s['compressedBlob']),uncompressed_size=s['decompressedLengths'][0])
 return b
count=0
for nm in ['moon45','ritual92','cell93']:
 layout=Path(nm+'.vfx').read_bytes();pos=0
 with open(nm+'.bin','wb') as dst:
  for p,file,oid,idx,size in json.loads(Path(nm+'.idx').read_text('ascii')):
   if idx is not None:
    b=compiled(file,oid);o,l=uf('<II',b,4+idx*8);start=b.index(b'DXBC',o,o+l)
    assert u(b,start+24)==size and start+size<=o+l
    rawdata=b[start:start+size]
   else:
    d=readunity(oid,file);st=d['m_StreamData']
    if st['size']:
     assert st['size']==size
     with (data/st['path']).open('rb') as fp:fp.seek(st['offset']);rawdata=fp.read(size)
    else:rawdata=bytes(d['image data'])
   assert len(rawdata)==size
   dst.write(layout[pos:p]);dst.write(rawdata);pos=p;count+=size
  dst.write(layout[pos:])
print('DXBC and textures',count)
with (data/'sharedassets1.assets.resS').open('rb') as r:
 r.seek(712944384);Path('ori-compass.bin').write_bytes(r.read(512*512))

