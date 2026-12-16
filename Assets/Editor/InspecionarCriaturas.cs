using UnityEditor;
using UnityEngine;
using System.Linq;
using System.Text;
using Aurora;

// Diagnóstico das 24 espécies sem renderizar: compara a pose de bind com o primeiro quadro do repouso.
// Uso: Unity -batchmode -nographics -quit -projectPath . -executeMethod InspecionarCriaturas.Rodar -logFile inspecao.log
// Filtre o log por "CRIATURA". Opcional: -especie <modelo> restringe a uma espécie.
public static class InspecionarCriaturas {
 static string Fmt(Vector3 v){return v.x.ToString("0.00")+","+v.y.ToString("0.00")+","+v.z.ToString("0.00");}
 static string Caixa(Bounds b){return "centro("+Fmt(b.center)+") tamanho("+Fmt(b.size)+") min.y="+b.min.y.ToString("0.00");}
 static Bounds Medir(GameObject o,SkinnedMeshRenderer[] peles,out int vertices){
    Bounds b=default;bool ini=false;vertices=0;
    foreach(var p in peles){
       var m=new Mesh();p.BakeMesh(m);vertices+=m.vertexCount;
       foreach(var v in m.vertices){
          var w=p.transform.TransformPoint(v);
          if(!ini){b=new Bounds(w,Vector3.zero);ini=true;}else b.Encapsulate(w);
       }
       Object.DestroyImmediate(m);
    }
    return b;
 }
 // Peças conexas da malha na pose atual. Peças pequenas e separadas indicam patas ou adereços soltos.
 static void Componentes(SkinnedMeshRenderer p,StringBuilder sb){
    var m=new Mesh();p.BakeMesh(m);
    var v=m.vertices;var pai=new int[v.Length];for(int k=0;k<pai.Length;k++)pai[k]=k;
    int Raiz(int a){while(pai[a]!=a){pai[a]=pai[pai[a]];a=pai[a];}return a;}
    // Vértices coincidentes (costuras de UV) pertencem à mesma peça.
    var porPosicao=new System.Collections.Generic.Dictionary<Vector3Int,int>();
    for(int k=0;k<v.Length;k++){
       var c=new Vector3Int(Mathf.RoundToInt(v[k].x*1000),Mathf.RoundToInt(v[k].y*1000),Mathf.RoundToInt(v[k].z*1000));
       if(porPosicao.TryGetValue(c,out var outro))pai[Raiz(k)]=Raiz(outro);else porPosicao[c]=k;
    }
    var subs=new int[v.Length];
    for(int s=0;s<m.subMeshCount;s++){
       var tri=m.GetTriangles(s);
       for(int k=0;k<tri.Length;k++)subs[tri[k]]=s;
       for(int k=0;k+2<tri.Length;k+=3){pai[Raiz(tri[k])]=Raiz(tri[k+1]);pai[Raiz(tri[k+1])]=Raiz(tri[k+2]);}
    }
    var grupos=new System.Collections.Generic.Dictionary<int,Bounds>();
    var cont=new System.Collections.Generic.Dictionary<int,int>();
    var mat=new System.Collections.Generic.Dictionary<int,int>();
    for(int k=0;k<v.Length;k++){
       int r=Raiz(k);var w=p.transform.TransformPoint(v[k]);
       if(!grupos.ContainsKey(r)){grupos[r]=new Bounds(w,Vector3.zero);cont[r]=0;mat[r]=subs[k];}
       var b=grupos[r];b.Encapsulate(w);grupos[r]=b;cont[r]++;
    }
    sb.AppendLine("  componentes conexas: "+grupos.Count);
    foreach(var par in grupos.OrderBy(g=>g.Value.min.y).Take(14))
       sb.AppendLine("    peça v="+cont[par.Key]+" mat#"+mat[par.Key]+" centro("+Fmt(par.Value.center)+") tamanho("+Fmt(par.Value.size)+") min.y="+par.Value.min.y.ToString("0.00"));
    Object.DestroyImmediate(m);
 }
 public static void Rodar(){
    var args=System.Environment.GetCommandLineArgs();
    int i=System.Array.IndexOf(args,"-especie");
    string so=i>=0&&i+1<args.Length?args[i+1]:null;
    foreach(var e in Especie.Lista){
       if(so!=null&&e.modelo!=so)continue;
       var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Arte/"+e.modelo+".fbx");
       if(!prefab){Debug.Log("CRIATURA "+e.modelo+" SEM PREFAB");continue;}
       var o=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
       var sb=new StringBuilder();
       var peles=o.GetComponentsInChildren<SkinnedMeshRenderer>(true);
       var fixos=o.GetComponentsInChildren<MeshRenderer>(true);
       var perfil=GestosDaEspecie.Escolher(e,true,0);
       var caminho=AssetDatabase.GetAssetPath(prefab);
       var clipes=AssetDatabase.LoadAllAssetsAtPath(caminho).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__")).ToArray();
       AnimationClip Achar(string n){return n==null?null:clipes.FirstOrDefault(c=>c.name.EndsWith("|"+n)||c.name==n);}
       int v0,v1;
       var bind=Medir(o,peles,out v0);
       sb.AppendLine("CRIATURA "+e.modelo+" ("+e.nome+") peles="+peles.Length+" malhasFixas="+fixos.Length+" clipes="+clipes.Length+" vertices="+v0);
       sb.AppendLine("  bind  : "+Caixa(bind));
       var rep=Achar(perfil.descanso);
       if(rep){
          rep.SampleAnimation(o,0);
          var pose=Medir(o,peles,out v1);
          sb.AppendLine("  "+perfil.descanso+"@0: "+Caixa(pose)+"  (clipe "+rep.length.ToString("0.00")+"s, "+rep.frameRate+"fps)");
          sb.AppendLine("  desvio vertical do repouso contra bind: "+(pose.center.y-bind.center.y).ToString("0.00")+" ; razão de altura "+(pose.size.y/Mathf.Max(.0001f,bind.size.y)).ToString("0.00"));
       }else sb.AppendLine("  clipe de repouso ausente: "+perfil.descanso);
       foreach(var p in peles){
          var mats=p.sharedMaterials;
          string nomes=string.Join(" | ",mats.Select(m=>m?m.name+(m.mainTexture?"[tex]":"[sem tex]"):"NULO"));
          sb.AppendLine("  pele '"+p.name+"' sub="+(p.sharedMesh?p.sharedMesh.subMeshCount:0)+" mats="+mats.Length+" ossos="+p.bones.Length+" raiz="+(p.rootBone?p.rootBone.name:"-")+" :: "+nomes);
          if(p.sharedMesh&&mats.Length<p.sharedMesh.subMeshCount)sb.AppendLine("    !! FALTAM MATERIAIS: "+(p.sharedMesh.subMeshCount-mats.Length)+" submalha(s) sem material");
          int nulos=mats.Count(m=>!m);
          if(nulos>0)sb.AppendLine("    !! "+nulos+" material(is) nulo(s)");
       }
       if(rep){
          rep.SampleAnimation(o,0);
          foreach(var p in peles)Componentes(p,sb);
       }
       foreach(var t in o.GetComponentsInChildren<Transform>(true)){
          string n=t.name.ToLowerInvariant();
          if(n.Contains("foot")||n.Contains("paw")||n.Contains("pata")||n.Contains("toe")||n.Contains("hoof")||n.Contains("claw")||n.Contains("wing")||n.Contains("asa")||n=="hips"||n=="root"||n=="pelvis")
             sb.AppendLine("    osso "+t.name+" local("+Fmt(t.localPosition)+") mundo("+Fmt(t.position)+")");
       }
       if(so!=null){
          // Com -especie, lista a hierarquia de ossos com posição local de repouso.
          void Desce(Transform n,int nivel){
             sb.AppendLine("    ARVORE_OSSOS "+new string(' ',nivel*2)+n.name+" local("+Fmt(n.localPosition)+") rot("+Fmt(n.localEulerAngles)+")");
             foreach(Transform f in n)Desce(f,nivel+1);
          }
          foreach(var raiz in peles.Select(p=>p.rootBone).Where(r=>r).Distinct())Desce(raiz,0);
       }
       Debug.Log(sb.ToString());
       Object.DestroyImmediate(o);
    }
 }
}
