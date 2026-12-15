"""Monta o gambesão a partir do mesmo esqueleto Quaternius usado no Godot."""
import bpy,pathlib,json
base=pathlib.Path.cwd()
fonte=base.parent/'RPG Medieval - 5e6633f/assets/3d'
def carregar(f):
    antes=set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=str(f),bone_heuristic='BLENDER',disable_bone_shape=True)
    return set(bpy.data.objects)-antes
for nome in ['andarilho']:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    inicial=carregar(fonte/'heroi/animacoes.glb')
    rig=next(o for o in inicial if o.type=='ARMATURE')
    for obj in inicial:
        if obj.type=='MESH':bpy.data.objects.remove(obj,do_unlink=True)
    rig.animation_data_clear()
    for a in list(bpy.data.actions):
        if a.name not in ('Idle_Loop','Sword_Attack','Jog_Fwd_Loop','Hit_Chest','Spell_Simple_Shoot','Death01'):
            bpy.data.actions.remove(a)
        else:a.use_fake_user=True
    rig.animation_data_create()
    arquivos=['heroi/cabeca.gltf','heroi/sobrancelha.gltf','heroi/cabelo.gltf','heroi/guerreiro/gambesao_da_estrada.glb']
    for p in arquivos:
        grupo=carregar(fonte/p)
        for o in grupo:
            if o.type=='MESH':
                world=o.matrix_world.copy()
                o.parent=rig
                o.matrix_world=world
                for m in o.modifiers:
                    if m.type=='ARMATURE':m.object=rig
        for o in grupo:
            if o.type!='MESH':bpy.data.objects.remove(o,do_unlink=True)
    for a in list(bpy.data.actions):
        if a.name!='Idle_Loop':bpy.data.actions.remove(a)
    for mat in bpy.data.materials:
        if not mat.node_tree: continue
        nodes=mat.node_tree.nodes
        bs=next((n for n in nodes if n.type=='BSDF_PRINCIPLED'),None)
        basecolor=next((n for n in nodes if n.type=='TEX_IMAGE' and n.image and n.image.colorspace_settings.name=='sRGB'),None)
        if bs and basecolor:
            mat.node_tree.links.new(basecolor.outputs['Color'],bs.inputs['Base Color'])
            bs.inputs['Base Color'].default_value=(1,1,1,1)
        print('material',mat.name,basecolor.image.name if basecolor else '-')
    for im in bpy.data.images:
        if im.source=='FILE' and not im.packed_file and im.has_data:im.pack()
    bpy.ops.export_scene.fbx(filepath=str(base/'Assets/Resources/Arte'/(nome+'.fbx')),object_types={'MESH','ARMATURE'},add_leaf_bones=False,path_mode='COPY',embed_textures=True,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False)
    print(nome,arquivos)

import bpy,pathlib,json,re
root=pathlib.Path.cwd()/'Assets/Resources'
target=root/'Tintas'
target.mkdir(exist_ok=True)
for f in sorted((root/'Arte').glob('andarilho.fbx')):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(f),use_anim=False)
    items=[]
    for mat in bpy.data.materials:
        if not mat.node_tree:continue
        bs=next((n for n in mat.node_tree.nodes if n.type=='BSDF_PRINCIPLED'),None)
        if not bs:continue
        base=bs.inputs['Base Color']
        im=next((n for n in mat.node_tree.nodes if n.type=='TEX_IMAGE' and n.image and n.image.colorspace_settings.name=='sRGB'),None)
        if base.links and base.links[0].from_node.type=='TEX_IMAGE':im=base.links[0].from_node
        caminho=''
        if im and im.image and im.image.packed_file:
            caminho=f.stem+'_'+str(len(items))
            im.image.file_format='PNG'
            im.image.filepath_raw=str(target/(caminho+'.png'))
            im.image.save()
        items.append(dict(nome=mat.name,imagem=caminho,cor=list(base.default_value)))
    (target/(f.stem+'.json')).write_text(json.dumps(dict(itens=items)),encoding='utf8')
print('Pronto',len(list(target.glob('*.png'))))
