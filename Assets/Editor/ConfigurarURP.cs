using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class ConfigurarURP {
    public static void Aplicar() {
        if (!AssetDatabase.IsValidFolder("Assets/Settings"))
            AssetDatabase.CreateFolder("Assets","Settings");
        const string ruta = "Assets/Settings/AuroraURP.asset";
        var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(ruta);
        if (!urp) {
            var renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(renderer,"Assets/Settings/AuroraRenderer.asset");
            urp = UniversalRenderPipelineAsset.Create(renderer);
            AssetDatabase.CreateAsset(urp,ruta);
        }
        GraphicsSettings.defaultRenderPipeline = urp;
        int atual = QualitySettings.GetQualityLevel();
        for (int i=0; i<QualitySettings.names.Length; i++) {
            QualitySettings.SetQualityLevel(i,false);
            QualitySettings.renderPipeline = urp;
        }
        QualitySettings.SetQualityLevel(atual,false);
        const string lit = "Assets/Resources/AuroraLit.mat";
        if (!AssetDatabase.LoadAssetAtPath<Material>(lit))
            AssetDatabase.CreateAsset(new Material(Shader.Find("Universal Render Pipeline/Lit")),lit);
        AssetDatabase.SaveAssets();
    }

    public static void Testar() {
        Preparar.Criar();
        if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))
            throw new System.Exception("URP inativo");
        System.IO.Directory.CreateDirectory("BuildURP");
        var r = BuildPipeline.BuildPlayer(new[]{"Assets/Aurora.unity"},"BuildURP/Aurora.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(r.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build falhou");
    }
}
