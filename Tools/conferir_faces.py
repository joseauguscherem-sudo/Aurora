import bpy,pathlib
root=pathlib.Path.cwd()
base=root.parent/'RPG Medieval - 5e6633f/assets/3d'
for rel in ['heroi/cabeca.gltf','inimigos/elfos/Elf_Male.glb','inimigos/elfos/Elf_Female.glb','inimigos/orcs/Orc_Male.glb']:
 bpy.ops.wm.read_factory_settings(use_empty=True)
 bpy.ops.import_scene.gltf(filepath=str(base/rel),bone_heuristic='BLENDER',disable_bone_shape=True)
 rig=next(o for o in bpy.data.objects if o.type=='ARMATURE')
 for b in ['Head','neck_01','spine_03']:
    print('OSSO',rel,b,tuple(round(x,4) for x in (rig.matrix_world@rig.data.bones[b].head_local)))
 for o in list(bpy.data.objects):
    if o.type!='MESH':continue
    pts=[o.matrix_world@v.co for v in o.data.vertices]
    print('PECA',o.name,len(pts),*[tuple(round(f(c),4) for c in zip(*pts)) for f in [min,max]])
    print('TEX',[(n.image.name,n.image.colorspace_settings.name) for m in o.data.materials if m.node_tree for n in m.node_tree.nodes if n.type=='TEX_IMAGE' and n.image][:6])

