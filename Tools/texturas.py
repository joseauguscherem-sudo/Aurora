import bpy,pathlib,json,re
root=pathlib.Path.cwd()/'Assets/Resources'
target=root/'Tintas'
target.mkdir(exist_ok=True)
for f in sorted((root/'Arte').glob('*.fbx')):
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
