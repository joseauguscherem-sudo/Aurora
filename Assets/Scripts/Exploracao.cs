using UnityEngine;
namespace Aurora {
public partial class Jogo {
 readonly Vector3[] locais=new Vector3[24];
 readonly Transform[] fogos=new Transform[8];
 readonly Transform[] gemas=new Transform[24];
 readonly string[] locaisTipo={"Acampamento","Ruínas","Geodo"};
 int proximoLocal=-1;
 float distanciaLocal;
 bool PertoDeMarco(Vector3 p,float raio){
    foreach(var q in locais)if((q-p).sqrMagnitude<raio*raio)return true;
    return false;
 }
 Mesh ponta;
 Mesh Cristal(){
    if(ponta)return ponta;
    var vertices=new System.Collections.Generic.List<Vector3>();
    var faces=new System.Collections.Generic.List<int>();
    for(int j=0;j<6;j++){
       var a=Quaternion.Euler(0,60*j,0)*Vector3.forward*.5f;
       var b=Quaternion.Euler(0,60*(j+1),0)*Vector3.forward*.5f;
       var c=a*.9f+Vector3.up*.72f;var d=b*.9f+Vector3.up*.72f;
       vertices.AddRange(new[]{a,b,c,c,b,d,c,d,Vector3.up+Vector3.right*.09f});
    }
    for(int i=0;i<vertices.Count;i++)faces.Add(i);
    ponta=new Mesh();ponta.SetVertices(vertices);ponta.SetTriangles(faces,0);ponta.RecalculateNormals();
    return ponta;
 }
 void MontarMarcos(Transform pai){
    for(int i=0;i<24;i++){
       int tipo=i%3;var n=Norte(i/3);var l=Vector3.Cross(Vector3.up,n);
       Vector3 p=locais[i]=n*(62+tipo*127)+l*((i%2==0?1:-1)*(15+tipo*12));
       var raiz=new GameObject(locaisTipo[tipo]+" • "+regioes[i/3]).transform;
       raiz.SetParent(pai,false);raiz.position=p;raiz.forward=n;
       var pedra=Cor("94897a");var madeira=Cor("60402c");
       gemas[i]=Forma(PrimitiveType.Cube,Vector3.up*2,Vector3.one*.52f,ouro,raiz);
       if(tipo==0){
          for(int j=-1;j<=1;j+=2){
             Forma(PrimitiveType.Cube,new Vector3(j,1.15f,3),new Vector3(.14f,3.5f,4),coresRegiao[i/3],raiz).localRotation=Quaternion.Euler(0,0,j*37);
             Forma(PrimitiveType.Cube,new Vector3(j*2.4f,.26f,0),new Vector3(.48f,.52f,3),madeira,raiz);
          }
          for(int k=0;k<9;k++)Forma(PrimitiveType.Sphere,Quaternion.Euler(0,k*40,0)*Vector3.forward*.84f,Vector3.one*.55f,pedra,raiz);
          var fogo=Forma(PrimitiveType.Sphere,Vector3.up*.34f,new Vector3(1,.86f,1),Cor("ff8334"),raiz);
          fogos[i/3]=fogo;
          for(int k=0;k<5;k++){
             var dir=Quaternion.Euler(0,k*72,0)*Vector3.forward;
             var chama=Forma(PrimitiveType.Cube,dir*.29f+Vector3.up*.41f,new Vector3(.26f,.73f+.14f*(k%3),.24f),k%2==0?Cor("ffbf34"):Cor("ff6219"),fogo);
             chama.up=(Vector3.up-dir*.33f).normalized;
          }
          var luz=fogo.gameObject.AddComponent<Light>();luz.color=Cor("ff9529");luz.range=6;luz.intensity=4;
       }else if(tipo==1){
          for(int j=0;j<6;j++){
             var b=new Vector3(j%2==0?-3:3,0,(j/2-1)*3);
             float alt=j<2?5:1+j*.46f;
             var entulho=Modelo("Rock_Medium_1",raiz,.65f+.12f*j);
             entulho.localPosition=b+Vector3.right*(j%2==0?-1:1);
             entulho.localRotation=Quaternion.Euler(0,j*42,0);
             Forma(PrimitiveType.Cylinder,b+Vector3.up*(alt-.41f),new Vector3(1.4f,.21f,1.4f),madeira,raiz);
             Forma(PrimitiveType.Cube,b+Vector3.up*.3f,new Vector3(1.8f,.6f,1.8f),pedra,raiz);
             Forma(PrimitiveType.Cylinder,b+Vector3.up*(alt*.5f),new Vector3(1.25f,alt,1.25f),pedra,raiz);
             Forma(PrimitiveType.Cube,b+Vector3.up*alt,new Vector3(1.6f,.45f,1.6f),pedra,raiz);
          }
          Forma(PrimitiveType.Cube,new Vector3(0,5.5f,-3),new Vector3(8,.74f,1.4f),pedra,raiz);
          Forma(PrimitiveType.Cylinder,Vector3.up*.57f,new Vector3(2,1.2f,2),pedra,raiz);
       }else{
          for(int j=0;j<8;j++){
             var v=Norte(j);
             float altura=2.1f+(j%3)*1.2f;
             Color tom=Color.Lerp(tons[(i+j%2)%6],Cor("3e326f"),.33f);
             var cristal=Forma(PrimitiveType.Cube,v*2.3f-Vector3.up*.15f,new Vector3(1.1f,altura,1.1f),tom,raiz);
             cristal.GetComponent<MeshFilter>().sharedMesh=Cristal();
             cristal.up=(Vector3.up+v*.38f).normalized;
             var veio=Fita(cristal,tons[(i+j%2)%6],.075f,3);
             veio.SetPosition(0,new Vector3(0,.08f,.51f));veio.SetPosition(1,new Vector3(0,.72f,.46f));
             veio.SetPosition(2,new Vector3(.09f,1,0));
             var rocha=Modelo("Rock_Medium_1",raiz,.72f+j%3*.18f);
             rocha.localPosition=v*2.4f;rocha.localRotation=Quaternion.Euler(0,j*53,0);
          }
       }
    }
 }
 void BuscarLocal(Vector3 p){
    proximoLocal=-1;distanciaLocal=70;
    for(int i=0;i<locais.Length;i++){
       if(h.Visitou(i))continue;
       float d=(locais[i]-p).magnitude;
       if(d>=distanciaLocal)continue;
       distanciaLocal=d;proximoLocal=i;
    }
    if(distanciaLocal<4)acao=locaisTipo[proximoLocal%3]+"   /   Explorar";
 }
 void Descobrir(){
    if(proximoLocal<0||distanciaLocal>=4||!h.Explorar(proximoLocal))return;
    string premio=proximoLocal%3==0?"+2 poções":proximoLocal%3==1?"+45 moedas":"+3 minérios";
    Aviso(regioes[proximoLocal/3]+"   •   "+premio+"   •   "+h.Descobertos+"/24");
    Som("nivel");Explodir(locais[proximoLocal]+Vector3.up,ouro,1.1f,4);
    Salvar();proximoLocal=-1;distanciaLocal=70;acao="";
 }
 void MostrarLocal(){
    Caixa(24,242,328,35,fundo);
    string dica="Descobertas   "+h.Descobertos+"/24";
    if(proximoLocal>=0){
       Vector3 v=locais[proximoLocal]-jogador.position;
       float a=Vector3.SignedAngle(jogador.forward,v,Vector3.up);
       string lado=Mathf.Abs(a)<15?"Em frente":Mathf.Abs(a)>150?"Atrás":a<0?"Esquerda":"Direita";
       dica=locaisTipo[proximoLocal%3]+"   •   "+lado+"   "+Mathf.RoundToInt(distanciaLocal)+" m   •   "+h.Descobertos+"/24";
    }
    Texto(37,246,dica,14,ouro);
 }
}
}
