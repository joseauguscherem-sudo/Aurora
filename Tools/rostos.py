"""Ajusta cabeças do Fantasy Races Kit ao esqueleto local. As fontes ficam intactas."""
from pathlib import Path
import bpy,bmesh,json
from mathutils import Matrix,Vector

raiz=Path.cwd()
fonte=raiz.parent/'RPG Medieval - 5e6633f/assets/3d'
arte=raiz/'Assets/Resources/Arte'
tintas=raiz/'Assets/Resources/Tintas'
bpy.ops.wm.read_factory_settings(use_empty=True)

def ler(path):
    antes=set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=str(fonte/path),bone_heuristic='BLENDER',disable_bone_shape=True)
    objs=set(bpy.data.objects)-antes
    return next(o for o in objs if o.type=='ARMATURE'),objs

rig,objs=ler('heroi/animacoes.glb')
for obj in objs:
    if obj!=rig:bpy.data.objects.remove(obj,do_unlink=True)
rig.animation_data_clear()
for act in list(bpy.data.actions):bpy.data.actions.remove(act)
alvo=rig.matrix_world@rig.data.bones['Head'].head_local
itens=[]
for i,origem in enumerate(['elfos/Elf_Male','elfos/Elf_Female','orcs/Orc_Male'],1):
    origemRig,objs=ler('inimigos/'+origem+'.glb')
    centro=origemRig.matrix_world@origemRig.data.bones['Head'].head_local
    escala=[1,1.02,1.04,1.04][i]
    mover=Matrix.Translation(alvo)@Matrix.Scale(escala,4)@Matrix.Translation(-centro)
    for obj in sorted(objs,key=lambda o:o.name):
        if obj.type!='MESH':continue
        if 'Horns' in obj.name:
            bpy.data.objects.remove(obj,do_unlink=True)
            continue
        parte='Olhos' if 'Eyes' in obj.name else 'Cabelo' if 'Hair' in obj.name else 'Pele'
        obj.name=f'Rosto{i}_{parte}'
        obj.data.transform(mover@obj.matrix_world)
        obj.parent=rig
        obj.matrix_parent_inverse=Matrix.Identity(4)
        obj.matrix_world=Matrix.Identity(4)
        if parte=='Pele':
            malha=bmesh.new()
            malha.from_mesh(obj.data)
            bmesh.ops.bisect_plane(malha,geom=list(malha.verts)+list(malha.edges)+list(malha.faces),plane_co=(0,0,alvo.z-.117),plane_no=(0,0,1),clear_inner=True)
            bmesh.ops.delete(malha,geom=[v for v in malha.verts if abs(v.co.x)>.195],context='VERTS')
            malha.to_mesh(obj.data)
            malha.free()
        obj.vertex_groups.clear()
        cabeca=obj.vertex_groups.new(name='Head')
        pescoco=obj.vertex_groups.new(name='neck_01')
        for v in obj.data.vertices:
            peso=min(1,max(0,(alvo.z-.015-v.co.z)/.072)) if parte=='Pele' else 0
            cabeca.add([v.index],1-peso,'REPLACE')
            if peso:pescoco.add([v.index],peso,'REPLACE')
        for mod in obj.modifiers:
            if mod.type=='ARMATURE':mod.object=rig
        for mat in obj.data.materials:
            mat.name=obj.name
            im=next(n.image for n in mat.node_tree.nodes if n.type=='TEX_IMAGE' and n.image and n.image.colorspace_settings.name=='sRGB')
            nome='rostos_'+str(len(itens))
            if im.size[0]>1024:im.scale(1024,1024)
            im.file_format='PNG'
            im.filepath_raw=str(tintas/(nome+'.png'))
            im.save()
            itens.append(dict(nome=mat.name,imagem=nome,cor=[1,1,1,1]))
            mat.use_nodes=False
        print('FACE',obj.name,len(obj.data.vertices),min(v.co.z for v in obj.data.vertices),max(v.co.z for v in obj.data.vertices))
    for o in list(bpy.data.objects):
        if o!=rig and o.type!='MESH':bpy.data.objects.remove(o,do_unlink=True)
assert len(itens)==9
(tintas/'rostos.json').write_text(json.dumps(dict(itens=itens)),encoding='utf8')
bpy.ops.export_scene.fbx(filepath=str(arte/'rostos.fbx'),object_types={'ARMATURE','MESH'},bake_anim=False,add_leaf_bones=False,path_mode='STRIP')

