using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 Material ceu,folhas;
 readonly Transform[] aves=new Transform[6];
 readonly Light[] lampadas=new Light[8];
 void Paisagem(Transform raiz){
    ceu=new Material(Resources.Load<Shader>("Firmamento"));
    RenderSettings.skybox=ceu;cam.clearFlags=CameraClearFlags.Skybox;
    RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
    RenderSettings.ambientSkyColor=Cor("c0d3eb");
    RenderSettings.ambientEquatorColor=Cor("a59e98");
    RenderSettings.ambientGroundColor=Cor("867159");
    sol.shadowStrength=.72f;
    folhas=new Material(Resources.Load<Shader>("Prado"));

    var soloMat=new Material(Resources.Load<Material>("AuroraLit"));
    soloMat.SetFloat("_Smoothness",.02f);
    // O plano padrão do Unity tem UV invertido nos dois eixos.
    const int tam=1024;
    var mapa=new Texture2D(tam,tam,TextureFormat.RGBA32,true);
    var pixels=new Color32[tam*tam];
    Color baseSolo=Cor("879450");
    Color terra=Cor("b28b60"),sulco=Cor("8d6c47");
    for(int z=0;z<tam;z++)for(int x=0;x<tam;x++){
       float a=500-(x+.5f)*1000/tam,b=500-(z+.5f)*1000/tam;
       float n=Mathf.PerlinNoise(x*.052f,z*.052f);
       float ang=Mathf.Atan2(a,b)*4/Mathf.PI+8+(n-.5f)*.39f;
       int i=Mathf.FloorToInt(ang);
       Color regiao=Color.Lerp(coresRegiao[i%8],coresRegiao[(i+1)%8],Mathf.SmoothStep(0,1,(ang-i-.27f)*2.18f));
       float faixa=(Mathf.Sqrt(a*a+b*b)-40+n*35)/102;
       var c=Color.Lerp(baseSolo,regiao,Mathf.SmoothStep(0,1,faixa));
       float u=Mathf.Abs(a),v=Mathf.Abs(b);
       float eixo=Mathf.Min(Mathf.Min(u,v),Mathf.Abs(u-v)*.7071f);
       float trilha=Mathf.Abs(eixo+(n-.5f)*1.95f);
       Color estrada=Color.Lerp(terra,sulco,Mathf.Clamp01(1-Mathf.Abs(trilha-1.5f)*1.4f));
       c=Color.Lerp(c,estrada,Mathf.SmoothStep(0,1,(3.5f-trilha)*.78f));
       pixels[z*tam+x]=c*(.67f+n*.43f+.27f*Mathf.PerlinNoise(x*.38f,z*.38f));
    }
    mapa.SetPixels32(pixels);mapa.Apply(true,true);soloMat.mainTexture=mapa;
    GerarSolo(raiz,soloMat);
    var rng=new System.Random(2203);
    for(int i=0;i<8;i++){
       Vector3 n=Norte(i),l=Vector3.Cross(Vector3.up,n);
       for(int k=0;k<36;k++){
          float d=30+k*11;
          Vector3 centro=n*d+l*((k%2==0?1:-1)*(9+(float)rng.NextDouble()*d*.30f));
          for(int j=0;j<4;j++){
             Vector3 p=centro+n*rng.Next(-6,7)+l*rng.Next(-4,5);
             if(PertoDeMarco(p,7)||Margem(p)<8||System.Array.Exists(bocas,q=>(q-p).sqrMagnitude<121))continue;
             bool arvore=j<2;
             string id=arvore?(i==7||i==4?"DeadTree_1":i==6||rng.Next(3)==0?"Pine_4":"CommonTree_3"):j==2?"Bush_Common":"Rock_Medium_1";
             var t=Modelo(id,raiz,arvore?rng.Next(6,14):.65f+(float)rng.NextDouble()*1.5f);
             t.position=Chao(p);t.Rotate(0,rng.Next(360),0);
          }
       }
       for(int k=0;k<8;k++)Prado(raiz,i,k,rng);
       var poste=n*16+l*3.8f;
       Forma(PrimitiveType.Cylinder,poste+Vector3.up*1.52f,new Vector3(.17f,3.1f,.17f),Cor("553825"),raiz);
       var lamp=Forma(PrimitiveType.Cube,poste+Vector3.up*3.1f,new Vector3(.45f,.76f,.45f),Cor("ffcf69"),raiz);
       Forma(PrimitiveType.Cube,poste+Vector3.up*3.53f,new Vector3(.63f,.12f,.63f),Cor("483128"),raiz);
       var luz=lampadas[i]=lamp.gameObject.AddComponent<Light>();
       luz.color=Cor("ffae49");luz.range=7;
    }
    for(int j=0;j<aves.Length;j++){
       aves[j]=Modelo("corvo",raiz,.72f);Animar(aves[j],"Fly");
    }
    Ambiente();
 }
 void Prado(Transform raiz,int reg,int faixa,System.Random rng){
    var n=Norte(reg);var l=Vector3.Cross(Vector3.up,n);
    var v=new List<Vector3>();var c=new List<Color32>();var indices=new List<int>();
    Color flor=tons[reg%6],verde=Color.Lerp(coresRegiao[reg],Cor("a1af55"),.38f);
    for(int j=0;j<340;j++){
       float d=19+faixa*53+(float)rng.NextDouble()*53;
       float lado=(j%2==0?1:-1)*(3.8f+(float)rng.NextDouble()*Mathf.Min(62,d*.32f));
       Vector3 p=n*d+l*lado;
       if(d<27 && Mathf.Abs(lado)>5 || PertoDeMarco(p,2)||Margem(p)<8)continue;
       for(int k=0;k<12;k++){
          Vector3 dir=Norte(rng.Next(8)),b=p+dir*(float)rng.NextDouble()*1.45f;
          b.y=Altura(b);float alt=.16f+(float)rng.NextDouble()*.44f;
          Vector3 largura=Vector3.Cross(dir,Vector3.up)*.067f;
          int m=v.Count;
          v.Add(b-largura-Vector3.up*.06f);v.Add(b+largura-Vector3.up*.06f);v.Add(b+Vector3.up*alt+dir*.12f);
          Color tom=verde*(.72f+(float)rng.NextDouble()*.38f);
          tom.a=0;c.Add(tom);c.Add(tom);var topo=j%9==0?flor:tom*1.23f;topo.a=1;c.Add(topo);
          indices.Add(m);indices.Add(m+1);indices.Add(m+2);
       }
    }
    var malha=new Mesh();malha.SetVertices(v);malha.SetColors(c);malha.SetTriangles(indices,0);malha.UploadMeshData(true);
    var obj=new GameObject("Prado");obj.transform.SetParent(raiz,false);
    obj.AddComponent<MeshFilter>().sharedMesh=malha;
    obj.AddComponent<MeshRenderer>().sharedMaterial=folhas;
 }
 void Ambiente(){
    float s=Time.time;
    float tarde=.5f+.5f*Mathf.Sin(s*.018f);
    sol.transform.rotation=Quaternion.Euler(49-26*tarde,146+18*Mathf.Sin(s*.009f),0);
    sol.color=Color.Lerp(Cor("fff2d6"),Cor("ffbd80"),tarde);
    ceu.SetVector("_Astro",-sol.transform.forward);
    RenderSettings.fogColor=Color.Lerp(Cor("c8deed"),Cor("f1c7a2"),tarde);
    ceu.SetColor("_Horizonte",RenderSettings.fogColor);
    for(int j=0;j<lampadas.Length;j++)lampadas[j].intensity=(1.1f+tarde*3)+.15f*Mathf.Sin(s*7+j);
    for(int j=0;j<aves.Length;j++){
       float ang=s*.17f+j*.28f;
       Vector3 dir=new Vector3(Mathf.Cos(ang),0,Mathf.Sin(ang));
       aves[j].position=dir*(32+j*2)+Vector3.up*(13+j+Mathf.Sin(s+j));
       aves[j].forward=Vector3.Cross(dir,Vector3.up);
    }
    for(int i=0;i<8;i++){
       fogos[i].localScale=new Vector3(.75f,.64f+.18f*Mathf.Sin(s*8+i),.75f);
       fogos[i].localRotation=Quaternion.Euler(0,s*48,0);
    }
    for(int i=0;i<24;i++){
       var gema=gemas[i];bool mostrar=!treino && (h==null||!h.Visitou(i));
       if(gema.gameObject.activeSelf!=mostrar)gema.gameObject.SetActive(mostrar);
       if(!mostrar)continue;
       gema.localPosition=Vector3.up*(2.25f+.18f*Mathf.Sin(s*2+i));
       gema.localRotation=Quaternion.Euler(45,55*s,35);
    }
 }
}
}
