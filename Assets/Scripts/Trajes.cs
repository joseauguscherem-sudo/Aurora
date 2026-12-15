using System.Collections.Generic;
using UnityEngine;
namespace Aurora {
public partial class Jogo {
 // Perfis em metros. Cada camada acompanha uma articulação sem herdar a escala do FBX.
 readonly Dictionary<string,Mesh> moldes=new Dictionary<string,Mesh>();
 readonly List<Transform> pecas=new List<Transform>();
 Transform cintura,cabeca;
 Quaternion ajusteAdorno;
 float alturaSaia;
 readonly Transform[] punhos=new Transform[2],luvas=new Transform[2],dedos=new Transform[2];
 readonly List<Transform> falanges=new List<Transform>();
 void Manoplas(Color couro,Color metal,Color borda){
    falanges.Clear();
    for(int i=0;i<2;i++){
       var mao=i==0?maoArco:maoCorda;
       foreach(Transform dedo in mao){
          if(dedo.name.StartsWith("middle_01"))dedos[i]=dedo;
          if(dedo.name.Contains("_01_"))falanges.Add(dedo);
       }
       var raiz=punhos[i]=new GameObject("Braçadeira").transform;
       raiz.SetParent(corpo,false);
       Perfil("Braçal",raiz,Vector3.zero,metal,new Vector3(.064f,-.125f,.064f),new Vector3(.093f,.115f,.093f));
       Perfil("Aro",raiz,Vector3.zero,borda,new Vector3(.094f,.086f,.094f),new Vector3(.096f,.108f,.096f));
       Perfil("Pulso",raiz,Vector3.zero,borda,new Vector3(.069f,-.123f,.069f),new Vector3(.07f,-.103f,.07f));
       var luva=luvas[i]=new GameObject("Luva").transform;luva.SetParent(corpo,false);
       Forma(PrimitiveType.Sphere,Vector3.zero,new Vector3(.112f,.15f,.094f),couro,luva);
       for(int j=0;j<4;j++){
          var no=Forma(PrimitiveType.Capsule,new Vector3((j-1.5f)*.026f,.043f,.015f),new Vector3(.029f,.043f,.03f),Cor("583a2a"),luva);
          no.localRotation=Quaternion.Euler(69,0,0);
       }
       var polegar=Forma(PrimitiveType.Capsule,new Vector3(i==0?.046f:-.046f,.008f,.033f),new Vector3(.046f,.05f,.046f),couro,luva);
       polegar.localRotation=Quaternion.Euler(38,0,i==0?25:-25);
    }
 }
 void AjustarMaos(){
    foreach(var f in falanges)f.localScale=Vector3.one*.34f;
    for(int i=0;i<2;i++){
       var mao=i==0?maoArco:maoCorda;
       var v=(mao.parent.position-mao.position).normalized;
       punhos[i].position=mao.position+v*.126f;punhos[i].up=v;
       Vector3 palma=dedos[i]?(dedos[i].position-mao.position).normalized:-v;
       luvas[i].position=mao.position+palma*.074f;luvas[i].rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(mao.forward,palma).normalized,palma);
    }
 }
 Transform Perfil(string chave,Transform pai,Vector3 pos,Color cor,params Vector3[] aneis){
    if(!moldes.TryGetValue(chave,out var malha)){
       const int N=24;
       var uv=new List<Vector2>();
       var pontos=new List<Vector3>();var faces=new List<int>();
       for(int a=0;a<aneis.Length;a++){
          var r=aneis[a];
          for(int i=0;i<=N;i++){
             float f=2*Mathf.PI*i/N;
             pontos.Add(new Vector3(Mathf.Sin(f)*r.x,r.y,Mathf.Cos(f)*r.z));
             uv.Add(new Vector2((float)i/N,Mathf.InverseLerp(aneis[0].y,aneis[aneis.Length-1].y,r.y)));
             if(a==0||i==N)continue;
             int u=(a-1)*(N+1)+i,v=u+1;
             faces.AddRange(new[]{u,v,u+N+1,v,v+N+1,u+N+1});
          }
       }
       // Fecha o lado interno, visível com a câmera abaixo do chapéu ou do ombro.
       if(chave=="Aba"||chave=="Orla"||chave=="Segunda placa"||chave=="Braçal"){
          var r=aneis[0];
          int inicio=pontos.Count;
          for(int i=0;i<=N;i++){
             float f=2*Mathf.PI*i/N;
             pontos.Add(pontos[i]);uv.Add(new Vector2(i/(float)N,.2f));
             pontos.Add(new Vector3(Mathf.Sin(f)*r.x*.32f,r.y+.012f,Mathf.Cos(f)*r.z*.32f));
             uv.Add(new Vector2(i/(float)N,.6f));
             if(i==N)break;
             int k=inicio+2*i;
             faces.AddRange(new[]{k,k+1,k+2,k+1,k+3,k+2});
          }
       }
       malha=new Mesh{name=chave};malha.SetVertices(pontos);malha.SetTriangles(faces,0);
       malha.SetUVs(0,uv);malha.RecalculateNormals();
       var normais=malha.normals;
       for(int a=0;a<aneis.Length;a++){
          int k=a*(N+1);
          normais[k]=normais[k+N]=(normais[k]+normais[k+N]).normalized;
       }
       malha.normals=normais;
       if(chave=="Sobreveste"){
          faces.Reverse();malha.subMeshCount=2;malha.SetTriangles(faces,1);
       }
       malha.UploadMeshData(true);moldes.Add(chave,malha);
    }
    var t=new GameObject(chave).transform;t.SetParent(pai,false);t.localPosition=pos;
    t.gameObject.AddComponent<MeshFilter>().sharedMesh=malha;
    var superficie=t.gameObject.AddComponent<MeshRenderer>();
    var exterior=Acabamento(chave=="Chapéu alto"?"Chapéu":chave,cor);
    if(chave=="Sobreveste")superficie.sharedMaterials=new[]{exterior,Mat(Color.Lerp(Color.black,cor,.3f))};
    else superficie.sharedMaterial=exterior;
    return t;
 }
 Transform BaseRoupa(string nomeParte){
    var t=new GameObject(nomeParte).transform;t.SetParent(corpo,false);pecas.Add(t);return t;
 }
 void Trajar(){
    pecas.Clear();
    foreach(var b in gesto.GetComponentsInChildren<Transform>()){
       if(b.name=="pelvis")cintura=b;
       if(b.name=="Head")cabeca=b;

    }
    ajusteAdorno=Quaternion.Inverse(cabeca.rotation)*jogador.rotation;
    alturaSaia=montado?.48f:1;
    var metal=F==0?Cor("48596d"):F==4?Cor("e8dcc0"):Cor("2a283a");
    var fio=F==0||F==4?Cor("dba65a"):Color.Lerp(tons[F],Color.white,.22f);
    var couro=Cor("472a21");
    var fundoRoupa=new[]{Cor("3d4857"),Cor("255037"),Cor("243669"),Cor("301f45"),Cor("ece1bf"),Cor("123c45")}[F];
    Manoplas(couro,metal,fio);
    var torso=BaseRoupa("Gibão");
    var cinturaVisual=BaseRoupa("Cinto");
    var topo=BaseRoupa("Adorno");
    var veste=F==0?metal:fundoRoupa;
    Perfil("Colete",torso,Vector3.zero,veste,new Vector3(.214f,-.477f,.185f),new Vector3(.22f,-.34f,.198f),new Vector3(.257f,-.155f,.219f),new Vector3(.278f,-.042f,.216f),new Vector3(.164f,.054f,.169f));
    Perfil("Gola",torso,Vector3.zero,fio,new Vector3(.196f,.034f,.186f),new Vector3(.168f,.056f,.174f),new Vector3(.118f,.083f,.129f));
    Perfil("Cinto largo",cinturaVisual,Vector3.zero,couro,new Vector3(.236f,-.045f,.217f),new Vector3(.226f,.071f,.215f));
    var fivela=Forma(PrimitiveType.Cube,new Vector3(0,.012f,.226f),new Vector3(.088f,.088f,.022f),fio,cinturaVisual);
    fivela.localRotation=Quaternion.Euler(0,0,45);
    if(F==2||F==4||F==5){
       Perfil("Sobreveste",cinturaVisual,Vector3.zero,fundoRoupa,new Vector3(.454f,-.55f,.415f),new Vector3(.343f,-.23f,.32f),new Vector3(.209f,0,.163f));
       Perfil("Barra",cinturaVisual,Vector3.zero,fio,new Vector3(.465f,-.567f,.428f),new Vector3(.454f,-.536f,.419f));
    }
    for(int j=0;j<2;j++){
       var ombro=BaseRoupa("Ombreira");
       float tamanho=F==0?1.04f:F==1||F==3?.68f:.84f;
       ombro.localScale=Vector3.one*tamanho;
       Perfil("Placa",ombro,Vector3.zero,metal,new Vector3(.177f,-.12f,.194f),new Vector3(.165f,.008f,.177f),new Vector3(.11f,.089f,.118f),new Vector3(0,.122f,0));
       Perfil("Orla",ombro,Vector3.zero,fio,new Vector3(.18f,-.126f,.198f),new Vector3(.18f,-.099f,.198f));
       if(F==0)Perfil("Segunda placa",ombro,Vector3.zero,Cor("283649"),new Vector3(.16f,-.19f,.172f),new Vector3(.15f,-.098f,.165f));
       if(F==2||F==5){
          var prisma=Forma(PrimitiveType.Cube,new Vector3(0,.044f,0),new Vector3(.085f,F==5?.34f:.23f,.085f),tons[F],ombro);
          prisma.GetComponent<MeshFilter>().sharedMesh=Cristal();prisma.localRotation=Quaternion.Euler(-25,0,(j==0?1:-1)*32);
       }
    }
    if(F==1){
       var aljava=Perfil("Aljava",torso,new Vector3(.27f,-.18f,-.33f),couro,new Vector3(.06f,-.29f,.063f),new Vector3(.091f,.24f,.092f));
       aljava.localRotation=Quaternion.Euler(-12,0,-24);
       for(int j=-2;j<=2;j++){
          var haste=Forma(PrimitiveType.Cylinder,new Vector3(j*.034f,.3f,0),new Vector3(.014f,.21f,.014f),Cor("bf9063"),aljava);
          haste.localRotation=Quaternion.Euler(0,0,-j*3);
          Forma(PrimitiveType.Cube,new Vector3(j*.042f,.463f,0),new Vector3(.028f,.11f,.017f),fio,aljava);
       }
    }
    if(F==2){
       bool volumoso=h.rosto==3||h.rosto==0&&h.modelo==2;
       Perfil(volumoso?"Chapéu alto":"Chapéu",topo,Vector3.down*.028f,fundoRoupa,new Vector3(.34f,.165f,.34f),new Vector3(.18f,.195f,volumoso?.235f:.19f),new Vector3(.145f,.32f,volumoso?.205f:.145f),new Vector3(0,.58f,0));
       Perfil("Aba",topo,Vector3.down*.028f,fio,new Vector3(.345f,.148f,.345f),new Vector3(.345f,.165f,.345f),new Vector3(.18f,.184f,.18f));
    }
    if(F==4){
       var aro=Fita(topo,fio,.058f,49);
       for(int j=0;j<=48;j++){
          float a=j*Mathf.PI/24;
          aro.SetPosition(j,new Vector3(.235f*Mathf.Sin(a),.19f+.23f*Mathf.Cos(a),-.203f));
       }
    }
    if(F==3||F==0){
       var golaAlta=F==3?fundoRoupa:Cor("29364d");
       Perfil("Lenço",torso,Vector3.zero,golaAlta,new Vector3(.196f,.052f,.184f),new Vector3(.162f,.089f,.154f),new Vector3(.136f,.113f,.132f));
    }
    if(F==0||F==3){
       for(int j=-1;j<=1;j+=2){
          var alca=Forma(PrimitiveType.Cube,new Vector3(j*.124f,-.104f,.191f),new Vector3(.046f,.252f,.028f),couro,torso);
          alca.localRotation=Quaternion.Euler(0,j*22,-j*42);
          Forma(PrimitiveType.Sphere,new Vector3(j*.144f,-.088f,.201f),Vector3.one*.027f,fio,torso);
       }
    }
    if(F==5){
       Perfil("Diadema",topo,Vector3.zero,metal,new Vector3(.14f,.146f,.156f),new Vector3(.151f,.192f,.154f));
       Perfil("Filigrana",topo,Vector3.zero,fio,new Vector3(.149f,.179f,.155f),new Vector3(.153f,.192f,.158f));
       for(int j=-1;j<=1;j++){
          var crista=Forma(PrimitiveType.Cube,new Vector3(j*.123f,.165f,j==0?.155f:.08f),new Vector3(.052f,j==0?.093f:.175f,.056f),j==0?fio:metal,topo);
          crista.GetComponent<MeshFilter>().sharedMesh=Cristal();
          crista.localRotation=Quaternion.Euler(-13,0,-j*21);
       }
    }
    var broche=Forma(PrimitiveType.Cube,new Vector3(0,-.115f,.232f),new Vector3(.073f,.073f,.023f),fio,torso);
    broche.localRotation=Quaternion.Euler(0,0,45);
    Forma(PrimitiveType.Sphere,new Vector3(0,-.115f,.252f),Vector3.one*.042f,tons[F],torso);
 }
 void VestesEmMovimento(Vector3 meio,Vector3 direita){
    if(pecas.Count!=5||!cintura||!cabeca)return;
    Vector3 eixo=(meio-cintura.position).normalized;
    var frente=Vector3.Cross(direita,eixo);
    var rot=Quaternion.LookRotation(frente,eixo);
    pecas[0].SetPositionAndRotation(meio,rot);
    Vector3 eixoCinto=montado||pose=="Roll"?eixo:Vector3.Slerp(eixo,Vector3.up,.7f);
    pecas[1].SetPositionAndRotation(cintura.position+eixo*.081f,Quaternion.FromToRotation(eixo,eixoCinto)*rot);
    pecas[2].SetPositionAndRotation(cabeca.position,cabeca.rotation*ajusteAdorno);
    pecas[3].SetPositionAndRotation(ombroE.position,Quaternion.FromToRotation(eixo,(ombroE.position-maoArco.parent.position).normalized)*rot);
    pecas[4].SetPositionAndRotation(ombroD.position,Quaternion.FromToRotation(eixo,(ombroD.position-maoCorda.parent.position).normalized)*rot);
    AjustarMaos();
    if(pecas[1].childCount>2){
       float alvo=montado||pose=="Roll"?.48f:Mathf.Lerp(1,.78f,passada);
       alturaSaia=Mathf.Lerp(alturaSaia,alvo,1-Mathf.Exp(-16*Time.deltaTime));
       var giro=Quaternion.Euler(6*passada,0,3*passada*Mathf.Sin(tempo*11));
       for(int i=2;i<pecas[1].childCount;i++){
          var parte=pecas[1].GetChild(i);
          parte.localScale=new Vector3(1,alturaSaia,1+passada*.16f);
          parte.localRotation=giro;
       }
    }
 }
}
}
