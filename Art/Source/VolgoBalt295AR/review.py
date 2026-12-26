"""Run with the generated blend open, in background mode."""
import bpy
from pathlib import Path
from mathutils import Vector

scene = bpy.context.scene
for o in scene.objects:
    if o.name.endswith(('_1','_2')):
        o.hide_render = True
for i in range(3):
    meshes = [o.data for o in scene.objects if o.type=='MESH' and
              (o.name.endswith('_'+str(i)) or '_' not in o.name)]
    print("LOD",i,sum(len(m.loop_triangles) for m in meshes))
scene.render.engine='CYCLES'
scene.cycles.samples=6
scene.cycles.use_denoising=True
scene.render.resolution_x=1440
scene.render.resolution_y=810
scene.render.resolution_percentage=100
scene.world=bpy.data.worlds.new('Studio')
scene.world.use_nodes=True
scene.world.node_tree.nodes.get('Background').inputs[0].default_value=(.35,.46,.58,1)
bpy.ops.object.light_add(type='SUN',rotation=(.45,-.66,-.13))
bpy.context.object.data.energy=3
bpy.ops.object.camera_add()
scene.camera=cam=bpy.context.object
output=Path(bpy.data.filepath).parent/'Previews'
output.mkdir(exist_ok=True)
for name,eye,target,lens in [('Shell',(79,98,33),(0,14,4),43),
                             ('Stern',(-5,-63,-1),(0,-51.5,1.52),36),
                             ('Holds',(11,45,19),(0,25,5.8),30),
                             ('Wheelhouse',(-1.6,-40.96,12.12),(.25,-38.8,11.28),21)]:
    if name=='Wheelhouse':
        bpy.ops.object.light_add(type='AREA',location=(0,-40.05,12.3))
        lamp=bpy.context.object
        lamp.data.energy=125
        lamp.data.size=4
    if name=='Holds':
        cover=scene.objects['Cover1']
        cover.location.y=14.95
        cover.location.z+=.58
        scene.objects['Cargo1'].location.z+=2.24
    cam.location=eye
    cam.rotation_euler=(Vector(target)-Vector(eye)).to_track_quat('-Z','Y').to_euler()
    cam.data.lens=lens
    scene.render.filepath=str(output/(name+'.png'))
    bpy.ops.render.render(write_still=True)


lamp.hide_render=True
cover.location.y=35.25
cover.location.z-=.58
scene.objects['Cargo1'].location.z-=2.24
# Transparent catalogue portrait.
scene.render.film_transparent=True
scene.render.resolution_x=1024
scene.render.resolution_y=512
scene.render.image_settings.color_mode='RGBA'
cam.data.type='ORTHO'
cam.data.ortho_scale=115
cam.location=(119,75,47)
cam.rotation_euler=(Vector((0,0,6))-cam.location).to_track_quat('-Z','Y').to_euler()
scene.render.filepath=str(output.parents[3]/'Assets/ShipSimulator/Resources/volgobalt-295ar.png')
bpy.ops.render.render(write_still=True)
