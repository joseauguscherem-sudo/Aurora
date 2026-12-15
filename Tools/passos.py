"""Mede o apoio do pé nas animações locais, em metros, sem modificar os arquivos."""
import bpy, pathlib
bpy.ops.wm.read_factory_settings(use_empty=True)
p=pathlib.Path.cwd().parent/'RPG Medieval - 5e6633f/assets/3d/heroi/animacoes.glb'
bpy.ops.import_scene.gltf(filepath=str(p),bone_heuristic='BLENDER',disable_bone_shape=True)
rig=next(o for o in bpy.data.objects if o.type=='ARMATURE')
for nome in ('Idle_Loop','Sword_Idle','Walk_Loop','Jog_Fwd_Loop','Sprint_Loop'):
    acao=bpy.data.actions[nome]
    rig.animation_data.action=acao
    print(nome,round(acao.frame_range[1]/bpy.context.scene.render.fps,4))
    for i in range(0,16 if 'Idle' not in nome else 1):
        t=acao.frame_range[1]*i/16
        bpy.context.scene.frame_set(int(t),subframe=t-int(t))
        pontos=[rig.matrix_world@rig.pose.bones[k].matrix.translation for k in ['foot_l','ball_l','foot_r','ball_r','pelvis']]
        print(i,' '.join(f'{-v.y:.2f},{v.z:.2f}' for v in pontos))
