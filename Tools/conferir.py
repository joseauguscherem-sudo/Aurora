"""Inspeção de geometria dos FBX de Aurora. Rodar da raiz via blender -b -P Tools/conferir.py."""
import bpy, mathutils, pathlib,math
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
s=bpy.context.scene
s.render.engine='CYCLES'
s.cycles.samples=4
s.cycles.use_denoising=True
s.render.resolution_x=1400
s.render.resolution_y=740
s.render.resolution_percentage=100
s.world=bpy.data.worlds.new('Estúdio')
s.world.color=(.12,.16,.21)
for i,n in enumerate(['viajante','patrulheiro','elfo_arcanista','elfo_assassino','cultista','espirito_agua','cervo','urso','lobo_alfa','javali_meshy','chefe_dragao_gelo','meshy_capitao']):
    before=set(bpy.data.objects)
    old=set(bpy.data.actions)
    bpy.ops.import_scene.fbx(filepath=str(pathlib.Path.cwd()/'Assets/Resources/Arte'/(n+'.fbx')))
    objs=set(bpy.data.objects)-before
    anchor=bpy.data.objects.new(n,None)
    s.collection.objects.link(anchor)
    for ob in objs:
        if ob.type=='ARMATURE':
            for action in set(bpy.data.actions)-old:
                if any(x in action.name for x in ['|Idle_Loop','|Dragon_Flying']) or action.name.endswith('|Idle'):
                    ob.animation_data_create().action=action
                    break
        if not ob.parent:ob.parent=anchor
    s.frame_set(6)
    bpy.context.view_layer.update()
    points=[ob.matrix_world@Vector(v) for ob in objs if ob.type=='MESH' for v in ob.bound_box]
    lo=Vector(map(min,zip(*points)));hi=Vector(map(max,zip(*points)))
    h=hi-lo
    k=min(2.5/max(.001,h.z),2.7/max(.001,h.x,h.y))
    anchor.scale=(k,k,k)
    anchor.rotation_euler.z=math.radians(155 if i==10 else -30 if i>=6 else 10)
    anchor.location=Vector(((i%6-2.5)*3,0,0.3 if i>=6 else 3.45))-anchor.rotation_euler.to_matrix()@(k*Vector(((lo.x+hi.x)/2,(lo.y+hi.y)/2,lo.z)))
    print(n,lo,hi)
for p,w in [((-5,-6,8),1300),((6,-4,3),650),((0,3,9),1400)]:
    bpy.ops.object.light_add(type='AREA',location=p)
    l=bpy.context.object;l.data.energy=w;l.data.shape='DISK';l.data.size=7
    l.rotation_euler=(Vector((0,0,3))-l.location).to_track_quat('-Z','Y').to_euler()
bpy.ops.object.camera_add(location=(0,-26,5.1))
s.camera=bpy.context.object
s.camera.rotation_euler=(Vector((0,0,3))-s.camera.location).to_track_quat('-Z','Y').to_euler()
s.camera.data.type='ORTHO'
s.camera.data.ortho_scale=18.3
s.render.filepath=str(pathlib.Path.cwd()/'Tools/inspecao.png')
bpy.ops.render.render(write_still=True)
