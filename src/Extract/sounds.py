from pathlib import Path
import os, re, sys, subprocess as sp, struct, json, shutil, hashlib, wave, concurrent.futures
import numpy as np
base=Path(__file__).resolve().parent
qa=base
banks=Path(os.environ['DATA'])/'StreamingAssets/Audio/GeneratedSoundBanks/Windows'
cli=qa/'vgmstream/vgmstream-cli.exe'
def extract(a):
 wav=qa/'wav'/('%s.wav'%a['id'])
 if not wav.exists():
  line=sp.check_output([qa/'vgmstream/vgmstream-cli.exe','-i','-o',wav,'-s',str(a['index']),banks/a['bank']])
  assert b'stream name: '+str(a['id']).encode() in line,(a,line)
 with wave.open(str(wav),'rb') as w:
  assert w.getsampwidth()==2
  return w.getframerate(),np.frombuffer(w.readframes(w.getnframes()),'<i2').reshape(-1,w.getnchannels()).astype(np.float32)/32768
def build():
 plan=json.loads((qa/'cues.json').read_text('utf8'))
 used={a['id']:a for e in plan.values() for v in e['variants'] for a in v}
 (qa/'wav').mkdir(exist_ok=True)
 with concurrent.futures.ThreadPoolExecutor(5)as pool:
  pcm=dict(zip(used,pool.map(extract,used.values())))
 output=bytearray(b'OriSFX50'+struct.pack('<i',len(plan)))
 for n,meta in plan.items():
  variants=meta['variants'];loop=meta['loop']
  output.extend(struct.pack('<B',len(n))+n.encode('ascii')+struct.pack('<BB',loop,len(variants)))
  lengths=[]
  for seq in variants:
   rate=max(pcm[a['id']][0]for a in seq)
   channels=max(pcm[a['id']][1].shape[1]for a in seq)
   count=max(round((len(pcm[a['id']][1])/pcm[a['id']][0]+(0 if loop else a['delay']))*rate) for a in seq)
   mix=np.zeros((count,channels),np.float32)
   for a in seq:
    sr,x=pcm[a['id']]
    if sr!=rate:
     t=np.arange(round(len(x)*rate/sr))*sr/rate
     x=np.stack([np.interp(t,np.arange(len(x)),y) for y in x.T],1)
    start=0 if loop else round(a['delay']*rate)
    m=min(len(x),count-start)
    mix[start:start+m]+=x[:m]*10**(a['dB']/20)
   length=len(mix)/rate
   peak=np.max(np.abs(mix))
   block=rate//16
   rms=max(np.sqrt(np.mean(x*x))for x in np.array_split(mix,max(1,len(mix)//block)))
   if peak<.0001:raise ValueError((n,seq,'silent'))
   mix*=min(.9/peak,.158/rms)
   if loop:
    # Equal power crossfade for Wwise event loops with different layer lengths.
    k=min(len(mix)//12,round(rate*.024));theta=np.linspace(0,np.pi/2,k)[:,None]
    mix[-k:]=mix[-k:]*np.cos(theta)+mix[:k]*np.sin(theta)
    mix=mix[k:]
   else:
    k=min(len(mix)//8,rate//150)
    mix[-k:]*=np.linspace(1,0,k)[:,None]
   buf=np.rint(np.clip(mix,-.98,.98)*32767).astype('<i2').tobytes()
   output.extend(struct.pack('<ibi',rate,channels,len(mix))+buf)
   lengths.append(round(length,3))
  meta['durations']=lengths

 (base/'ori-sfx.bin').write_bytes(output)
 print('sounds',len(used),len(plan),len(output))
build()

audio=banks
subprocess=sp
sounds=[(1842,930644203),(884,443444257),(962,487680541),(0,259656296),(0,209935954),(0,996450393),(0,210930359)]
with open('sound90.bin','wb')as out:
 for j,(index,mid) in enumerate(sounds):
  f=qa/f'track{j}.wav'
  args=['-s',str(index),audio/'persistent.bnk']if index else[audio/f'{mid}.wem']
  if index:assert str(mid) in str(subprocess.check_output([cli,'-m',*args]))
  subprocess.run([cli,'-i','-o',f,*args],stdout=subprocess.DEVNULL,check=True)
  with wave.open(str(f))as a:
   assert a.getsampwidth()==2
   n,c,h=a.getnframes(),a.getnchannels(),a.getframerate()
   print(mid,n,c,h,round(n/h,2))
   out.write(struct.pack('<iii',n,c,h));out.write(a.readframes(n))


bank=banks/'musicCommon.bnk'
with open('cell-audio93.bin','wb')as fw:
    for idx,mid,gain in [(114,421660705,-8),(216,793651298,-5),(262,975719659,0),(93,315804430,-3),(239,882335750,0)]:
        args=['-s',str(idx),bank]
        assert str(mid) in str(subprocess.check_output([cli,'-m',*args]))
        f=qa/f'{mid}.wav'
        subprocess.run([cli,'-i','-o',f,*args],stdout=subprocess.DEVNULL,check=True)
        with wave.open(str(f))as a:
            assert a.getsampwidth()==2
            n,c,h=a.getnframes(),a.getnchannels(),a.getframerate()
            print(mid,n,c,h,round(n/h,3))
            fw.write(struct.pack('<iiif',n,c,h,10**(gain/20)));fw.write(a.readframes(n))
        f.unlink()
