"""Exporta um pacote pequeno com as três fases de salto no esqueleto do herói."""
from pathlib import Path
import bpy
raiz=Path.cwd()
arquivo=raiz.parent/'RPG Medieval - 5e6633f/assets/3d/heroi/animacoes.glb'
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(arquivo),bone_heuristic='BLENDER',disable_bone_shape=True)
rig=next(o for o in bpy.data.objects if o.type=='ARMATURE')
rig.animation_data_clear()
for obj in list(bpy.data.objects):
    if obj!=rig:bpy.data.objects.remove(obj,do_unlink=True)
for a in list(bpy.data.actions):
    if a.name not in ('Jump_Start','Jump_Loop','Jump_Land'):bpy.data.actions.remove(a)
    else:a.use_fake_user=True
assert len(bpy.data.actions)==3
rig.animation_data_create()
for a in bpy.data.actions:
    rig.animation_data.action=a
    alturas=[]
    for j in range(7):
        t=a.frame_range[1]*j/6
        bpy.context.scene.frame_set(int(t),subframe=t-int(t))
        pontos=[(rig.matrix_world @ rig.pose.bones[n].matrix.translation).z for n in ['pelvis','ball_l','ball_r']]
        alturas.append((round(pontos[0],2),round(min(pontos[1:]),2)))
    print(a.name, round(a.frame_range[1]/24,2), alturas)
rig.animation_data.action=None
bpy.ops.mesh.primitive_plane_add(size=.001)
bpy.ops.export_scene.fbx(filepath=str(raiz/'Assets/Resources/Arte/mov_salto.fbx'),object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=.1)
