"""Exporta as ações dos dois arquivos locais sem modificar os personagens originais."""
import bpy,pathlib
root=pathlib.Path.cwd()
fonte=root.parent/'RPG Medieval - 5e6633f/assets/3d/heroi'
destino=root/'Assets/Resources/Arte'
for grupo,nomes in [('animacoes','Walk_Loop Jog_Fwd_Loop Sprint_Loop Roll Sword_Idle Spell_Simple_Enter Spell_Simple_Idle_Loop Spell_Simple_Shoot Idle_Loop Sitting_Idle_Loop Hit_Chest'),('animacoes2','Sword_Regular_A Sword_Regular_B Sword_Regular_C Sword_Block Sword_Dash Sword_Heavy_Combo')]:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(fonte/(grupo+'.glb')),bone_heuristic='BLENDER',disable_bone_shape=True)
    rig=next(o for o in bpy.data.objects if o.type=='ARMATURE')
    rig.animation_data_clear()
    for o in list(bpy.data.objects):
        if o!=rig:bpy.data.objects.remove(o,do_unlink=True)
    for a in list(bpy.data.actions):
        if a.name not in nomes.split():bpy.data.actions.remove(a)
        else:
            a.use_fake_user=True
            print('CLIP',a.name,tuple(a.frame_range))
    assert len(bpy.data.actions)==len(nomes.split())
    # Um segundo objeto preserva o caminho Armature/root dos modelos com malha.
    bpy.ops.mesh.primitive_plane_add(size=.001)
    rig.animation_data_create()
    for a in bpy.data.actions:
        if not a.name.startswith(('Sword','Roll','Spell','Sitting')): continue
        rig.animation_data.action=a
        trilha=[]
        for k in range(11):
            bpy.context.scene.frame_set(round(a.frame_range[1]*k/10))
            mao=rig.matrix_world@rig.pose.bones['hand_r'].matrix.translation
            pe=rig.matrix_world@rig.pose.bones['pelvis'].matrix.translation
            trilha.append(tuple(round(t,2) for t in (*mao,pe.y,pe.z)))
        print('TRILHA',a.name,trilha)
    rig.animation_data.action=None
    bpy.ops.export_scene.fbx(filepath=str(destino/('mov_'+grupo+'.fbx')),object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=.12)
    print('EXPORTADO',grupo)

