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
 }
 [InitializeOnLoadMethod] static void Auto(){EditorApplication.delayCall+=()=>{if(!File.Exists("Assets/Aurora.unity")&&!EditorApplication.isPlayingOrWillChangePlaymode)Criar();};}
 [MenuItem("Aurora/Preparar cena")]
 public static void Criar(){
    var cena=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
    EditorSceneManager.SaveScene(cena,"Assets/Aurora.unity");EditorSceneManager.CloseScene(cena,true);
    EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Aurora.unity",true)};
    PlayerSettings.companyName="Oficina do Ze";PlayerSettings.productName="Aurora";
    AssetDatabase.SaveAssets();
 }
 public static void Compilar(){
    Criar();Directory.CreateDirectory("Build");
    var r=BuildPipeline.BuildPlayer(new[]{"Assets/Aurora.unity"},"Build/Aurora.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
    if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build falhou");
 }
}
