import os,sys,time,subprocess,runpy,json,traceback,hashlib,contextlib,threading
from pathlib import Path
D=Path(__file__).resolve().parent
os.chdir(D)
source=Path(sys.argv[1]).resolve()
assert source.name=='oriwotw_Data' and source.is_dir() and (source/'sharedassets1.assets').is_file()
assert not D.is_relative_to(source.parent) and not source.is_relative_to(D)
def protect(event,args):
 if event=='open' and not isinstance(args[0],int):
  p,mode,flags=args
  if flags & (os.O_WRONLY|os.O_RDWR|os.O_CREAT|os.O_TRUNC|os.O_APPEND):
   if p!=os.devnull and not Path(os.fsdecode(p)).resolve().is_relative_to(D):raise PermissionError(p)
 if event in ('os.mkdir','os.remove','os.rmdir','os.rename','os.replace'):
  for p in args[:2 if event in ('os.rename','os.replace') else 1]:
   if not Path(os.fsdecode(p)).resolve().is_relative_to(D):raise PermissionError(p)
sys.addaudithook(protect)
os.environ.update(ORI=str(D),Q=str(D),WORK=str(D),QA=str(D),DATA=str(source),TEMP=str(D),TMP=str(D),OPENBLAS_NUM_THREADS='1',PYTHONUTF8='1',PYTHONDONTWRITEBYTECODE='1',NODE_OPTIONS='',NODE_PATH='')
timings={}
def report(msg):print('> '+msg,flush=True)
def stage(name,func):
 now=time.perf_counter()
 with (D/'build.log').open('a',encoding='utf8') as log,contextlib.redirect_stdout(log):func()
 timings[name]=round(time.perf_counter()-now,3)
 report(f'{name} {timings[name]:.3f}s')
def run(name):
 if name.endswith('.cjs'):
  subprocess.run([D/'node.exe',name],check=True,stdout=sys.stdout)
 else:runpy.run_path(str(D/name),run_name='__main__')
def batch(*files):return lambda:[run(n)for n in files]
def verify():
 expected=json.loads(Path('expected.json').read_text('utf8'))
 for name,digest in expected.items():
  if name in ('Moon45.native','cell-hud93.bin'):continue
  with (D/name).open('rb')as fp:actual=hashlib.file_digest(fp,'sha256').hexdigest()
  if actual!=digest:raise ValueError('Mismatched asset '+name+' '+actual)
def main():
 start=time.perf_counter()
 with (D/'sound.log').open('w',encoding='utf8')as f:
  worker=subprocess.Popen([sys.executable,'-B','sounds.py'],stdout=f,stderr=subprocess.STDOUT)
  def waitworker():
   worker.wait();timings['sound_total']=round(time.perf_counter()-start,3)
  t=threading.Thread(target=waitworker);t.start()
  try:
   report('motion')
   stage('motion',batch('body.py','feather.py','pose.cjs','gear.cjs','sword.cjs'))
   report('icons')
   stage('icons',batch('kit.py','wisp.py','bake_light.py','hud50.py','shards.py','pack-core95.py'))
   report('meters')
   stage('meters',batch('meters.py'))
   report('effects')
   stage('effects',batch('effects.py','pack-tree90.py'))
  finally:
   report('audio');t.join()
  if worker.returncode:
   raise ValueError('Wwise decode failed')
 report('verify')
 stage('verify',verify)
 timings['total']=round(time.perf_counter()-start,3)
 Path('runtime.json').write_text(json.dumps(timings,indent=1),'ascii')
 report(json.dumps(timings))
if __name__=='__main__':main()

