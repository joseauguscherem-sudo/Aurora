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
       m=new Material(Shader.Find("Standard"));m.color=c;m.SetFloat("_Glossiness",.12f);materiais[c]=m;
    }return m;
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
    var obj=Instantiate(prefab,raiz,false);
    var rs=obj.GetComponentsInChildren<Renderer>();
    if(rs.Length>0){
       var b=rs[0].bounds;foreach(var r in rs)b.Encapsulate(r.bounds);
       float k=altura/Mathf.Max(.01f,b.size.y);
       obj.transform.localPosition=(obj.transform.localPosition-new Vector3(b.center.x,b.min.y,b.center.z))*k;
       obj.transform.localScale*=k;
    }
    raiz.SetParent(pai,false);return raiz;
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
       for(int j=-1;j<=1;j+=2){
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
