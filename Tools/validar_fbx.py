import bpy,json,pathlib
root=pathlib.Path.cwd()
report={}
for f in sorted((root/"Assets/Resources/Arte").glob("*.fbx")):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(f))
    report[f.stem]={"meshes":len(bpy.data.meshes),"armatures":len(bpy.data.armatures),"actions":[a.name for a in bpy.data.actions],"images":sum(1 for i in bpy.data.images if i.packed_file),"materials":len(bpy.data.materials)}
    (root/"Tools/fbx.json").write_text(json.dumps(report,indent=2),encoding="utf8")
print("Modelos", len(report))
