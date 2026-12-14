"""Blender 5.3, chamado na raiz de Aurora. Nunca grava nas fontes."""
import bpy, pathlib, json, traceback
root=pathlib.Path.cwd()
source=root.parent/'RPG Medieval - 5e6633f/assets/3d'
target=root/'Assets/Resources/Arte'
target.mkdir(parents=True,exist_ok=True)
names="""lobo_meshy lobo_alfa cervo javali_meshy urso corvo sapo_bestiario arvore_meshy salamandra roedor espirito_agua lobisomem chefe_dragao_fogo chefe_dragao_gelo chefe_dragao_raio chefe_dragao_veneno chefe_ignarok meshy_ogro_esmagador meshy_bandido_espada meshy_bandido_arco meshy_capitao bandido_espadachim bandido_atirador elfo_arcanista elfo_assassino cultista lenhador CommonTree_3 Pine_4 DeadTree_1 Rock_Medium_1 Bush_Common espada_aprendiz cajado_aprendiz arco_cacador adaga_aprendiz necromante guardiao""".split()
report={}
for name in names:
    try:
        f=next(p for p in source.rglob(name+'.*') if p.suffix in ('.glb','.gltf'))
        out=target/(name+'.fbx')
        humano=name in ('bandido_espadachim','bandido_atirador','elfo_arcanista','elfo_assassino','cultista','meshy_bandido_espada','meshy_capitao','meshy_bandido_arco','espirito_agua','lenhador','lobisomem','meshy_ogro_esmagador')
        if out.exists() and out.stat().st_mtime>max(f.stat().st_mtime,pathlib.Path(__file__).stat().st_mtime):
            report[name]=str(f.relative_to(source))
            continue
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.ops.import_scene.gltf(filepath=str(f),disable_bone_shape=True,bone_heuristic='BLENDER')
        if humano:
            rig=next(o for o in bpy.context.scene.objects if o.type=='ARMATURE')
            keep=set(bpy.data.objects)
            bpy.ops.import_scene.gltf(filepath=str(source/'heroi/animacoes.glb'),disable_bone_shape=True,bone_heuristic='BLENDER')
            for obj in set(bpy.data.objects)-keep: bpy.data.objects.remove(obj,do_unlink=True)
            for action in list(bpy.data.actions):
                if action.name not in ('Idle_Loop','Jog_Fwd_Loop','Spell_Simple_Shoot','Sword_Attack','Death01','Hit_Chest'):
                    bpy.data.actions.remove(action)
                else: action.use_fake_user=True
            rig.animation_data_create().action=None
            print('Clipes',name,[a.name for a in bpy.data.actions])
        for mat in bpy.data.materials:
            if not mat.node_tree: continue
            nodes=mat.node_tree.nodes
            bs=next((n for n in nodes if n.type=='BSDF_PRINCIPLED'),None)
            base=next((n for n in nodes if n.type=='TEX_IMAGE' and n.image and n.image.colorspace_settings.name=='sRGB'),None)
            if base and bs:
                mat.node_tree.links.new(base.outputs['Color'],bs.inputs['Base Color'])
        for image in bpy.data.images:
            if image.source=='FILE' and not image.packed_file and image.has_data: image.pack()
        bpy.ops.export_scene.fbx(filepath=str(out),object_types={'MESH','ARMATURE','EMPTY'},add_leaf_bones=False,path_mode='COPY',embed_textures=True,bake_anim=bool(bpy.data.actions),bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0.5)
        report[name]=str(f.relative_to(source))
    except Exception:
        report[name]=traceback.format_exc()
    (root/'Tools/origens.json').write_text(json.dumps(report,indent=2),encoding='utf8')
print("Exportados",len(report),"falhas",[k for k,v in report.items() if 'Traceback' in v])
