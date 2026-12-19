import bpy, math, random
from mathutils import Vector, Quaternion, Matrix
from math import sin,cos,pi
from pathlib import Path
P=Path(__file__).resolve().parent
bpy.ops.object.select_all(action='SELECT');bpy.ops.object.delete(use_global=False)
rng=random.Random(16)
def shade(name, val, tex=False):
 m=bpy.data.materials.new(name);m.diffuse_color=(val,val,val,1);m.use_nodes=True
 bs=m.node_tree.nodes.get('Principled BSDF');bs.inputs['Base Color'].default_value=(val,val,val,1)
 bs.inputs['Roughness'].default_value=1;bs.inputs['Specular IOR Level'].default_value=.1
 if tex:
  t=m.node_tree.nodes.new('ShaderNodeTexImage');t.image=bpy.data.images.load(str(P/f'{name}-pencil.jpg'));t.image.pack()
  m.node_tree.links.new(t.outputs['Color'],bs.inputs['Base Color'])
 return m
mat={n:shade(n,g,True) for n,g in [('robe',.4),('hat',.3),('skin',.7),('beard',.8),('dark',.1),('light',.6),('staff',.28)]}
mat['ink']=shade('Graphite in creases',.042);mat['edge']=shade('Graphite line',.19);mat['pupil']=shade('Eye graphite',.021);mat['paper']=shade('Eye highlight',.88)
bones={
'Root':((0,0,.03),(0,0,.25),None),
'Spine':((0,0,1.08),(0,0,1.70),'Root'),
'Head':((0,0,1.67),(0,0,2.12),'Spine'),
'Upper.Wave':((.27,0,1.57),(.48,-.015,1.32),'Spine'),
'Fore.Wave':((.48,-.015,1.32),(.57,-.18,1.13),'Upper.Wave'),
'Hand.Wave':((.57,-.18,1.13),(.61,-.25,1.03),'Fore.Wave'),
'Upper.Staff':((-.27,0,1.57),(-.45,-.01,1.31),'Spine'),
'Fore.Staff':((-.45,-.01,1.31),(-.58,-.26,1.35),'Upper.Staff'),
'Hand.Staff':((-.58,-.26,1.35),(-.69,-.29,1.35),'Fore.Staff'),
}
arm=bpy.data.armatures.new('Archivist bones'); rig=bpy.data.objects.new('Archivist',arm);bpy.context.collection.objects.link(rig);bpy.context.view_layer.objects.active=rig;rig.select_set(True)
bpy.ops.object.mode_set(mode='EDIT')
for name,(a,b,p) in bones.items():
 eb=arm.edit_bones.new(name);eb.head=a;eb.tail=b
 if p: eb.parent=arm.edit_bones[p]
bpy.ops.object.mode_set(mode='OBJECT')
def skin(o,b):
    names={b} if isinstance(b,str) else set(n for pairs in b for n,w in pairs)
    gs={n:o.vertex_groups.new(name=n) for n in sorted(names)}
    if isinstance(b,str):gs[b].add(list(range(len(o.data.vertices))),1,'REPLACE')
    else:
      for i,pairs in enumerate(b):
       for n,w in pairs:
        if w>0:gs[n].add([i],w,'REPLACE')
    mo=o.modifiers.new('Archivist skin','ARMATURE');mo.object=rig;o.parent=rig
def surface(name,rings,ms,bone,fin=True):
    R=len(rings);N=len(rings[0]);v=[p for r in rings for p in r]
    faces=[(i*N+j,i*N+(j+1)%N,(i+1)*N+(j+1)%N,(i+1)*N+j) for i in range(R-1) for j in range(N)]
    if fin: faces+=[tuple(range(N-1,-1,-1)),tuple(range((R-1)*N,R*N))]
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(v,[],faces);mesh.update()
    o=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(o);mesh.materials.append(mat[ms]);u=mesh.uv_layers.new(name='Pencil UV')
    for f in mesh.polygons:
      f.use_smooth=True
      for li in f.loop_indices:
       vi=mesh.loops[li].vertex_index; j=vi%N
       if j==0 and f.index<R*N-N and f.index%N==N-1:j=N
       u.data[li].uv=(j/N,(vi//N)/(R-1))
    skin(o,bone);return o
def circ(n=72): return [2*pi*i/n for i in range(n)]
def profile(name,rows,ms,bone,n=72):
  return surface(name,[[(cx+rx*cos(a),cy+ry*sin(a),z) for a in circ(n)] for z,cx,cy,rx,ry in rows],ms,bone)
def ball(name,p,s,ms,b,rotation=0):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=16,location=p)
    o=bpy.context.object;o.name=name;o.scale=s;o.rotation_euler[0]=rotation
    bpy.ops.object.transform_apply(location=True,rotation=True,scale=True);o.data.materials.append(mat[ms])
    for f in o.data.polygons:f.use_smooth=True
    o.data.uv_layers.active.name='Pencil UV'
    skin(o,b);o.select_set(False);return o
def ga(a,c,w):
    return math.exp(-(math.atan2(sin(a-c),cos(a-c))/w)**2)
def tube(name,pts,rs,ms,bone,n=12,flatten=1):
   C=[Vector(x) for x in pts]; rings=[]
   for i,(c,r) in enumerate(zip(C,rs)):
    t=(C[min(i+1,len(C)-1)]-C[max(i-1,0)]).normalized()
    s=Vector((0,1,0))
    if abs(t.dot(s))>.96:s=Vector((1,0,0))
    q=t.cross(s).normalized();w=t.cross(q).normalized()
    rings.append([tuple(c+r*(cos(a)*q+sin(a)*w*flatten)) for a in circ(n)])
   return surface(name,rings,ms,bone)
def line(name,pts,r,ms,b,n=6):
  return tube(name,pts,[r]*(len(pts)-1)+[r*.35],ms,b,n)
# Hand-pleated wool robe: changing fold amplitude and direction down the body.
rows=[(.095,.49,.255),(.135,.49,.252),(.25,.455,.238),(.44,.41,.22),(.68,.36,.21),(.91,.323,.203),(1.13,.287,.195),(1.26,.31,.195),(1.42,.335,.196),(1.53,.355,.173),(1.62,.25,.151),(1.69,.108,.09)]
def robe_pt(z,rx,ry,a,ofs=0):
  p=(1.71-z)/1.62
  fold=(1-.69*math.exp(-((z-1.135)/.11)**2))*(.019+.034*p)*(.65*sin(11*a+.48*p)+.32*sin(17*a-1.5*p)+.27*cos(7*a-2*p))
  hem=.019*p**4*cos(6*a)+.016*p**5*sin(3*a)
  return ((rx+fold+ofs)*cos(a),(ry+fold+ofs)*sin(a)+.025*p,z+hem)
robe_rings=[]; robe_w=[]
for z,rx,ry in rows:
  ww=max(0,min(1,(z-.68)/.52))
  robe_rings.append([robe_pt(z,rx,ry,a) for a in circ(100)]);robe_w +=[[('Root',1-ww),('Spine',ww)]]*100
surface('Wool robe — irregular pleats and hem',robe_rings,'robe',robe_w)
for i,a in enumerate([-2.79,-2.5,-2.25,-1.97,-1.53,-1.04,-.76,-.48,-.24,.37,1.13,2.04,2.63]):
  inds=[range(1,7),range(3,8),range(1,5)][i%3]; pts=[robe_pt(*rows[j],a+.045*sin(j*.43+i),ofs=.003) for j in inds]
  w=[]
  for j in inds:
   ww=max(0,min(1,(rows[j][0]-.68)/.52));w.extend([[('Root',1-ww),('Spine',ww)]]*6)
  line('Fold accent '+str(i),pts,.0035 if i%3 else .005,'edge',w)
ball('Left, plain leathern shoe',(-.175,-.135,.074),(.139,.219,.075),'dark','Root',.02)
ball('Right, plain leathern shoe',(.172,-.14,.072),(.123,.208,.071),'dark','Root',.045)
# Belt has a folded sash with a plain antique clasp.
profile('Leather waist belt',[(1.093,0,0,.302,.211),(1.106,0,0,.311,.220),(1.166,0,0,.312,.221),(1.177,0,0,.305,.211)],'dark','Spine')
ball('Plain worked belt clasp',(0,-.229,1.133),(.078,.023,.050),'light','Spine')
ball('Recess in clasp',(0,-.245,1.133),(.048,.009,.027),'dark','Spine')
line('Clasp pin',[(-.03,-.253,1.135),(.052,-.254,1.128)],.006,'light','Spine')
# Mantle with stitched edges and clasp.
surface('Short weathered shoulder mantle',[
 [(rx*cos(a),ry*sin(a)-.007,z if i>0 else z-.11*ga(a,-pi/2,.36)+.026*cos(6*a)) for a in circ()]
 for i,(rx,ry,z) in enumerate([(.394,.221,1.47),(.402,.225,1.491),(.337,.201,1.614),(.183,.118,1.685),(.109,.088,1.706)])],'dark','Spine',False)
for i,s in enumerate([1,-1]):
 line('Mantle edge '+str(i),[(s*.021,-.225,1.363),(s*.073,-.222,1.407),(s*.135,-.207,1.461),(s*.214,-.181,1.482),(s*.275,-.139,1.493)],.005,'light','Spine')
ball('Oval travel cloak clasp',(0,-.228,1.465),(.032,.014,.031),'light','Spine')
# Skin-weighted seam-free sleeves, with multi-joint elbow transition.
for side in ('Wave','Staff'):
 U,F,H=[n+'.'+side for n in ('Upper','Fore','Hand')];a,b=map(Vector,bones[U][:2]);c=Vector(bones[F][1])
 centers=[a+Vector((-.065 if side=='Wave' else .065,0,-.024)),a.lerp(b,.25),a.lerp(b,.54),a.lerp(b,.82),b,b.lerp(c,.15),b.lerp(c,.38),b.lerp(c,.75),b.lerp(c,.96),c]
 rs=[.096,.120,.113,.095,.092,.095,.103,.116,.112,.099]
 values=[0,0,0,.15,.5,.85,1,1,1,1]
 w=[[(U,1-g),(F,g)] for g in values for _ in range(36)]
 tube('Blended cloth sleeve '+side,centers,rs,'robe',w,36,.87)
 for j in range(2):
  v=b.lerp(c,.85+j*.125);k=b.lerp(c,.9+j*.09)
  tube('Turned cuff '+side+str(j),[v,k],[.119-.012*j,.116-.010*j],'dark' if j==0 else 'light',F,32,.88)
# Head: high brow, pronounced aquiline bridge, short beard hatching.
ball('Neck',(0,.006,1.711),(.079,.081,.105),'skin','Head')
ball('Face',(0,-.02,1.895),(.143,.123,.187),'skin','Head',-.05)
for i,s in enumerate([1,-1]):
 ball('Ear '+str(i),(s*.141,-.018,1.867),(.039,.022,.055),'skin','Head')
 ball('Cheek '+str(i),(s*.071,-.099,1.862),(.068,.057,.067),'skin','Head')
 ball('Orbital shadow '+str(i),(s*.059,-.127,1.925),(.051,.023,.025),'edge','Head',.02)
 ball('Eye '+str(i),(s*.054,-.143,1.924),(.032,.012,.009),'paper','Head')
 ball('Iris '+str(i),(s*.053,-.154,1.924),(.011,.004,.010),'pupil','Head')
 line('Silver eyebrow '+str(i),[(s*.022,-.149,1.944),(s*.052,-.155,1.953),(s*.083,-.144,1.951),(s*.102,-.132,1.939)],.012,'beard','Head')
 line('Eye crease '+str(i),[(s*.075,-.145,1.899),(s*.10,-.139,1.903),(s*.116,-.124,1.913)],.0029,'edge','Head')
ball('Nose bridge',(0,-.152,1.902),(.032,.042,.069),'skin','Head',-.27)
ball('Hawk nose tip',(0,-.199,1.885),(.040,.042,.030),'skin','Head')
for s in (1,-1):ball('Nostril '+str(s),(s*.026,-.211,1.871),(.012,.007,.006),'edge','Head')
rowsB=[(1.374,.046,-.188,.009,.009),(1.409,.036,-.194,.039,.023),(1.474,.010,-.180,.078,.039),(1.54,-.003,-.161,.107,.049),(1.613,-.002,-.136,.130,.062),(1.689,.002,-.116,.144,.064),(1.768,0,-.091,.145,.073),(1.832,0,-.077,.135,.072)]
def beard(z,cx,cy,rx,ry,a,ex=0):
 pl=.006*cos(10*a+9*z)+.005*sin(18*a+10*z)
 return (cx+(rx+pl+ex)*cos(a),cy+(ry+pl+ex)*sin(a),z)
surface('Beard with curling tip',[[beard(*r,a) for a in circ()] for r in rowsB],'beard','Head')
for j in range(22):
  d=-pi+j*pi/21
  hi=7-rng.randrange(0,2);lo=rng.randrange(0,4)
  line('Beard strand accent '+str(j),[beard(*rowsB[i],d+.24*sin(i*.83+j*.24)+.08*cos(i*1.23+j),ex=.004) for i in range(lo,hi+1)],rng.uniform(.0020,.0033),'edge','Head')
for i,s in enumerate((1,-1)):
 tube('Swept moustache '+str(i),[(0,-.187,1.833),(s*.042,-.174,1.833),(s*.077,-.159,1.815),(s*.098,-.150,1.79),(s*.118,-.141,1.785)],[.013,.025,.022,.011,.003],'beard','Head',18,.66)
 line('Mouth graphite '+str(i),[(0,-.168,1.802),(s*.04,-.169,1.802),(s*.068,-.161,1.792)],.004,'ink','Head')
 for j in range(3):
  d=j*.012
  line('Long temple lock '+str(i)+str(j),[(s*(.132+d),.001,1.998),(s*(.153+d),.017,1.884),(s*(.164+d),-.009,1.778),(s*(.146+d),-.031,1.690)],.020-j*.004,'beard','Head')
# Broad brim with pinched rise and sag; its underside is shaded, not colored.
def hp(a,r,z):
    return (r*cos(a),r*.74*sin(a)+.022,z+.028*cos(a+.7)*(r/.46)**2+.047*sin(2*a+.70)*(r/.46)**2)
surface('Rolled, asymmetrical wide brim',[[hp(a,r,z) for a in circ(100)] for r,z in [(.155,2.086),(.282,2.079),(.421,2.052),(.449,2.058),(.453,2.066),(.445,2.073),(.413,2.068),(.285,2.093),(.154,2.105)]],'hat','Head',False)
line('Rolled hat edge',[hp(a,.45,2.065) for a in circ(100)+[0]],.006,'edge','Head')
hat=[(2.076,0,.025,.239,.184),(2.109,0,.025,.238,.183),(2.165,-.009,.029,.224,.163),(2.245,-.025,.034,.195,.146),(2.340,-.041,.051,.160,.116),(2.427,-.042,.058,.124,.096),(2.515,-.035,.068,.097,.078),(2.596,-.007,.072,.071,.060),(2.671,.038,.041,.051,.044),(2.722,.105,.023,.035,.033),(2.728,.161,.009,.024,.024),(2.709,.206,-.012,.013,.013),(2.682,.231,-.028,.005,.006)]
def hatpt(r,a,ofs=0):
 z,cx,cy,rx,ry=r
 f=max(.1,1-(z-2.09)/.65)*(.016*sin(5*a+z*8)+.013*cos(3*a-10*z))
 return (cx+(rx+f+ofs)*cos(a),cy+(ry+f+ofs)*sin(a),z+.018*sin(4*a+1.1*z)*max(.1,(2.73-z)/.65))
surface('Folded pointed travelling hat',[[hatpt(r,a) for a in circ()] for r in hat],'hat','Head')
surface('Weathered hat band',[[hatpt(r,a,.008) for a in circ()] for r in [(2.089,0,.025,.239,.184),hat[1],hat[2],(2.177,-.011,.03,.221,.161)]],'dark','Head',False)
for j in range(26):
 a=(j+0.5)*2*pi/26
 line('Hat band stitch '+str(j),[hatpt((2.12,-.001,.025,.237,.181),a-.032,.011),hatpt((2.12,-.001,.025,.237,.181),a+.032,.011)],.0024,'light','Head')
for i,a in enumerate([-.35,-.9,-1.48,-2,-2.51,2.8,2.1,1.39]):
 line('Hat pencil seam '+str(i),[hatpt(hat[j],a+.12*sin(j*.58+i),.004) for j in range(2+(i%2),9+(i%3))],.003,'edge','Head')
# Hands and grounded gnarled walking staff; palm plane remains visible during Wave.
def hand_stuff():
  H='Hand.Wave';g=Vector(bones[H][0]);d=(Vector(bones[H][1])-g).normalized();q=d.cross(Vector((0,-1,0))).normalized()
  def hp(u,v,dep=0): return g+d*u+q*v+Vector((0,dep,0))
  ball('Wave palm',hp(.050,0),(.044,.033,.060),'skin',H,.53)
  for j,(off,L) in enumerate([(-.032,.072),(-.010,.089),(.013,.083),(.033,.065)]):
   pts=[hp(.08,off),hp(.112,off*1.12,-.011),hp(.088+L,off*1.28,-.017),hp(.099+L,off*1.29,-.018)]
   tube('Wave finger '+str(j),pts,[.013,.012,.009,.005],'skin',H,12,.86)
  tube('Wave thumb',[hp(.031,-.027),hp(.042,-.055,-.008),hp(.076,-.067,-.02),hp(.094,-.065,-.027)],[.017,.015,.010,.005],'skin',H)
  H='Hand.Staff';ball('Closed hand on staff',(-.655,-.286,1.349),(.055,.049,.058),'skin',H,-.06)
  for j in range(4):
   z=1.378-.018*j
   tube('Staff grip digit '+str(j),[(-.634,-.311,z),(-.662,-.328,z),(-.694,-.321,z),(-.697,-.287,z)],[.013,.012,.011,.008],'skin',H,12)
hand_stuff()
staff=[(-.695,-.298,.082),(-.698,-.312,.25),(-.693,-.295,.46),(-.675,-.304,.78),(-.685,-.283,1.067),(-.692,-.280,1.347),(-.686,-.27,1.527),(-.662,-.265,1.69),(-.688,-.243,1.851),(-.735,-.239,1.966),(-.812,-.225,2.041),(-.862,-.207,2.02),(-.881,-.203,1.971),(-.834,-.209,1.95)]
tube('Knotty walking staff',staff,[.016,.021,.023,.025,.025,.025,.028,.031,.041,.041,.034,.025,.017,.006],'staff','Root',18)
for i in range(7):
 z=1.27+i*.018
 tube('Staff handle wind '+str(i),[(-.691,-.28,z),(-.69,-.28,z+.009)],[.030,.030],'dark','Root',16)
for j,n in enumerate([-pi/2,-pi*.23,-pi*.77,pi*.15]):
 line('Wood grain '+str(j),[(x+.024*cos(n+.18*sin(z*10+j)),y+.024*sin(n+.18*sin(z*10+j)),z) for x,y,z in staff[2:9]],.0026,'ink','Root')
# Produce two named NLA tracks, one reusable rig. Bone poses computed in rest world space.
bpy.context.scene.render.fps=30
rig.animation_data_create()
def pose(name,angle=(0,0,0), target=None):
 pb=rig.pose.bones[name]; pb.rotation_mode='QUATERNION'
 if target is not None:
  loc=(pb.bone.matrix_local.to_3x3().inverted()@Vector(target)).normalized()
  pb.rotation_quaternion=Vector((0,1,0)).rotation_difference(loc)
 else:
  from mathutils import Euler
  pb.rotation_quaternion=Euler(angle).to_quaternion()
def keys(f,w=0,beat=0,breath=0):
 pose('Spine',(0,.018*breath,-.017*breath))
 pose('Head',(.023*breath,.055*breath+.075*w,-.036*breath))
 # Deflections expressed in rest-space before inheritance. The elbow bends substantially as it rises.
 U='Upper.Wave'; F='Fore.Wave'; H='Hand.Wave'
 a,b=map(Vector,bones[U][:2]); rU=(b-a).normalized()
 a,b=map(Vector,bones[F][:2]); rF=(b-a).normalized()
 u=rU.lerp(Vector((.92,-.17,.27)).normalized(),w).normalized()
 q=rU.rotation_difference(u)
 world=q@rF
 fworld=world.lerp(Vector((.14+beat*.28,-.27,.95)).normalized(),w).normalized()
 pose(U,target=u)
 pose(F,target=q.inverted()@fworld)
 pose(H,(beat*w*.22,0,beat*w*.17))
 for n in bones:
  rig.pose.bones[n].keyframe_insert('rotation_quaternion',frame=f,group=n)
def action(name,points):
 ac=bpy.data.actions.new(name);rig.animation_data.action=ac
 for p in points:keys(*p)
 for fc in ac.fcurves:
  for k in fc.keyframe_points:k.handle_left_type='AUTO_CLAMPED';k.handle_right_type='AUTO_CLAMPED'
 tr=rig.animation_data.nla_tracks.new();tr.name=name
 rig.animation_data.action=None
 st=tr.strips.new(name,1,ac);st.name=name
 tr.mute=True
 return tr
tracks=[action('Idle',[(1,0,0,0),(31,0,0,1),(61,0,0,0),(91,0,0,-.65),(121,0,0,0)]),action('Wave',[(1,0,0,0),(11,.26,0,.12),(21,1,-.2,.30),(30,1,.85,.32),(41,1,-.8,.31),(52,1,.83,.29),(62,1,-.63,.25),(73,.84,.15,.18),(87,.19,0,.06),(96,0,0,0)])]
bpy.context.scene.frame_end=121
for t in tracks: t.mute=False
# Merge across parts by material while preserving names of skin vertex groups.
for m in list(mat.values()):
 os=[o for o in list(bpy.context.scene.objects) if o.type=='MESH' and o.data.materials[0]==m]
 if len(os)>1:
  bpy.ops.object.select_all(action='DESELECT')
  for ob in os: ob.select_set(True)
  bpy.context.view_layer.objects.active=os[0]
  bpy.ops.object.join()
  os[0].name='Wizard graphite / '+m.name
for ob in bpy.context.scene.objects:
 if ob.type!='MESH': continue
 ob.parent=None
 if not any(n.type=='TEX_IMAGE' for n in ob.data.materials[0].node_tree.nodes):
   for layer in list(ob.data.uv_layers):ob.data.uv_layers.remove(layer)
# Select only renderable model and rig; cameras and lights are never exported.
bpy.ops.object.select_all(action='DESELECT')
for o in bpy.context.scene.objects:
 if o.type in {'MESH','ARMATURE'}:o.select_set(True)
bpy.context.view_layer.objects.active=rig
bpy.ops.export_scene.gltf(filepath=str(P/'archivist-wizard.glb'),export_format='GLB',use_selection=True,export_texcoords=True,export_normals=True,export_materials='EXPORT',export_image_format='AUTO',export_animations=True,export_animation_mode='NLA_TRACKS',export_frame_range=False,export_force_sampling=True,export_anim_single_armature=False,export_skins=True,export_yup=True,export_apply=False)
# Neutral studio render signed to the exact source; transparent film for parchment integration.
scene=bpy.context.scene
def point(o,v):
 o.rotation_euler=(Vector(v)-o.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=(2.63,-9.24,2.70)); cam=bpy.context.object;point(cam,(0,0,1.37));cam.data.type='ORTHO';cam.data.ortho_scale=3.05;scene.camera=cam
for name,p,watts,size in [('Softbox',(-3,-5,6),520,5),('Fill',(4,-4,3),210,4),('Rim',(1,3,4),320,3)]:
 bpy.ops.object.light_add(type='AREA',location=p);o=bpy.context.object;o.name=name;o.data.energy=watts;o.data.shape='DISK';o.data.size=size;point(o,(0,0,1.25))
scene.world.use_nodes=True;scene.world.node_tree.nodes.get('Background').inputs['Color'].default_value=(.53,.53,.53,1);scene.world.node_tree.nodes.get('Background').inputs['Strength'].default_value=.32
scene.render.engine='CYCLES';scene.cycles.samples=36;scene.cycles.use_denoising=False
scene.view_settings.view_transform='Standard';scene.render.film_transparent=True
scene.render.resolution_x=680;scene.render.resolution_y=800;scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG';scene.render.image_settings.color_mode='RGBA'
tracks[1].mute=True;scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=str(P/'archivist-wizard.blend'))
scene.render.filepath=str(P/'archivist-wizard-poster.png');bpy.ops.render.render(write_still=True)
