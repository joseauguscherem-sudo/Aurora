using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 readonly Dictionary<Color,Material> materiais=new Dictionary<Color,Material>();
 readonly string[] montarias={"cervo","urso","lobo_alfa","javali_meshy"};
 readonly string[] nomesMontaria={"Cervo da Mata","Urso da Casca","Lobo Alfa","Javali de Ardósia"};
 readonly string[] regioes={"Estrada do Norte","Mata dos Sinos","Brejo das Lanternas","Vale do Ferro","Serra das Cinzas","Bosque da Lua","Picos do Inverno","Coroa Partida"};
 readonly Color[] coresRegiao={Cor("6f904a"),Cor("457858"),Cor("427775"),Cor("a58959"),Cor("904937"),Cor("5e537d"),Cor("a6c9d4"),Cor("6b454a")};
 Material Mat(Color c){
    Material m;
    if(!materiais.TryGetValue(c,out m)){
       m=new Material(Resources.Load<Material>("AuroraLit"));m.color=c;m.SetFloat("_Smoothness",.12f);materiais[c]=m;
       if(c==Cor("94897a"))Textura(m,"Rocks_Diffuse",2,2,Cor("d8ccb7"));
       if(c==Cor("d6b990"))Textura(m,"T_Brick_BaseColor",2,1,Color.white);


       if(c==Cor("b6a48c"))Textura(m,"T_UnevenBrick_BaseColor",6,6,Cor("f1dfbf"));
       if(c==Cor("943f30"))Textura(m,"T_Brick_BaseColor",2,3,Cor("e7663d"));
    }return m;
 }
 void Textura(Material m,string id,float x,float y,Color tint){
    m.mainTexture=Resources.Load<Texture2D>("Vila/"+id);m.mainTextureScale=new Vector2(x,y);m.color=tint;
 }
 Transform Forma(PrimitiveType tipo,Vector3 pos,Vector3 escala,Color c,Transform pai=null){
    var obj=GameObject.CreatePrimitive(tipo);var t=obj.transform;t.SetParent(pai,false);
    t.localPosition=pos;t.localScale=escala;
    Destroy(obj.GetComponent<Collider>());obj.GetComponent<Renderer>().sharedMaterial=Mat(c);
    return t;
 }
 Transform Modelo(string id,Transform pai,float altura){
    var prefab=Resources.Load<GameObject>("Arte/"+id);
    if(!prefab){Debug.LogError("Modelo ausente "+id);return Forma(PrimitiveType.Capsule,Vector3.up*altura/2,Vector3.one*altura/2,Color.magenta,pai);}
    var raiz=new GameObject(id).transform;
    var suporte=new GameObject("Ajuste").transform;suporte.SetParent(raiz,false);
    var obj=Instantiate(prefab,suporte,false);
    var anim=obj.GetComponentInChildren<Animation>();
    if(anim){
       anim.Stop();Animar(raiz,id.StartsWith("chefe_")?"Flying":"Idle");
       anim.Sample();
    }
    var rs=obj.GetComponentsInChildren<Renderer>();
    if(rs.Length>0){
       Bounds b=default;bool iniciou=false;
       foreach(var r in rs){
          if(r is SkinnedMeshRenderer skin){
             skin.updateWhenOffscreen=true;
             var mesh=new Mesh();skin.BakeMesh(mesh);
             foreach(var v in mesh.vertices){
                var w=skin.transform.TransformPoint(v);
                if(!iniciou)b=new Bounds(w,Vector3.zero);
                b.Encapsulate(w);iniciou=true;
             }
             Destroy(mesh);
          }else{
             if(!iniciou)b=r.bounds;
             b.Encapsulate(r.bounds);iniciou=true;
          }
       }
       float k=altura/Mathf.Max(.01f,b.size.y);
       suporte.localPosition=-new Vector3(b.center.x,b.min.y,b.center.z)*k;
       // Os clipes FBX do Blender usam centímetros nos ossos e metros na raiz.
       float unidades=anim&&b.size.y>35?100f:1f;
       // Neste FBX há uma segunda conversão de centímetros na raiz animada.
       if(id=="sapo_bestiario"&&b.size.y>5000)unidades*=100;
       if(id=="urso"||id=="roedor"||id=="salamandra"){
          suporte.localPosition+=Vector3.up*(b.min.y*k);
       }
       suporte.localScale=Vector3.one*(k*unidades);
       Colorir(id,rs);
       if(!registrados.Contains(id)){
          registrados.Add(id);
          Debug.Log("MODELO "+id+" "+b+" escala "+k+" texturas "+Resources.LoadAll<Texture2D>("Arte/"+id).Length+" base "+rs[0].sharedMaterial.mainTexture);
       }
    }
    raiz.SetParent(pai,false);return raiz;
 }
 readonly HashSet<string> registrados=new HashSet<string>();
 [System.Serializable] class Tinta {public string nome,imagem;public float[] cor;}
 [System.Serializable] class Paleta {public Tinta[] itens;}
 readonly Dictionary<string,Material> importados=new Dictionary<string,Material>();
 readonly Dictionary<string,Paleta> paletas=new Dictionary<string,Paleta>();
 void Colorir(string id,Renderer[] rs){
    if(!paletas.TryGetValue(id,out var paleta)){
       var mapa=Resources.Load<TextAsset>("Tintas/"+id);if(!mapa)return;
       paletas[id]=paleta=JsonUtility.FromJson<Paleta>(mapa.text);
    }
    if(paleta.itens.Length==0)return;
    foreach(var r in rs){
       var mats=r.sharedMaterials;
       for(int i=0;i<mats.Length;i++){
          if(!mats[i])continue;
          var key=id+"/"+mats[i].name;
          if(!importados.TryGetValue(key,out var m)){
             var dados=System.Array.Find(paleta.itens,x=>x.nome==mats[i].name)??paleta.itens[Mathf.Min(i,paleta.itens.Length-1)];
             m=new Material(Resources.Load<Material>(dados.nome.Contains("Leaves")?"Folhagem":"AuroraLit"));
             if(!string.IsNullOrEmpty(dados.imagem))m.mainTexture=Resources.Load<Texture2D>("Tintas/"+dados.imagem);
             else m.color=new Color(dados.cor[0],dados.cor[1],dados.cor[2]).gamma;
             m.SetFloat("_Smoothness",.15f);
             if(dados.nome.Contains("Leaves")){
                m.SetFloat("_AlphaClip",1);m.SetFloat("_Cutoff",.35f);
                m.EnableKeyword("_ALPHATEST_ON");m.SetFloat("_Cull",0);
                m.renderQueue=2450;m.color=Cor("aabb85");
             }
             if(id.StartsWith("meshy_")||id=="lobo_meshy"||id=="lobo_alfa"||id.StartsWith("chefe_")){
                  float luz=id.StartsWith("meshy_")?1.72f:1.31f;
                  m.SetColor("_BaseColor",new Color(luz,luz,luz,1));m.SetFloat("_Smoothness",.29f);
               }
               if(dados.nome.EndsWith("_pele")){
                  m.color=id=="corvo"?Cor("6c4934"):id=="roedor"?Cor("855239"):Cor("3e3029");
               }
               int matLuz=dados.nome.IndexOf("_luz_");
               if(matLuz>=0&&dados.nome.Length==matLuz+11)m.color=Cor(dados.nome.Substring(matLuz+5));
               if(dados.nome.Contains("_pelo_")||dados.nome.Contains("_casca_"))m.SetColor("_BaseColor",new Color(1.62f,1.56f,1.45f,1));
               if(dados.nome.Contains("Lona acolchoada"))m.color=Cor("782c39");
             if(dados.nome.Contains("Couro encerado"))m.color=Cor("422f28");
             if(dados.nome.Contains("Hair"))m.color=Cor("573426");
             importados[key]=m;
          }
          mats[i]=m;
       }
       r.sharedMaterials=mats;
    }
 }
 void Animar(Transform t,string parte){
    var a=t.GetComponentInChildren<Animation>(); if(!a)return;
    foreach(AnimationState s in a)if(s.name.ToLowerInvariant().Contains(parte.ToLowerInvariant())&&!s.name.Contains("Crouch")&&!s.name.Contains("HitReact")){
       if(!a.IsPlaying(s.name)){
         s.wrapMode=parte=="Attack"||parte=="Shoot"?WrapMode.Once:WrapMode.Loop;
         a.CrossFade(s.name,.14f);
       }return;
    }
    if(parte=="Gallop")Animar(t,"Walk");
    if(parte=="Walk")Animar(t,"Jog");
    if(parte=="Jog")Animar(t,"Run");
    if(parte=="Attack")Animar(t,"Ataque");
 }
 Vector3 Norte(int i){return Quaternion.Euler(0,i*45,0)*Vector3.forward;}
 void Mundo(){
    Vila();
    Forma(PrimitiveType.Cylinder,Vector3.down*.075f,new Vector3(29,.09f,29),Cor("b6a48c"));
    for(int j=0;j<48;j++){
       var ang=Quaternion.Euler(0,j*7.5f,0);
       var borda=Forma(PrimitiveType.Cube,ang*Vector3.forward*12+Vector3.up*.012f,new Vector3(1.51f,.03f,.38f),Cor("695940"));
       borda.rotation=ang;
    }
    var terreno=new GameObject("Oito fronteiras").transform;
    MontarMarcos(terreno);Portais(terreno);Paisagem(terreno);
    for(int i=0;i<8;i++){
        var n=Norte(i);var l=Vector3.Cross(Vector3.up,n);

        var marco=Forma(PrimitiveType.Cube,n*30+Vector3.up*3,new Vector3(.2f,6,.2f),Cor("513325"),terreno);
        marco.position+=l*4;Forma(PrimitiveType.Cube,marco.position+Vector3.up*1.5f+l,new Vector3(2,2.3f,.1f),coresRegiao[i],terreno).forward=n;
    }
    for(int i=0;i<8;i++){
       var n=Quaternion.Euler(0,22.5f,0)*Norte(i);
       var casa=new GameObject("Oakhaven").transform;casa.position=n*21;casa.forward=-n;casa.SetParent(terreno);
       float andar=i%3==1?3.2f:0;
       Color vigas=Cor("533327"),pedra=Cor("94897a");
       Color telha=i%3==0?Cor("40536a"):i%3==1?Cor("63544b"):Cor("943f30");
       Forma(PrimitiveType.Cube,Vector3.up*(2+andar/2),new Vector3(8,4+andar,7),Cor("d6b990"),casa);
       Forma(PrimitiveType.Cube,Vector3.up*.32f,new Vector3(8.22f,.64f,7.15f),pedra,casa);
       for(int lado=-1;lado<=1;lado+=2){
          for(int j=0;j<5;j++){
             float w=7.6f-j*1.5f;
             Forma(PrimitiveType.Cube,new Vector3(0,4.18f+andar+.42f*j,lado*3.44f),new Vector3(w,.44f,.13f),Cor("bf9660"),casa);
          }
          Forma(PrimitiveType.Cube,new Vector3(0,5+andar,lado*3.57f),new Vector3(.21f,2.26f,.23f),vigas,casa);
          Forma(PrimitiveType.Cube,new Vector3(0,4+andar,lado*3.56f),new Vector3(8.5f,.23f,.24f),vigas,casa);
          for(int j=-1;j<=1;j++){
             Forma(PrimitiveType.Cube,new Vector3(lado*4,2+andar/2,j*3.36f),new Vector3(.22f,4+andar,.27f),vigas,casa);
          }
          if(andar>0){
             Forma(PrimitiveType.Cube,new Vector3(lado*2,5.55f,3.55f),new Vector3(1.6f,1.85f,.18f),vigas,casa);
             Forma(PrimitiveType.Cube,new Vector3(lado*2,5.55f,3.66f),new Vector3(1.3f,1.5f,.12f),Cor("ffd786"),casa);
             Forma(PrimitiveType.Cube,new Vector3(lado*2,5.55f,3.75f),new Vector3(.11f,1.5f,.12f),vigas,casa);
          }
          Forma(PrimitiveType.Cube,new Vector3(lado*1,1.38f,3.62f),new Vector3(.2f,2.75f,.22f),vigas,casa);
          Forma(PrimitiveType.Cube,new Vector3(lado*2.5f,1.13f,3.74f),new Vector3(1.8f,.19f,.47f),vigas,casa);
       }
       for(int j=-2;j<=2;j++){
          var tecido=j%2==0?tons[(i+1)%6]:Cor("fff1c2");
          Forma(PrimitiveType.Cube,new Vector3(j*.51f,2.92f,4.13f),new Vector3(.52f,.12f,1.37f),tecido,casa).localRotation=Quaternion.Euler(15,0,0);
          Forma(PrimitiveType.Cube,new Vector3(j*.51f,2.63f,4.78f),new Vector3(.52f,.29f,.1f),tecido,casa);
       }
       Forma(PrimitiveType.Sphere,new Vector3(.62f,1.2f,3.67f),Vector3.one*.18f,ouro,casa);
       Forma(PrimitiveType.Cube,new Vector3(0,.12f,3.8f),new Vector3(2.45f,.24f,.64f),pedra,casa);
       Forma(PrimitiveType.Cube,new Vector3(0,4,3.55f),new Vector3(8.2f,.3f,.32f),Cor("533327"),casa);
       Forma(PrimitiveType.Cube,new Vector3(-2.8f,5+andar,.2f),new Vector3(1,3,1),Cor("d6b990"),casa);
       for(int j=-1;j<=1;j+=2){
          Forma(PrimitiveType.Cube,new Vector3(j*2.5f,2,3.51f),new Vector3(1.35f,1.7f,.08f),Cor("533327"),casa);
          Forma(PrimitiveType.Cube,new Vector3(j*2.5f,2,3.62f),new Vector3(.07f,1.42f,.07f),Cor("533327"),casa);
          Forma(PrimitiveType.Cube,new Vector3(j*2,5+andar,0),new Vector3(5.3f,.36f,8),telha,casa).localRotation=Quaternion.Euler(0,0,-j*30);
          Forma(PrimitiveType.Cube,new Vector3(j*2.5f,2,3.51f),new Vector3(1,1.35f,.1f),Cor("ffcb75"),casa);
          Forma(PrimitiveType.Cube,new Vector3(j*3.9f,2,3.51f),new Vector3(.3f,4,.3f),Cor("533327"),casa);
       }
       Forma(PrimitiveType.Cube,new Vector3(0,1.25f,3.53f),new Vector3(1.6f,2.5f,.1f),Cor("56342a"),casa);
    }
 }
 bool CaminhoAberto(Vector3 origem,Vector3 alvo){
    if(gruta>=0)return false;
    if(muralhaAtiva!=null&&muralhaAtiva.Cruza(origem.x,origem.z,alvo.x,alvo.z))return false;
    var rumo=alvo-origem;
    if(origem.sqrMagnitude<Mathf.Pow(29+rumo.magnitude,2)){
       for(int i=0;i<8;i++){
          var n=Quaternion.Euler(0,22.5f,0)*Norte(i);var l=Vector3.Cross(Vector3.up,n);
          var p=origem-n*21;var q=alvo-n*21;
          if(Contato.CruzaCasa(Vector3.Dot(p,l),Vector3.Dot(p,n),Vector3.Dot(q,l),Vector3.Dot(q,n)))return false;
       }
    }
    Vector3 plano=Vector3.ProjectOnPlane(rumo,Vector3.up);
    var centro=fonte-origem;
    float u=Mathf.Clamp01(Vector3.Dot(centro,plano)/Mathf.Max(.0001f,plano.sqrMagnitude));
    if((Vector3.ProjectOnPlane(centro,Vector3.up)-plano*u).sqrMagnitude<.34f*.34f)return false;
    int trechos=Mathf.CeilToInt(rumo.magnitude/1.25f);
    for(int j=1;j<trechos;j++){
       var ponto=origem+rumo*((float)j/trechos);
       if(Altura(ponto)>ponto.y+.98f)return false;
    }
    return true;
 }
 Vector3 LimitarCamera(Vector3 foco,Vector3 vista){
    var vetor=vista-foco;
    float d=vetor.magnitude;
    if(d<.01f)return vista;
    var eixo=vetor/d;
    bool vila=foco.sqrMagnitude<(d+29)*(d+29);
    float teto=d;
    if(vila){
       for(int i=0;i<8;i++){
          var n=Quaternion.Euler(0,22.5f,0)*Norte(i);
          var l=Vector3.Cross(Vector3.up,n);
          var p=foco-n*21;
          float x=Vector3.Dot(p,l),z=Vector3.Dot(p,n);
          float vx=Vector3.Dot(eixo,l),vz=Vector3.Dot(eixo,n);
          if(!Contato.CruzaCasa(x,z,x+vx*teto,z+vz*teto))continue;
          float a=0,b=teto;
          for(int j=0;j<9;j++){
             float meio=(a+b)*.5f;
             if(Contato.CruzaCasa(x,z,x+vx*meio,z+vz*meio))b=meio;
             else a=meio;
          }
          if(foco.y+a*eixo.y<6.2f+(i%3==1?3.2f:0))teto=Mathf.Max(.56f,a-.08f);
       }
    }
    for(float s=.55f;s<teto;s+=.34f){
       var ponto=foco+eixo*s;
       if(ponto.y<Altura(ponto)+.34f)return foco+eixo*Mathf.Max(.55f,s-.35f);
       if(vila&&ponto.y<2.65f){
          float r=ponto.y<.88f?2.28f:1.02f;
          if(Vector3.ProjectOnPlane(ponto-fonte,Vector3.up).sqrMagnitude<r*r)return foco+eixo*Mathf.Max(.55f,s-.36f);
       }
    }
    return foco+eixo*teto;
 }
 Vector3 Livre(Vector3 pos){
    for(int i=0;i<8;i++){
       var n=Quaternion.Euler(0,22.5f,0)*Norte(i);var l=Vector3.Cross(Vector3.up,n);
       var d=pos-n*21;float x=Vector3.Dot(d,l),z=Vector3.Dot(d,n);
       if(Mathf.Abs(x)<Contato.MeiaLargura&&Mathf.Abs(z)<Contato.MeioFundo)
         pos+=Contato.MeiaLargura-Mathf.Abs(x)<Contato.MeioFundo-Mathf.Abs(z)?l*(Mathf.Sign(x)*Contato.MeiaLargura-x):n*(Mathf.Sign(z)*Contato.MeioFundo-z);
    }
    if(muralhaAtiva!=null){float mx=pos.x,mz=pos.z;muralhaAtiva.Empurrar(ref mx,ref mz,Muralha.MeioHeroi);pos.x=mx;pos.z=mz;}
    return Chao(ContornarFonte(pos));
 }
}
}
