using UnityEditor;
using UnityEngine;
using System.Linq;
public static class ValidarMovimentos {
 public static void Conferir(){
    foreach(var id in new[]{"rostos","mov_animacoes","mov_animacoes2","andarilho","viajante","patrulheiro","elfo_arcanista","elfo_assassino","cultista","espirito_agua"}){
       string caminho="Assets/Resources/Arte/"+id+".fbx";
       var modelo=AssetDatabase.LoadAssetAtPath<GameObject>(caminho);
       foreach(var r in modelo.GetComponentsInChildren<SkinnedMeshRenderer>()){
          Debug.Log("MALHA "+id+" "+r.name+" "+r.sharedMesh.name+" "+string.Join(",",r.sharedMaterials.Select(m=>m.name))+" "+r.rootBone?.name+" "+r.bones.Length);
       }
       var clips=AssetDatabase.LoadAllAssetsAtPath(caminho).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__")).ToArray();
       var anim=modelo.GetComponentInChildren<Animation>();
       var mao=modelo.GetComponentsInChildren<Transform>().FirstOrDefault(t=>t.name=="hand_r");
       Debug.Log("ESQUELETO "+id+" "+(anim?anim.name:"-")+" "+(mao?AnimationUtility.CalculateTransformPath(mao,anim?anim.transform:modelo.transform):"sem mão")+" clips="+clips.Length);
       foreach(var clip in clips.Take(id.StartsWith("mov_")?30:1)){
          var curvas=AnimationUtility.GetCurveBindings(clip);
          Debug.Log("MOVIMENTO "+clip.name+" "+clip.length+" "+curvas.FirstOrDefault(c=>c.path.EndsWith("hand_r")).path+" "+curvas.Length);
       }
    }
 }
}
