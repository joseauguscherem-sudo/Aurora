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
       if(c==Cor("d6b990"))Textura(m,"T_Brick_BaseColor",2,1,Color.white);
       if(c==Cor("708050"))Textura(m,"PathRocks_Diffuse",84,84,Cor("86ad65"));
       if(c==Cor("a4865f"))Textura(m,"PathRocks_Diffuse",1.5f,108,Cor("c7ae89"));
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
             m=new Material(Resources.Load<Material>("AuroraLit"));
             if(!string.IsNullOrEmpty(dados.imagem))m.mainTexture=Resources.Load<Texture2D>("Tintas/"+dados.imagem);
             else m.color=new Color(dados.cor[0],dados.cor[1],dados.cor[2]).gamma;
             m.SetFloat("_Smoothness",.15f);
             if(id=="Bush_Common")m.color=Cor("597d39");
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
    Forma(PrimitiveType.Cylinder,Vector3.down*.56f,new Vector3(1000,.5f,1000),Cor("708050"),terreno);
    var rng=new System.Random(194);
    for(int i=0;i<8;i++){
        var n=Norte(i);var l=Vector3.Cross(Vector3.up,n);
        Forma(PrimitiveType.Cylinder,n*286-Vector3.up*.5f,new Vector3(216,.47f,216),coresRegiao[i],terreno);
        var via=Forma(PrimitiveType.Cube,n*216-Vector3.up*.03f,new Vector3(6,.06f,432),Cor("a4865f"),terreno);
        via.forward=n;
        for(int k=0;k<68;k++){
           var p=n*(35+k*5.9f)+l*((k%2==0?1:-1)*(6+(float)rng.NextDouble()*(6+k*1.6f)));
           var t=Modelo(k%5==0?"Rock_Medium_1":k%4==0?"Bush_Common":i==4||i==7?"DeadTree_1":i==6?"Pine_4":"CommonTree_3",terreno,k%5==0?2:k%4==0?1:5+rng.Next(6));
           t.position=p;t.Rotate(0,rng.Next(360),0);
        }
        var marco=Forma(PrimitiveType.Cube,n*30+Vector3.up*3,new Vector3(.2f,6,.2f),Cor("513325"),terreno);
        marco.position+=l*4;Forma(PrimitiveType.Cube,marco.position+Vector3.up*1.5f+l,new Vector3(2,2.3f,.1f),coresRegiao[i],terreno).forward=n;
    }
    for(int i=0;i<8;i++){
       var n=Quaternion.Euler(0,22.5f,0)*Norte(i);
       var casa=new GameObject("Oakhaven").transform;casa.position=n*21;casa.forward=-n;casa.SetParent(terreno);
       Forma(PrimitiveType.Cube,Vector3.up*2,new Vector3(8,4,7),Cor("d6b990"),casa);
       Forma(PrimitiveType.Cube,new Vector3(0,4,3.55f),new Vector3(8.2f,.3f,.32f),Cor("533327"),casa);
       Forma(PrimitiveType.Cube,new Vector3(-2.8f,5,.2f),new Vector3(1,3,1),Cor("d6b990"),casa);
       for(int j=-1;j<=1;j+=2){
          Forma(PrimitiveType.Cube,new Vector3(j*2.5f,2,3.51f),new Vector3(1.35f,1.7f,.08f),Cor("533327"),casa);
          Forma(PrimitiveType.Cube,new Vector3(j*2.5f,2,3.62f),new Vector3(.07f,1.42f,.07f),Cor("533327"),casa);
          Forma(PrimitiveType.Cube,new Vector3(j*2,5,0),new Vector3(5.3f,.36f,8),Cor("943f30"),casa).localRotation=Quaternion.Euler(0,0,-j*30);
          Forma(PrimitiveType.Cube,new Vector3(j*2.5f,2,3.51f),new Vector3(1,1.35f,.1f),Cor("ffcb75"),casa);
          Forma(PrimitiveType.Cube,new Vector3(j*3.9f,2,3.51f),new Vector3(.3f,4,.3f),Cor("533327"),casa);
       }
       Forma(PrimitiveType.Cube,new Vector3(0,1.25f,3.53f),new Vector3(1.6f,2.5f,.1f),Cor("56342a"),casa);
    }
 }
 Vector3 Livre(Vector3 pos){
    for(int i=0;i<8;i++){
       var n=Quaternion.Euler(0,22.5f,0)*Norte(i);var l=Vector3.Cross(Vector3.up,n);
       var d=pos-n*21;float x=Vector3.Dot(d,l),z=Vector3.Dot(d,n);
       if(Mathf.Abs(x)<4.45f&&Mathf.Abs(z)<4.05f)
         pos+=4.45f-Mathf.Abs(x)<4.05f-Mathf.Abs(z)?l*(Mathf.Sign(x)*4.45f-x):n*(Mathf.Sign(z)*4.05f-z);
    }return pos;
 }
}
}
