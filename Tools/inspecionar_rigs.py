import bpy,pathlib
for nome in ['viajante','patrulheiro','elfo_arcanista','elfo_assassino','cultista','espirito_agua','animacoes','animacoes2']:
 bpy.ops.wm.read_factory_settings(use_empty=True)
 if nome.startswith('anim'):
  bpy.ops.import_scene.gltf(filepath=str(pathlib.Path.cwd().parent/'RPG Medieval - 5e6633f/assets/3d/heroi'/(nome+'.glb')),bone_heuristic="BLENDER",disable_bone_shape=True)
 else:bpy.ops.import_scene.fbx(filepath=str(pathlib.Path.cwd()/'Assets/Resources/Arte'/(nome+'.fbx')))
 a=next(o for o in bpy.data.objects if o.type=='ARMATURE')
 print('RIG',nome,a.name,len(a.data.bones),a.scale[:],[(b.name,tuple(round(n,2) for n in b.head)) for b in a.data.bones if b.name in ('hand_r','spine_02','head','hips')],list(a.data.bones.keys())[:7])
 print('ACOES',nome,[x.name for x in bpy.data.actions][:6])
