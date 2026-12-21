from PIL import Image,ImageDraw,ImageFilter
import random, math
from pathlib import Path
P=Path(__file__).resolve().parent
for key,base,n,dark in [('robe',178,8500,69),('hat',154,8000,61),('skin',217,3600,138),('beard',228,7300,114),('dark',84,6000,30),('light',199,6700,95),('staff',151,8500,55)]:
 rnd=random.Random('archivist-'+key); S=512
 im=Image.effect_noise((S,S),2.5).point(lambda v: max(0,min(255,round(v-128+base)))); d=ImageDraw.Draw(im)
 for i in range(round(n*.66)):
  x,y=rnd.randrange(S),rnd.randrange(S)
  angle=rnd.gauss(-math.pi*.28,0.23) if key!='staff' else rnd.gauss(math.pi/2,.13)
  if key in ('robe','dark','hat') and rnd.random()<.16: angle=rnd.gauss(math.pi*.23,.15)
  length=rnd.randrange(3,12 if key!='beard' else 17)
  c=rnd.randint(dark,base-17)
  d.line((x,y,x+math.cos(angle)*length,y+math.sin(angle)*length),fill=c,width=1)
 im.filter(ImageFilter.GaussianBlur(.18)).convert('RGB').save(P/f'{key}-pencil.jpg',quality=88,optimize=True,subsampling=0)
