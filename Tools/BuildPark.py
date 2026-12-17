import sys,math,json,xml.etree.ElementTree as ET, numpy as np,mapbox_earcut as ear
from shapely.geometry import Polygon,LineString,Point
from shapely.ops import unary_union
r=ET.parse(sys.argv[1])
nodes={n.get('id'):((float(n.get('lon'))-130.376)*92840,(float(n.get('lat'))-33.585)*110918) for n in r.findall('node')}
ways={w.get('id'):[nodes[n.get('ref')] for n in w.findall('nd')] for w in r.findall('way')}
water=Polygon(ways['33041300'],[ways[k] for k in ['493424051','23303818','507524049','493424054']]).buffer(0)
park=Polygon(ways['23344558']).buffer(0)
print(park.bounds,water.bounds,water.area)
roads=[]
for w in r.findall('way'):
 t={n.get('k'):n.get('v') for n in w.findall('tag')}
 if t.get('highway') not in ('footway','pedestrian','path','cycleway','steps') or t.get('access')=='private' or t.get('area')=='yes':continue
 l=LineString(ways[w.get('id')]).intersection(park)
 if l.length>1:roads.append(l)
paths=unary_union([l.buffer(1.75,quad_segs=2) for l in roads]).simplify(.23)
print(len(roads),paths.area)
def polygons(p):
 return list(p.geoms) if hasattr(p,'geoms') else [p]
def mesh(shape):
 verts=[]; inds=[]
 for p in polygons(shape):
  if p.area<.1: continue
  rings=[np.array(k.coords)[:-1] for k in [p.exterior,*p.interiors]]
  a=np.vstack(rings)
  ix=ear.triangulate_float64(a,np.cumsum([len(k) for k in rings],dtype=np.uint32)).reshape((-1,3))
  inds.extend((ix[:,::-1]+len(verts)//2).flatten().tolist())
  verts+=a.round(3).flatten().tolist()
 return dict(points=verts,indices=inds)
print([(round(p.area),tuple(round(v) for v in p.bounds)) for p in sorted(polygons(paths),key=lambda p:-p.area)[:3]])
from shapely.ops import nearest_points
spawn=nearest_points(Point(55,330),max(polygons(paths),key=lambda p:p.area))[1]
print(spawn)
import shapely,random
valid=max(polygons(paths),key=lambda p:p.area)
def near(x,y):
 p=nearest_points(Point(x,y),valid.buffer(-.85))[1]
 return [round(p.x),round(p.y)]
stops=[near(30,430),near(10,300),near(35,150),near(60,-180)]
print(stops)
xx,zz=np.meshgrid(np.arange(-270,430),np.arange(-320,580))
mask=shapely.contains_xy(valid.buffer(.45),xx,zz)
import base64
for x,z in stops:assert mask[z+320,x+270]
rng=random.Random(57)
trees=[]
land=park.difference(water.buffer(1)).difference(paths.buffer(2))
for i in range(1900):
 x,z=rng.randrange(-240,350),rng.randrange(-270,530)
 if land.contains(Point(x,z)):trees.extend([x,z])
 if len(trees)>=480:break
data=dict(land=mesh(park),lake=mesh(water),road=mesh(paths),stops=sum(stops,[]),trees=trees,walk=base64.b64encode(np.packbits(mask.flatten(),bitorder='little')).decode())
print(len(data['road']['points']),len(trees))
open('Assets/Harbor/Resources/Ohori.json','w').write(json.dumps(data,separators=(',',':')))
