"""Lê os FBX de jogo e mede, sem gravar nas malhas, a excursão de cada ação."""
from pathlib import Path
import bpy,json,re
pasta=Path.cwd()
lista=re.findall(r'new Especie\("[^"]+","([^"]+)"',(pasta/'Assets/Scripts/Core/Mundo.cs').read_text(encoding='utf-8-sig'))
dados={}
for id in lista:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(pasta/'Assets/Resources/Arte'/(id+'.fbx')),use_image_search=False)
    rig=next(o for o in bpy.data.objects if o.type=='ARMATURE')
    dados[id]={}
    print('RIG',id,[b.name for b in rig.pose.bones][:14])
    for a in list(bpy.data.actions):
        nome=a.name.split('|')[-1]
        rig.animation_data.action=a
        amostras=[]
        for k in range(13):
            t=a.frame_range[0]+(a.frame_range[1]-a.frame_range[0])*k/12
            bpy.context.scene.frame_set(int(t),subframe=t-int(t))
            amostras.append([rig.matrix_world@b.matrix.translation for b in rig.pose.bones])
        curva=[round(max((x-y).length for x,y in zip(quad,amostras[0])),3) for quad in amostras]
        dados[id][nome]=[round((a.frame_range[1]-a.frame_range[0])/bpy.context.scene.render.fps,3),curva]
        print('ACAO',id,nome,max(curva))
    (pasta/'Logs/gestos-inimigos.json').write_text(json.dumps(dados,indent=2))

