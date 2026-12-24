import reader as R,os
from reader import *
ff=os.environ.get("LVL",'level272')
b,ids,ex=archive(ff)
def obj(i,f=ff):return raw(f,i)
baseident=R.ident
def ident(i,f=ff):return baseident(i,f)
R.obj=obj;R.ident=ident;R.ids=ids
def info(g):
 return ' '.join((f'{ids[x][2]}:{x}' if ids[x][2]!=114 else f'{ident(x).split(":")[0]}:{x}[{len(obj(x))}]') for x in components(g)[1:])
def ls(i,lev=2):
 for l,g in below(i):
  if l<=lev:print(' '*l,g,ident(g),info(g))
def find(n):
 return [i for i,(s,l,k) in ids.items()if k==1 and n.lower() in ident(i).lower()]
def unpack(i,start=28,stop=None):
 a=obj(i)
 for x in range(start,min(len(a),stop or len(a)),4):
  if x+4>len(a):break
  n=u(a,x);f=uf('<f',a,x)[0]
  v=''
  if x+12<=len(a)and n<len(ex) and not u(a,x+8) and u(a,x+4):
   try:v=ident(u(a,x+4),ex[n])
   except:pass
  print(x, n if not 1e-8<abs(f)<1e7 else round(f,5),v[:75])
if __name__=='__main__':
 print(path(5574))
 ls(5574,3)
 for name in ['oriGetAbilityTimeline','abilityTree','getAbility','AbilityTreeAbsorb']:
  for g in find(name):
   if ident(g)==name or name=='AbilityTreeAbsorb':print(g,path(g),info(g))
 qa=Path(os.environ['QA'])
 with open(qa/'tree.txt','w',encoding='utf8')as a:
  for l,g in below(5574):
   print(' '*l,g,ident(g),info(g),file=a)

