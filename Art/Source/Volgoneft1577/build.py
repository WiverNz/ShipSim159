"""Run with Blender 5.2 --background --factory-startup --python build.py."""
import bpy, math, sys, json
from pathlib import Path
from mathutils import Vector
from math import sin, cos, pi

folder = Path(__file__).resolve().parent
sys.path.insert(0,str(folder))
from offsets import sections, heights, path
root = folder.parents[2]
dest = root/'Assets/ShipSimulator/Models/Volgoneft1577'
bpy.ops.wm.read_factory_settings(use_empty=True)
palette = dict(Navy='214878', Oxide='94362b', Boot='241f22', Cream='e6e5d9',
               Steel='727e88', Deck='556369', Glass='173e50', Rescue='ed6923',
               Brass='b77e45', Rubber='182128', Red='ba2720', Green='087850',
               Timber='885933', Dial='64c5cb', Yellow='ffc648')
mats = {}
for k,v in palette.items():
    m = bpy.data.materials.new(k)
    m.diffuse_color = [((int(v[i:i+2],16)/255+.055)/1.055)**2.4 for i in (0,2,4)]+[1]
    m.metallic = .72 if k in ('Steel','Brass') else .14
    m.roughness = .16 if k=='Glass' else .49
    m.use_nodes=True
    shader=m.node_tree.nodes.get('Principled BSDF')
    shader.inputs['Base Color'].default_value=m.diffuse_color
    shader.inputs['Roughness'].default_value=m.roughness
    shader.inputs['Metallic'].default_value=m.metallic
    mats[k]=m
(dest/'Finish.json').write_text(json.dumps(palette,indent=2))
V,F,M=[],[],[]
def face(mat,*points):
    F.append(tuple(range(len(V),len(V)+len(points))))
    V.extend(points)
    M.append(mat)

def finish(name,pivot=(0,0,0)):
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata([Vector(p)-Vector(pivot) for p in V],[],F)
    keys=list(dict.fromkeys(M))
    for k in keys:mesh.materials.append(mats[k])
    mesh.polygons.foreach_set('material_index',[keys.index(k) for k in M])
    mesh.update()
    if name.startswith('Shell'):
        import bmesh
        bm=bmesh.new()
        bm.from_mesh(mesh)
        bmesh.ops.remove_doubles(bm,verts=list(bm.verts),dist=.0001)
        for f in bm.faces:
            if keys[f.material_index] in ('Navy','Oxide'):
                f.smooth=True
        bm.normal_update()
        for edge in bm.edges:
            edge.smooth=edge.is_manifold and edge.calc_face_angle(0)<.58
        bm.to_mesh(mesh)
        bm.free()
    obj=bpy.data.objects.new(name,mesh)
    obj.location=pivot
    bpy.context.collection.objects.link(obj)
    V.clear()
    F.clear()
    M.clear()
    return obj

def loft(mat,rings,cap=True):
    for a,b in zip(rings,rings[1:]):
        for i in range(len(a)):
            face(mat,a[i-1],a[i],b[i],b[i-1])
    if cap:
        face(mat,*reversed(rings[0]))
        face(mat,*rings[-1])

def box(mat,x,y,z,w,l,h,r=0):
    a,b=w/2,l/2
    pts=[(-a,-b),(a,-b),(a,b),(-a,b)]
    if r:pts=[(-a+r,-b),(a-r,-b),(a,-b+r),(a,b-r),(a-r,b),(-a+r,b),(-a,b-r),(-a,-b+r)]
    loft(mat,[[(x+dx,y+dy,z+t*h/2) for dx,dy in pts] for t in [-1,1]])

def rod(mat,p,q,r,n=0,end=None):
    v=(Vector(q)-Vector(p)).normalized()
    u=v.orthogonal().normalized()
    w=v.cross(u)
    n=n or (10 if lod==0 else 6)
    circle=[u*cos(2*pi*i/n)+w*sin(2*pi*i/n) for i in range(n)]
    loft(mat,[[Vector(a)+b*t for t in circle] for a,b in [(p,r),(q,r if end is None else end)]])

def post(mat,x,y,z,h,r):
    rod(mat,(x,y,z),(x,y,z+h),r)

def rail(x,y,z,X,Y,Z):
    if lod==2:return
    count=max(1,round(math.hypot(X-x,Y-y)/1.7))
    for h in ([.4,.74,1.05] if not lod else [1]):
        rod('Cream',(x,y,z+h),(X,Y,Z+h),.024 if not lod else .045,5)
    for i in range(count+1):
        t=i/count
        post('Cream',x+t*(X-x),y+t*(Y-y),z+t*(Z-z),1.06,.029)

def stair(x,y,z,Y,Z):
    n=int(abs(Z-z)/.22)
    for i in range(n):
        t=(i+.5)/n
        box('Steel',x,y+t*(Y-y),z+t*(Z-z),.88,abs(Y-y)/n+.07,.06)
    for s in [-.45,.45]:
        rod('Cream',(x+s,y,z),(x+s,Y,Z),.08,4)
        rail(x+s,y,z,x+s,Y,Z)

def hull():
    rows=list(sections()) if not lod else [r for i,r in enumerate(sections()) if i%(lod*2)==0 or r[0]==66.3]
    # Keep the break of the poop at the same frame at all distances.
    rows=sorted({r[0]:r for r in rows+[
        r for r in sections() if r[0] in (-39,39)]}.values(),key=lambda row:row[0])
    # Reconstruct the raked stem and overhang where an offset terminates on centreline.
    extents=[(-55.45,64.12),(-55.92,64.3),(-56.8,64.86),(-59.2,65.12),(-64.3,65.88),(-66.3,66.3)]
    def corner(row,j,s):
        x=row[j+1]
        y=row[0]
        if x==0:
            y=extents[j][int(y>0)]
        return (s*x,y,heights[j])
    for a,b in zip(rows,rows[1:]):
        y,Y=a[0],b[0]
        for s in [-1,1]:
            for j,(h,H) in enumerate(zip(heights,heights[1:])):
                if not a[j+2]+b[j+2]:continue
                q=[corner(a,j,s),corner(b,j,s),corner(b,j+1,s),corner(a,j+1,s)]
                face('Oxide' if H<=3.58 else 'Navy',*(q if s>0 else q[::-1]))
            for z,h,m in [(3.58,.15,'Boot'),(5.24,.105,'Cream')]:
                x=s*(a[-2]+(a[-1]-a[-2])*(z-3.58)/1.92+.04)
                X=s*(b[-2]+(b[-1]-b[-2])*(z-3.58)/1.92+.04)
                rod(m,(x,y,z),(X,Y,z),h/2,6)
        if a[1]+b[1]:face('Oxide',corner(a,0,-1),corner(b,0,-1),corner(b,0,1),corner(a,0,1))
        raised=2.3 if Y<=-39 else max(0,min(2.1,(Y-45)*.24))
        start=2.3 if Y<=-39 else max(0,min(2.1,(y-45)*.24))
        for s in [-1,1]:
            x,X=s*a[-1],s*b[-1]
            if raised:
                q=[(x,y,5.5),(X,Y,5.5),(X,Y,5.5+raised),(x,y,5.5+start)]
                face('Cream' if y<0 else 'Navy',*(q if s>0 else q[::-1]))
            if not lod and (y<-39 or y>45):
                rod('Cream',(x,y,6.5+start),(X,Y,6.5+raised),.04)
                post('Cream',x,y,5.5+start,1,.03)
        z=5.5+raised
        face('Deck',(-a[-1],y,5.5+start),(a[-1],y,5.5+start),(b[-1],Y,z),(-b[-1],Y,z))
        if Y==-39:face('Navy' if y>0 else 'Cream',(-b[-1],Y,5.5),(-b[-1],Y,z),(b[-1],Y,z),(b[-1],Y,5.5))
    for s in [-1,1]:
        rail(s*8.15,-39,5.5,s*8.15,45,5.5)
        for z,r,m in [(1.15,.49,'Steel'),(1.15,.37,'Rubber')]:
            rod(m,(s*4.44,56,z),(s*(5.24+(.02 if m=='Rubber' else 0)),56,z),r,20)
        if lod:continue
        for y in [-39,39]:
            for i in range(22):
                box('Cream',s*8.27,y,.7+i*.2,.04,.32 if i%5==0 else .16,.045)
        for y in range(-60,-40,2):
            x=min(8.27,8.27-.022*max(0,-y-51)**2)
            rod('Rubber',(s*(x-.3),y,6.8),(s*(x+.04),y,6.8),.19)
        for y in [-35,-12,12,35]:
            rod('Steel',(s*8.25,y-1,4.7),(s*8.25,y+1,4.7),.155)

def deck():
    box('Steel',0,4.5,7.85,1.6,88,.16)
    for s in [-1,1]:
        rail(s*.77,-39,7.94,s*.77,49,7.94)
        for y in range(-38,49,5):
            post('Steel',s*.62,y,5.5,2.3,.085)
            if not lod:rod('Cream',(s*.62,y,6.6),(s*.62,y+1,7.8),.05)
        for x in [.32,.7,1.13]:
            rod('Steel' if x!=.7 else 'Cream',(x*s,-39,5.95),(x*s,47,5.95),.138)
        for y in [-25,-1,22.6,43.1]:
            x=3.4*s
            post('Navy',x,y,5.5,.4,.59)
            post('Cream',x,y,5.9,.12,.66)
            if lod==2:continue
            for i in range(8):
                post('Steel',x+.54*sin(i*pi/4),y+.54*cos(i*pi/4),6.02,.08,.037)
            post('Steel',x+s,y,5.5,1.45,.115)
            post('Cream',x+s,y,6.95,.16,.22)
            rod('Cream',(s*.5,y+1,5.94),(x,y+1,5.94),.13)
            post('Red',x,y+1,5.5,.8,.125)
            for i in range(10):
                a,b=i*pi/5,(i+1)*pi/5
                rod('Red',(x+.22*sin(a),y+1+.22*cos(a),6.3),(x+.22*sin(b),y+1+.22*cos(b),6.3),.028,5)
        for y in [4.6,5.35,6.1,6.85]:
            rod('Cream',(0,y,6.25),(s*7.5,y,6.25),.15)
            for x in [2,5,7.4]:
                rod('Red',(s*x,y,6.25),(s*(x+.13),y,6.25),.24)
            post('Steel',s*6,y,5.5,.75,.09)
        for y in [-17,29]:
            post('Cream',s*1.35,y,5.5,4.2,.18)
            rod('Cream',(1.35*s,y,8.5),(s*5.6,y+2,7.7),.12)
            rod('Rubber',(1.35*s,y,9.7),(s*5.6,y+2,7.7),.025)
        for y,x,z in [(58,4.9,7.6),(54,6,7.6),(35,7.6,5.5),(-32,7.6,5.5),(-55,6.8,7.8)]:
            box('Rubber',s*x,y,z+.08,.82,1.45,.16)
            for d in [-.35,.35]:
                post('Rubber',s*x,y+d,z,.66,.2)
                post('Steel',s*x,y+d,z+.66,.08,.245)
        for y,z in [(44,7.6),(-39,7.8)]:
            if not lod:stair(s*2.35,y+(3 if y<0 else -3),5.5,y,z)
        rod('Steel',(s*1.75,55,8.1),(s*1.75,63,7.75),.1)
        for y in [56,57]:
            rod('Rubber',(s*.45,y,8.22),(s*2.3,y,8.22),.46)
            rod('Cream',(s*1.5,y,8.22),(s*1.95,y,8.22),.58)
        if not lod:
            for i in range(32):
                y=57+i*.18
                box('Rubber',s*1.75,y,8.16-i*.012,.26 if i%2 else .09,.22,.09 if i%2 else .26,.035)
        post('Cream',s*1.45,44,7.4,6.8,.14)
    rod('Cream',(-1.5,44,13.7),(1.5,44,13.7),.09)
    box('Cream',0,-36.3,6.48,5,5,1.96,.28)
    for x in [-1.6,1.6]:
        post('Steel',x,-36,7.45,.76,.32)
        post('Navy',x,-36,8.18,.18,.43)
    post('Steel',0,-63,7.8,.85,.39)
    post('Rubber',0,-63,8.6,.13,.52)
    post('Steel',0,61,7.6,.9,.42)
    post('Rubber',0,61,8.45,.1,.54)

def bridge():
    for x,y,z,w,l,h in [(0,-50,8.98,12.4,17,2.36),(0,-51,11.31,10.2,12.8,2.3)]:
        box('Cream',x,y,z,w,l,h,.73)
        box('Deck',0,y,z+h/2,w+1.6,l+1.3,.15,.78)
        for s in [-1,1]:
            rail(s*(w/2+.73),y-l/2,z+h/2,s*(w/2+.73),y+l/2,z+h/2)
            for j in range(8):
                box('Glass',s*(w/2+.025),y+(j-3.5)*1.32,z+.25,.065,.87,.72)
            if not lod:
                box('Steel',s*(w/2+.05),y+l/2-1.1,z,.1,.85,2)
                box('Glass',s*(w/2+.11),y+l/2-1.1,z+.47,.08,.55,.49)
        for j in range(-4,5):box('Glass',j,y+l/2+.02,z+.23,.78,.08,.72)
    box('Deck',0,-51,12.53,15.1,7.6,.22,.6)
    for s in [-1,1]:
        box('Cream',0,-51+2.94*s,13.1,10.6,.12,.99)
        box('Cream',5.24*s,-51,13.1,.12,6,.99)
    box('Cream',0,-51,15.03,11.4,6.7,.28,.53)
    for i in range(-5,6):
        box('Cream',i,-48,14.22,.086,.16,1.4)
        if i<5 and lod:box('Glass',i+.5,-48,14.22,.94,.06,1.36)
    box('Cream',0,-54,14.21,10.5,.11,1.36)
    for s in [-1,1]:
        for j in range(7):box('Cream',s*5.22,-54+j,14.22,.14,.08,1.36)
        rail(7.46*s,-54.4,12.62,7.46*s,-47.6,12.62)
        box('Green' if s>0 else 'Red',s*7.32,-48,13.56,.36,.78,.43)
        if lod:continue
        stair(s*6.92,-42,7.8,-45,10.2)
        stair(s*5.52,-45,10.2,-48,12.62)
        for y in [-56,-49]:
            post('Cream',s*7,y,7.8,3.8,.122)
            rod('Cream',(s*7,y,11.6),(s*7.8,y,12),.11)
            rod('Rubber',(s*7.8,y,12),(s*7.8,y,10),.026)
        for r,z,m in [(.48,9,'Cream'),(1,9.83,'Rescue')]:
            loft(m,[[(s*7.38+sin(i*pi/10)*r*scale,-52.5+cos(i*pi/10)*3.95*scale,Z)
                      for i in reversed(range(20))] for scale,Z in [(.55,z),(1,z+.76)]])
    box('Cream',0,-58.6,12.6,3.1,2.75,4.9,.8)
    box('Navy',0,-58.6,14.15,3.12,2.77,.93,.8)
    box('Rubber',0,-58.6,15.13,3.13,2.78,.44,.8)
    post('Cream',0,-52,15.1,2.48,.15)
    rod('Cream',(0,-52,17.58),(0,-52,21.5),.09,8,.035)
    rod('Steel',(-3,-52,17),(3,-52,17),.066)
    box('Cream',0,-50,15.72,2.8,.29,.26)
    post('Steel',0,-50,15.1,.64,.26)
    if lod:return
    box('Timber',0,-51,12.64,10.3,5.8,.05)
    for x in [-3.6,-1.2,1.2,3.6]:
        box('Navy',x,-49,13.08,2.32,1,.9,.12)
        box('Steel',x,-49,13.55,2.35,1.1,.1)
        for i in range(5):
            post('Rubber',x-.78+i*.38,-49,13.6,.05,.14)
            post('Dial',x-.78+i*.38,-49,13.65,.01,.11)
            post('Red' if i%2 else 'Green',x-.78+i*.38,-49.34,13.6,.08,.053)
        post('Steel',x,-51.8,12.67,.66,.08)
        box('Rubber',x,-51.8,13.4,.61,.62,.14,.06)
        box('Rubber',x,-52.1,13.73,.62,.12,.66,.05)
    post('Navy',0,-50,12.65,1,.28)
    rod('Rubber',(0,-50,13.64),(0,-50.23,13.68),.105,24)
    for x in [.74,1]:
        rod('Steel',(x,-49.4,13.6),(x,-49.34,13.94),.035)
        post('Rubber',x,-49.34,13.9,.12,.07)

def fittings():
    if lod==2:return
    for s in [-1,1]:
        # Wing tank covers and pipe risers.
        for y in [17,-17]:
            post('Navy',s*7.28,y,5.5,.34,.46)
            post('Cream',s*7.28,y,5.84,.12,.52)
            rod('Steel',(s*1.1,y,5.95),(s*7.28,y,5.95),.11)
        for y in [14,-9,36]:
            stair(s*1.35,y,5.5,y+3,7.92)
        for y in [40,-31,9]:
            post('Steel',s*5.7,y,5.5,2.1,.09)
            rod('Steel',(s*5.7,y,7.6),(s*5.35,y,7.6),.11)
            post('Brass',s*5.35,y,7.41,.2,.13)
        # Recess and rubbing band at the hawse.
        for z,r,m in [(6.27,.85,'Steel'),(6.27,.71,'Rubber')]:
            rod(m,(s*4.29,61.91,z),(s*(4.75 if m=='Steel' else 4.81),62.21,z),r,16)
        rod('Cream',(s*7.5,52,6.41),(s*5.7,61,6.41),.08)
        for y,z,x in [(-46,11,5.94),(-51,13.3,7.5),(-34,6.2,8.17),(26,6.2,8.17)]:
            for i in range(24):
                a,b=i*pi/12,(i+1)*pi/12
                rod('Cream' if i%6<2 else 'Rescue',(s*x,y+.36*cos(a),z+.36*sin(a)),
                    (s*x,y+.36*cos(b),z+.36*sin(b)),.088,6)
        for y in range(-38,45,3):
            box('Navy',s*.67,y,5.71,1.52,.11,.41)
            if not lod:
                for x in [.32,.7,1.13]:
                    rod('Steel',(s*x,y-.07,5.95),(s*x,y+.07,5.95),.176)
        for y in [-38,-30,-24,-12,0,11,27,40]:
            rod('Steel',(s*6,y,5.52),(s*6,y+1.6,5.52),.04)
        for y in [-57,-55,-52,-48,-43]:
            box('Cream',s*6.29,y,8.98,.14,.08,2.36)
        for y in [-57]:
            post('Steel',s*3.55,y,12.46,2.03,.095)
        for y in [-48.3]:
            rod('Rubber',(s*1.4,44,13.7),(s*1.93,y,15.2),.016,4)
        rod('Rubber',(0,-52,21.4),(s*7,-55,10.22),.024)
        post('Steel',s*3.9,-51,15.1,3.8,.046)
        for i in range(7):
            box('Steel',s*3.9,-51,17.33+.21*i,1.7-.18*i,.053,.04)
        if lod:continue
        for i in range(15):
            rod('Steel',(s*1.44-.22,44.1,7.85+.36*i),(s*1.44+.22,44.1,7.85+.36*i),.03)
        for i in range(2):
            x=s*(2.1+1.3*i)
            box('Rubber',x,-48.74,13.83,.78,.28,.54,.046)
            box('Glass',x,-48.9,13.86,.69,.05,.4)
            for k in range(6):
                box('Green',x-.28+.105*k,-48.94,13.69,.048,.03,.021)
        for x in [s*.6,s*1.8,s*3,s*4.2]:
            box('Steel',x,-48.32,14.74,1.17,.063,.07)
            rod('Rubber',(x,-48.33,14.72),(x+.3,-48.33,13.88),.017)
        for i in range(9):
            y=-54+i*1.63
            box('Cream',s*6.27,y,8.98,.11,.05,2.34)
    if lod:return
    for s in [-1,1]:
        for y in [-21,22]:
            for i in range(6):
                x=s*(2.5+.11*i)
                rod('Steel',(x,y,5.5),(x,y+.83,6.1),.044)
        # Fairleads at the forward mooring stations.
        for y,x in [(58,6.7),(55,7.48)]:
            box('Navy',s*x,y,7.85,.35,1.42,.51,.1)
            for d in [-.47,.47]:
                post('Steel',s*x,y+d,7.92,.52,.138)
            rod('Steel',(s*x,y-.46,8.26),(s*x,y+.46,8.26),.12)
    for i in range(40):
        a,b=i*pi/20,(i+1)*pi/20
        def rim(t):
            return (.41*cos(t),-50.24,13.69+.41*sin(t))
        rod('Timber',rim(a),rim(b),.025,8)
        if i%5==0:rod('Brass',(0,-50.24,13.69),rim(a),.018)
    for x in [-3.6,-1.2,1.2,3.6]:
        for i in range(5):
            a=x-.78+i*.38
            for j in range(12):
                t=j*pi/6
                box('Rubber',a+.092*cos(t),-49+.092*sin(t),13.665,.012,.012,.004)
            rod('Red',(a,-49,13.67),(a+.056,-48.958,13.67),.008)
    for i in range(7):
        box('Steel',0,-38.8,6+i*.16,3,.14,.06)

for lod in range(3):
    hull()
    finish('Shell_'+str(lod))
    deck()
    finish('Cargo_'+str(lod))
    bridge()
    fittings()
    finish('Accommodation_'+str(lod))

lod=0
for s,side in [(-1,'Port'),(1,'Starboard')]:
    x=4*s
    rod('Steel',(x,-58,1.15),(x,-50,1.15),.14)
    for dx in [-.68,.68]:
        rod('Navy',(x,-57,1.15),(x+dx,-55,3.38),.125)
    finish('Shaft'+side)
    rod('Brass',(x,-58.44,1.15),(x,-57.7,1.15),.12,18,.21)
    for j in range(4):
        rings=[]
        for i in range(14):
            t=i/13
            r=.14+.635*t
            a=j*pi/2+s*.36*t
            c=.04+.215*(sin(pi*t)**.53)
            beta=math.atan(1.47/(2*pi*r))
            ring=[]
            for k in range(12):
                u=c*cos(k*pi/6)
                v=.045*(1-.8*t)*sin(k*pi/6)
                d=u*cos(beta)-v*sin(beta)
                ring.append((x+r*cos(a)-d*sin(a),-58+s*(u*sin(beta)+v*cos(beta)),1.15+r*sin(a)+d*cos(a)))
            rings.append(ring[::s])
        loft('Brass',rings)
    finish('Screw'+side,(x,-58,1.15))
    post('Steel',x,-61,1,3.5,.15)
    loft('Oxide',[[(x+w,y,z) for w,y in [(0,-63.05),(.14,-61.1),(.12,-60.45),(0,-60.27),(-.12,-60.45),(-.14,-61.1)]]
                  for z in [.08,2.53]])
    finish('Helm'+side,(x,-61,1.25))
    for j in [-1,1]:
        rod('Rubber',(s*5.22,62.2,5.55),(s*4.86+j*.45,62.2,5.95),.12,8,.18)
    post('Rubber',s*4.86,62.2,5.55,1.13,.098)
    finish('Hall'+side,(s*4.86,62.2,6.6))

for j in [-1,1]:
    rod('Rubber',(0,-66,4.55),(j*.38,-66,4.91),.09,8,.15)
post('Rubber',0,-66,4.55,.75,.085)
finish('HallStern',(0,-66,5.3))

for name,p in [('Waterline',(0,0,3.58)),('BowReference',(0,66.3,3.58)),
               ('StarboardReference',(8.45,0,3.58)),('UpReference',(0,0,4.58))]:
    obj=bpy.data.objects.new(name,None)
    bpy.context.collection.objects.link(obj)
    obj.location=p
bpy.ops.export_scene.fbx(filepath=str(dest/'Volgoneft1577.fbx'),use_mesh_modifiers=True,
                         apply_scale_options='FBX_SCALE_UNITS',bake_anim=False,axis_forward='-Z',axis_up='Y')
for o in bpy.context.scene.objects:
    if o.name.endswith(('_1','_2')):o.hide_set(True)
# Optional local scan, no third-party image embedded in the deliverable.
ref=root/'Logs/1577/0.png'
if ref.exists():
    for name,p,rot in [('Profile',(0,1.15,10.15),(pi/2,0,pi/2)),('Plan',(-26.5,1.15,0),(0,0,pi/2))]:
        o=bpy.data.objects.new(name,None)
        bpy.context.collection.objects.link(o)
        o.empty_display_type='IMAGE'
        o.data=bpy.data.images.load(str(ref),check_existing=True)
        o.empty_display_size=790*132.6/606
        o.rotation_euler=rot
        o.location=p
        o.hide_set(True)
        o.color[3]=.45
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(folder/'Volgoneft1577.blend'),compress=True)
