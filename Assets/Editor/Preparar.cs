using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
public class Preparar : AssetPostprocessor {
 void OnPreprocessModel(){
   if(!assetPath.StartsWith("Assets/Resources/Arte/"))return;
   var m=(ModelImporter)assetImporter;
   m.animationType=ModelImporterAnimationType.Legacy;m.importAnimation=true;
   m.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
   m.importCameras=false;m.importLights=false;
   // Armas pequenas ficam legíveis para a prova medir a ponta contra o chão com os vértices reais.
   m.isReadable=System.Array.IndexOf(new[]{"espada_aprendiz","cajado_aprendiz","arco_cacador","adaga_aprendiz","necromante","guardiao"},Path.GetFileNameWithoutExtension(assetPath))>=0;
 }
 [InitializeOnLoadMethod] static void Auto(){EditorApplication.delayCall+=()=>{if(!File.Exists("Assets/Aurora.unity")&&!EditorApplication.isPlayingOrWillChangePlaymode)Criar();};}
 [MenuItem("Aurora/Preparar cena")]
 public static void Criar(){
    if(!File.Exists("Assets/Aurora.unity")){
       if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
       var cena=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
       if(!EditorSceneManager.SaveScene(cena,"Assets/Aurora.unity"))throw new System.Exception("Erro ao criar cena");
    }
    EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Aurora.unity",true)};
    PlayerSettings.companyName="Oficina do Ze";PlayerSettings.productName="Aurora";
    AssetDatabase.SaveAssets();
 }
 // Reimporta só as armas para que a prova do herói meça a ponta com os vértices reais.
 public static void ReimportarArmas(){
    foreach(var n in new[]{"espada_aprendiz","cajado_aprendiz","arco_cacador","adaga_aprendiz","necromante","guardiao"}){
       string caminho=(n=="necromante"||n=="guardiao")?"Assets/Resources/Arte/"+n+".fbx":"Assets/Resources/Arte/"+n+".fbx";
       if(File.Exists(caminho))AssetDatabase.ImportAsset(caminho,ImportAssetOptions.ForceUpdate);
    }
 }
 public static void Compilar(){
    Criar();Directory.CreateDirectory("BuildPatio");
    var r=BuildPipeline.BuildPlayer(new[]{"Assets/Aurora.unity"},"BuildPatio/Aurora.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
    if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build falhou");
 }
}
