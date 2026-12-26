"""Run with Blender 5.2 --background --factory-startup --python build.py."""
import bpy, math, sys, json
from pathlib import Path
from mathutils import Vector
from math import sin, cos, pi

folder = Path(__file__).resolve().parent
sys.path.insert(0,str(folder))
from offsets import sections, lines, heights, path
root = folder.parents[2]
dest = root/'Assets/ShipSimulator/Models/VolgoBalt295AR'
bpy.ops.wm.read_factory_settings(use_empty=True)
palette = dict(Navy='252f39', Hatch='994937', Grain='bf9958', Oxide='94362b', Boot='241f22', Cream='e6e5d9',
               Steel='727e88', Deck='50575a', Glass='173e50', Pane='436577', Rescue='ed6923',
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
    if k=='Pane':shader.inputs['Alpha'].default_value=.18
    shader.inputs['Roughness'].default_value=m.roughness
    shader.inputs['Metallic'].default_value=m.metallic
    mats[k]=m
(dest/'Finish.json').write_text(json.dumps(palette,indent=2),newline='\n')
V,F,M=[],[],[]
def face(mat,*points):
    F.append(tuple(range(len(V),len(V)+len(points))))
    V.extend(points)
    M.append(mat)

def finish(name,pivot=(0,0,0)):
    # Narrow the forward tank top and bulkhead inside the entrance.
    if name.startswith('Coamings') or name=='Cargo1':
        for i,(x,y,z) in enumerate(V):
            if y>36:
                taper = min(1,(y-36)/9)*max(0,min(1,(5.5-z)/4.3))
                V[i]=(x*(1-.23*taper),y,z)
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

def shell():
    rows=list(sections()) if not lod else lines
    stops=[(-50.3,54.46),(-50.6,54.6),(-52.5,55.25),(-53.5,55.75),
           (-56,56.31),(-56.12,56.45),(-56.935,56.935)]
    def corner(r,j,s):
        y=r[0]
        x=r[j+1]
        if x==0:y=stops[j][int(y>0)]
        return s*x,y,heights[j]
    def rise(y):
        return min(1.95,max(0,(y-45)*.55))
    for a,b in zip(rows,rows[1:]):
        y,Y=a[0],b[0]
        for s in [-1,1]:
            for j in range(len(heights)-1):
                if not a[j+2]+b[j+2]:continue
                q=[corner(a,j,s),corner(b,j,s),corner(b,j+1,s),corner(a,j+1,s)]
                face('Oxide' if j<5 else 'Navy',*q[::s])
            x,X=s*a[-1],s*b[-1]
            z,Z=5.5+rise(y),5.5+rise(Y)
            if y<-36:z=Z=7.65
            for low,high in [(5.5,z),(z,z+.92)]:
                if low==high:continue
                dh=Z-z
                face('Navy' if y>=-36 or low==5.5 else 'Cream',
                     *[(x,y,low),(X,Y,low+(dh if low>5.5 else 0)),(X,Y,high+dh),(x,y,high)][::s])
            if not lod:
                rod('Boot',(x,y,z+.92),(X,Y,Z+.92),.055,6)
                rod('Boot',(x,y,5.23),(X,Y,5.23),.092,6)
                for k in range(2):
                    post('Steel',x*.988,y+(Y-y)*k/2,z,.86,.036)
            # Side passages leave the hatch wells open down to the tank top.
            inner=5.59 if y>=-36 and Y<=45 else 0
            face('Deck',*[(s*inner,y,z),(x,y,z),(X,Y,Z),(s*inner,Y,Z)][::s])
        if a[1]+b[1]:
            face('Oxide',corner(a,0,-1),corner(b,0,-1),corner(b,0,1),corner(a,0,1))
        if Y==-36:
            box('Navy',0,Y,6.575,12.9,.13,2.15)
    finish('Shell_'+str(lod))

holds=[(35.25,19.3),(14.95,19.8),(-5.55,19.8),(-25.9,19.5)]
# Hold width below deck differs from the 9.50 m clear hatch opening.
apertures=[19.6,19.8,19.8,19.8]
def wells():
    for i,(y,l) in enumerate(holds):
        box('Steel',0,y,1.14,11.2,l,.12)
        for s in [-1,1]:
            x=4.81*s
            a=apertures[i]
            box('Deck',5.68*s,y,3.35,.12,l,4.3)
            box('Deck',s*5.2,y,5.45,.9,a,.1)
            box('Deck',x,y,6.04,.12,a,1.08)
            box('Steel',x,y,6.58,.22,a,.11)
            box('Deck',0,y+s*l/2,3.35,11.35,.13,4.3)
            box('Deck',0,y+s*a/2,6.04,9.64,.12,1.08)
            box('Deck',0,y+s*(l/2+.18),5.455,11.2,.36,.09)
            if not lod:
                for j in range(15):
                    Y=y-l/2+.55+j*(l-1.1)/14
                    box('Steel',s*5.53,Y,3.35,.19,.12,4.3)
                    box('Oxide',x*1.022,Y,6,.18,.11,1.05)
                    box('Boot',x*1.022,Y,6.45,.23,.23,.1)
                for X in [4.1,4.43]:
                    post('Cream',s*X,y-l/2+.21,1.2,5.28,.025)
                for j in range(16):
                    rod('Cream',(s*4.1,y-l/2+.21,1.3+.32*j),(s*4.43,y-l/2+.21,1.3+.32*j),.02)
    finish('Coamings_'+str(lod))

def covers():
    for i,(y,l) in enumerate(holds):
        a=apertures[i]
        box('Hatch',0,y,6.79,9.86,a+.18,.29,.12)
        for j in range(13):
            Y=y-a/2+j*a/12
            box('Oxide',0,Y,6.97,9.78,.09,.08)
            for s in [-1,1]:
                x=4.98*s
                box('Boot',x,Y,6.72,.1,.24,.14)
                rod('Steel',(x,Y,6.68),(x+.07*s,Y,6.68),.077,8)
        for s in [-1,1]:
            for dy in [-.27,.27]:
                box('Cream',s*4.27,y+dy,6.95,.7,.07,.02)
        finish('Cover'+str(i+1),(0,y,6.64))
        box('Grain',0,y,1.2,9.36,l-.4,.09)
        for j in range(6):
            Y=y+(j-2.5)*(l-.8)/6
            loft('Grain',[[(-a,Y-b,h),(a,Y-b,h),(a,Y+b,h),(-a,Y+b,h)]
                          for a,b,h in [(4.66,1.55,1.24),(4,1.15,1.42),(2,.72,1.53)]])
        finish('Cargo'+str(i+1),(0,y,1.2))

def bridge():
    box('Cream',0,-44,8.96,10.4,12.7,2.62,.45)
    box('Cream',0,-42.25,10.24,12.65,11,.24,.32)
    box('Deck',0,-42.25,10.38,12.57,10.96,.07,.32)
    for side in [-1,1]:
        box('Cream',side*5.13,-40.65,10.83,.1,6.2,.85)
        box('Cream',0,-40.65+side*3.05,10.83,10.2,.1,.85)
    box('Cream',0,-40.65,12.49,11.06,6.76,.25,.32)
    box('Deck',0,-40.65,12.64,10.94,6.65,.06,.36)
    # Continuous glazing band with clear front panes for the navigation camera.
    for i in range(-5,6):
        x=i*.965
        rod('Cream',(x,-37.58,11.15),(x,-37.36,12.49),.058,6)
        if i<5:
            face('Pane',(x,-37.58,11.25),(x+.965,-37.58,11.25),
                 (x+.965,-37.36,12.39),(x,-37.36,12.39))
        box('Pane',x,-43.74,11.81,.87,.09,1.14)
    for s in [-1,1]:
        box('Cream',s*6.15,-37.07,10.95,.19,.55,1.2)
        box('Cream',s*5.58,-36.96,10.93,1.26,.15,1.06)
        box('Red' if s<0 else 'Green',s*6.22,-37.15,11.46,.21,.53,.26)
        rail(s*6.21,-37.47,10.4,s*6.21,-47.18,10.4)
        rail(s*5.28,-37.68,12.68,s*5.28,-43.7,12.68)
        rail(s*5.28,-43.7,12.68,0,-43.7,12.68)
        for i in range(6):
            Y=-38.08-i*1.02
            box('Pane',s*5.15,Y,11.84,.09,.96,1.17)
            post('Cream',s*5.15,Y-.49,11.2,1.28,.048)
        for y in [-49,-47.8,-46.6,-44,-42.8,-41.6,-39.1,-38.25]:
            box('Steel',s*5.21,y,9.12,.08,.67,.85,.02)
            box('Glass',s*5.27,y,9.12,.07,.54,.73)
        for y in [-45.3,-40.4]:
            box('Steel',s*5.22,y,8.73,.11,.95,2.08)
            box('Cream',s*5.29,y,8.73,.06,.84,1.96)
            rod('Glass',(s*5.32,y,9.24),(s*5.36,y,9.24),.21,16)
            box('Brass',s*5.38,y+.18,8.67,.04,.22,.05)
        for i in range(4):
            box('Glass',s*(1+i),-37.62,9.17,.54,.07,.68)
        if lod<2:
            stair(s*5.7,-51.2,7.65,-47.44,10.4)
            stair(s*5.99,-32.8,5.5,-36.1,7.65)
            for i in range(9):
                x=s*(.88+i*.51)
                rod('Glass',(x,-50.32,9.14),(x,-50.41,9.14),.19,12)
        # Davits and clinker-shaped rescue boat.
        for y in [-49.8,-45.9]:
            rod('Cream',(s*4.47,y,10),(s*4.44,y,12.7),.11)
            rod('Cream',(s*4.44,y,12.7),(s*5.77,y,13.2),.097)
            rod('Steel',(s*5.77,y,13.2),(s*5.77,y,11.5),.03)
        def oval(w,l,z):
            return [(s*5.52+w*cos(i*pi/10),-47.86+l*sin(i*pi/10),z+.23*sin(i*pi/10)**4) for i in range(20)]
        loft('Rescue',[oval(.2,2,10.65),oval(.86,2.92,11.42),oval(.89,3.03,11.67)])
        loft('Cream',[oval(.91,3.04,11.68),oval(.73,2.55,11.85)])
        box('Cream',s*3.13,-46.34,11.62,1.14,2.19,3.05,.26)
        box('Navy',s*3.13,-46.34,13.08,1.18,2.23,.56,.27)
        post('Boot',s*3.13,-46.35,13.34,.38,.35)
        for x in [s*2,s*4]:
            post('Steel',x,-42,12.65,2.86,.041)
    for x in [-2.7,1.65]:
        post('Cream',x,-41.8,12.64,1.83,.12)
        box('Cream',x,-41.8,14.55,2.14,.28,.18)
    if not lod:
        box('Timber',0,-41,10.44,9.85,5.54,.08)
        for x in [-3.24,-1.62,0,1.62,3.24]:
            box('Timber',x,-38.5,10.84,1.6,.82,.8,.068)
            box('Boot',x,-38.54,11.29,1.56,.84,.13,.06)
            box('Steel',x,-38.35,11.5,1.43,.25,.51,.04)
            for j in range(3):
                X=x+(j-1)*.44
                rod('Boot',(X,-38.48,11.51),(X,-38.55,11.51),.174,24)
                rod('Cream',(X,-38.55,11.51),(X,-38.56,11.51),.142,24)
                for k in range(25):
                    a=(k-12)*pi/16
                    t=.094 if k%4==0 else .113
                    face('Boot' if k<21 else 'Red',*[(X+u*sin(a+v),-38.564,11.51+u*cos(a+v))
                         for u,v in [(t,-.021),(.133,-.021),(.133,.021),(t,.021)]])
                a=(j-1)*.52+x*.41
                rod('Red',(X,-38.57,11.51),(X+.112*sin(a),-38.57,11.51+.112*cos(a)),.008,5)
                rod('Boot',(X,-38.566,11.51),(X,-38.58,11.51),.019,8)
                box('Boot',X,-38.49,11.31,.23,.03,.044)
                box('Cream',X,-38.51,11.31,.17,.01,.014)
            for s in [-1,1]:
                box('Steel',x+.49*s,-38.93,10.9,.26,.045,.095,.02)
            for j in range(10):
                post(['Red','Green','Yellow'][j%3],x-.55+.123*j,-38.78,11.35,.038,.033)
        rod('Steel',(0,-38.88,11.08),(0,-39.29,11.17),.069)
        rim=[(.285*cos(a*pi/20),-39.27+.068*sin(a*pi/20),11.17+.285*sin(a*pi/20)) for a in range(40)]
        for i,p in enumerate(rim):
            rod('Timber',rim[i-1],p,.022,6)
            if i%5==0:rod('Steel',(0,-39.27,11.17),p,.015,6)
        rod('Brass',(0,-39.28,11.17),(0,-39.34,11.17),.061)
        for x in [.68,.91]:
            rod('Steel',(x,-38.81,11.28),(x,-38.69,11.68),.025)
            rod('Rubber',(x-.08,-38.69,11.68),(x+.08,-38.69,11.68),.038)
        for x in [-2.55,2.55]:
            post('Steel',x,-40.55,10.42,.78,.085)
            box('Rubber',x,-40.55,11.23,.7,.61,.16,.07)
            box('Rubber',x,-40.83,11.58,.73,.11,.78,.04)
            for s in [-1,1]:
                post('Steel',x+s*.37,-40.48,11.1,.33,.022)
                box('Timber',x+s*.37,-40.55,11.45,.09,.54,.055,.04)
        box('Timber',-2,-42.47,10.94,3.42,1.49,1,.05)
        box('Cream',-2,-42.47,11.46,2.85,1.18,.03)
        for x in [-4.3,4.3]:
            post('Steel',x,-39.66,10.45,.75,.22)
            box('Boot',x,-39.66,11.56,1,.68,.94,.13)
            rod('Glass',(x,-40,11.57),(x,-40.03,11.57),.385,36)
            for r in [.12,.24,.355]:
                ring=[(x+r*cos(a*pi/20),-40.032,11.57+r*sin(a*pi/20)) for a in range(40)]
                for i,q in enumerate(ring):
                    face('Dial',ring[i-1],q,(q[0],q[1],q[2]+.004),
                         (ring[i-1][0],q[1],ring[i-1][2]+.004))
            for j in range(7):
                rod('Steel',(x-.29+j*.094,-40,11.16),(x-.29+j*.094,-40.06,11.16),.026,8)
    finish('House_'+str(lod))

def outfitting():
    for s in [-1,1]:
        for y,z,x in [(50,7.45,3.8),(52,7.45,2.5),(-52.5,7.65,4.55),(-54.6,7.65,3)]:
            box('Boot',s*x,y,z+.08,.73,1.66,.15,.07)
            for dy in [-.42,.42]:
                post('Boot',s*x,y+dy,z,.76,.19)
                post('Steel',s*x,y+dy,z+.72,.075,.25)
        for y,z in [(50,7.45),(-53,7.65)]:
            x=s*1.6
            box('Deck',x,y,z+.28,1.75,1.62,.55,.13)
            for j in range(7):
                X=x+(j-3)*.22
                rod('Navy' if j%3==0 else 'Steel',(X,y,z+.82),(X+.2,y,z+.82),.57 if j%3==0 else .44,16)
            rod('Boot',(x,y+.2,z+1.24),(x,54 if y>0 else -55.34,z+.09),.095)
        x=s*3.86
        rod('Boot',(s*3,53,6.51),(s*4.32,53,6.53),.5,20)
        rod('Steel',(x,53,4.62),(s*4.41,53,6.55),.115)
        for j in [-1,1]:
            rod('Steel',(x,53,4.7),(x+j*.33*s,53+j*.55,5.25),.11,7,.2)
        for y in range(-30,43,9):
            box('Boot',s*6.49,y,5.97,.11,.73,.33)
            post('Steel',s*6.05,y-1,5.51,1.1,.087)
            post('Navy',s*6.05,y-1,6.57,.14,.15)
        if not lod:
            for y in [-28,0,29]:
                for j in range(16):
                    box('Cream',s*6.51,y,1.6+j*.2,.04,.22 if j%5 else .41,.056)
            for y in [-39,-41,-43,-45,-47]:
                rod('Glass',(s*6.46,y,6.59),(s*6.54,y,6.59),.22,14)
    # Stowed forecastle derrick and pendant, visible on both 195 and 240.
    post('Oxide',-1.42,48.76,7.45,1.94,.39)
    box('Oxide',-1.42,48.34,9.33,.79,1.68,.64,.12)
    rod('Cream',(-1.42,48.72,9.39),(-.38,55.58,9.46),.19,10,.1)
    rod('Steel',(-1.42,48.49,8.52),(-1.1,50.98,9.31),.095)
    rod('Boot',(-1.42,48.49,9.71),(-.38,55.58,9.59),.022,5)
    rod('Boot',(-.38,55.58,9.59),(-.38,55.58,8.83),.022,5)
    post('Yellow',-.38,55.58,8.75,.22,.077)
    for s in [-1,1]:
        rail(s*5.12,49,7.45,s*4.74,51.25,7.45)
        for y in [-43.1,-40.3]:
            post('Cream',s*4.2,y,12.67,.66,.07)
            rod('Cream',(s*4.2,y,13.23),(s*4.2,y+.46,13.41),.11,8,.21)
    for y,z,top in [(48,7.45,11.8),(-42.5,12.65,15.2)]:
        rod('Cream',(0,y,z),(0,y,top),.133,10,.065)
        rod('Cream',(-1.59,y,top-.62),(1.59,y,top-.62),.062)
        post('Cream',0,y,top-.12,.2,.17)
        if lod==0:
            for s in [-1,1]:
                rod('Steel',(0,y,top-.35),(s*2,y+1,z),.015,5)
                post('Steel',s*1.54,y,top-.6,1.1,.023)
    finish('Fittings_'+str(lod))

for lod in range(3):
    shell()
    wells()
    bridge()
    outfitting()
lod=0
covers()
for s,side in [(-1,'Port'),(1,'Starboard')]:
    x=2.85*s
    rod('Steel',(x,-51.5,1.12),(x,-41,1.12),.101,12)
    for dx in [-.65,.65]:
        rod('Oxide',(x,-50.35,1.12),(x+dx,-49.6,3.45),.096)
    finish('Shaft'+side)
    rod('Brass',(x,-51.99,1.12),(x,-51.2,1.12),.115,18,.18)
    for j in range(4):
        rings=[]
        for i in range(14):
            t=i/13
            r=.14+.685*t
            a=j*pi/2+s*.36*t
            c=.04+.215*(sin(pi*t)**.53)
            beta=math.atan(2.013/(2*pi*r))
            ring=[]
            for k in range(12):
                u=c*cos(k*pi/6)
                v=.045*(1-.8*t)*sin(k*pi/6)
                d=u*cos(beta)-v*sin(beta)
                ring.append((x+r*cos(a)-d*sin(a),-51.5+s*(u*sin(beta)+v*cos(beta)),1.12+r*sin(a)+d*cos(a)))
            rings.append(ring[::s])
        loft('Brass',rings)
    finish('Screw'+side,(x,-51.5,1.12))

    # Annular foil section, bore centred on the fixed screw disk.
    profile=[(-.68,.874),(-.32,.847),(0,.835),(.36,.86),(.63,.92),(.68,.99),
             (.57,1.045),(.26,1.075),(-.21,1.01),(-.68,.904)]
    rings=[[(x+r*cos(a),-51.5+y,1.12+r*sin(a)) for y,r in profile]
           for a in (i*pi/24 for i in range(49))]
    loft('Oxide',rings,False)
    post('Steel',x,-51.5,2.13,1.53,.129)
    box('Oxide',x,-52.63,1.12,.094,.885,1.64,.045)
    finish('Nozzle'+side,(x,-51.5,1.12))
post('Steel',0,-53.45,2.31,1.58,.15)
loft('Oxide',[[(w,-53.45+y,z) for w,y in [(0,-2.03),(.12,-.33),(.14,.41),(.09,.64),
              (0,.70),(-.09,.64),(-.14,.41),(-.12,-.33)]] for z in [.09,2.44]])
finish('CentreRudder',(0,-53.45,1.2))

# Bend the painted name to the upper side plating. Export only the outlines.
font=Path('C:/Windows/Fonts/arialbd.ttf')
if font.exists():
    for s in [-1,1]:
        bpy.ops.object.text_add()
        o=bpy.context.object
        o.data.font=bpy.data.fonts.load(str(font),check_existing=True)
        o.data.body='ВОЛГО-БАЛТ'
        o.data.align_x='CENTER'
        o.data.align_y='CENTER'
        o.data.resolution_u=4
        o.data.materials.append(mats['Cream'])
        bpy.ops.object.convert(target='MESH')
        o=bpy.context.object
        o.name='LetteringPort' if s<0 else 'LetteringStarboard'
        for v in o.data.vertices:
            y=50.55+s*.87*v.co.x
            z=6.67+.78*v.co.y
            a,b=next((a,b) for a,b in zip(lines,lines[1:]) if a[0]<=y<=b[0])
            x=a[-1]+(b[-1]-a[-1])*(y-a[0])/(b[0]-a[0])
            v.co=(s*(x+.035),y,z)
        o.data.update()
        o.select_set(False)

for name,p in [('Waterline',(0,0,3.85)),('BowReference',(0,56.935,3.85)),
               ('StarboardReference',(6.593,0,3.85)),('UpReference',(0,0,4.85))]:
    obj=bpy.data.objects.new(name,None)
    bpy.context.collection.objects.link(obj)
    obj.location=p
bpy.ops.export_scene.fbx(filepath=str(dest/'VolgoBalt295AR.fbx'),use_mesh_modifiers=True,
                         apply_scale_options='FBX_SCALE_UNITS',bake_anim=False,axis_forward='-Z',axis_up='Y')
for o in bpy.context.scene.objects:
    if o.name.endswith(('_1','_2')):o.hide_set(True)
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(folder/'VolgoBalt295AR.blend'),compress=True)
