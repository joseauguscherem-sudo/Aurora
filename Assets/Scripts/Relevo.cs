using UnityEngine;
namespace Aurora {
public partial class Jogo {
 const int Grade=501;
 readonly float[] alturas=new float[Grade*Grade];
 readonly Vector3[] bocas=new Vector3[4];
 float Canal(float x){return 92+Mathf.Sin(x*Mathf.PI/92)*5*Mathf.Cos(x*.072f);}
 float Margem(Vector3 p){return Mathf.Abs(Mathf.Abs(p.z)-Canal(p.x));}
 bool Ponte(Vector3 p){return Mathf.Abs(Mathf.Abs(p.z)-92)<10 && Mathf.Abs(p.x-Mathf.Round(p.x/92)*92)<2.8f && Mathf.Abs(p.x)<96;}
 float Cota(Vector3 p){
    float d=p.magnitude;
    if(d<40)return 0;
    float rio=Margem(p);
    if(rio<7)return Mathf.SmoothStep(-1.05f,0,(rio-3)/4);
    float fator=Mathf.SmoothStep(0,1,(d-40)/62)*Mathf.SmoothStep(0,1,(rio-10)/23);
    float x=Mathf.Abs(p.x),z=Mathf.Abs(p.z);
    float estrada=Mathf.Min(Mathf.Min(x,z),Mathf.Abs(x-z)*.7071f);
    float serra=Mathf.SmoothStep(0,1,(estrada-6)/60);
    float n=Mathf.PerlinNoise(30+p.x*.012f,50+p.z*.012f);
    float morro=4+9*Mathf.Sin(d*.032f)+serra*(14+43*n)+6*Mathf.PerlinNoise(p.x*.035f+60,p.z*.035f+60);
    morro+=Mathf.SmoothStep(0,1,(d-393)/88)*(32+55*n);
    foreach(var q in locais){
       float r=(p-q).sqrMagnitude;
       if(r<900)fator*=Mathf.SmoothStep(0,1,(Mathf.Sqrt(r)-8)/22);
    }
    foreach(var q in bocas){
       float r=(p-q).sqrMagnitude;
       if(r<1296)fator*=Mathf.SmoothStep(0,1,(Mathf.Sqrt(r)-10)/26);
    }
    return fator*morro;
 }
 // A movimentação usa os mesmos dois triângulos de cada célula da malha.
 float Altura(Vector3 p){
    float x=Mathf.Clamp((p.x+500)*.5f,0,499.999f),z=Mathf.Clamp((p.z+500)*.5f,0,499.999f);
    int i=(int)x+(int)z*Grade;float u=x-(int)x,v=z-(int)z;
    if(u+v<=1)return alturas[i]*(1-u-v)+alturas[i+1]*u+alturas[i+Grade]*v;
    return alturas[i+Grade+1]*(u+v-1)+alturas[i+1]*(1-v)+alturas[i+Grade]*(1-u);
 }
 Vector3 Chao(Vector3 p){p.y=Ponte(p)?.16f:Altura(p);return p;}
 void GerarSolo(Transform raiz,Material material){
    var verts=new Vector3[Grade*Grade];var uv=new Vector2[verts.Length];
    for(int z=0;z<Grade;z++)for(int x=0;x<Grade;x++){
       int i=x+Grade*z;
       var p=new Vector3(x*2-500,0,z*2-500);
       p.y=alturas[i]=Cota(p);verts[i]=p-Vector3.up*.045f;
       uv[i]=new Vector2(1-x/500f,1-z/500f);
    }
    // Setores com bordas compartilhadas e normais contínuas.
    const int lado=50,passo=lado+1;
    var faces=new int[lado*lado*6];int k=0;
    for(int z=0;z<lado;z++)for(int x=0;x<lado;x++){
       int i=x+passo*z;
       faces[k++]=i;faces[k++]=i+passo;faces[k++]=i+1;
       faces[k++]=i+1;faces[k++]=i+passo;faces[k++]=i+passo+1;
    }
    var v=new Vector3[passo*passo];var tUV=new Vector2[v.Length];var normais=new Vector3[v.Length];
    for(int b=0;b<500;b+=lado)for(int a=0;a<500;a+=lado){
       for(int z=0;z<=lado;z++)for(int x=0;x<=lado;x++){
          int i=x+passo*z,j=x+a+(z+b)*Grade;
          v[i]=verts[j];tUV[i]=uv[j];
          float dx=alturas[Mathf.Max(0,j-1)]-alturas[Mathf.Min(alturas.Length-1,j+1)];
          float dz=alturas[Mathf.Max(0,j-Grade)]-alturas[Mathf.Min(alturas.Length-1,j+Grade)];
          normais[i]=new Vector3(dx,4,dz).normalized;
       }
       var solo=new Mesh{vertices=v,uv=tUV,normals=normais,triangles=faces};
       solo.UploadMeshData(true);
       var obj=new GameObject("Serra e vales");obj.transform.SetParent(raiz,false);
       obj.AddComponent<MeshFilter>().sharedMesh=solo;obj.AddComponent<MeshRenderer>().sharedMaterial=material;
    }
    var agua=new Material(Resources.Load<Shader>("Correnteza"));
    for(int s=-1;s<=1;s+=2){
       var faixa=new Vector3[1002];var tris=new int[3000];
       for(int j=0;j<=500;j++){
          float x=2*j-500;int a=j*2;
          faixa[a]=new Vector3(x,-.36f,s*Canal(x)-7);
          faixa[a+1]=faixa[a]+Vector3.forward*14;
          if(j==500)continue;
          int t=j*6;tris[t]=a;tris[t+1]=a+1;tris[t+2]=a+2;tris[t+3]=a+2;tris[t+4]=a+1;tris[t+5]=a+3;
       }
       var rio=new GameObject(s>0?"Rio dos Sinos":"Rio das Cinzas");rio.transform.SetParent(raiz,false);
       rio.AddComponent<MeshFilter>().sharedMesh=new Mesh{vertices=faixa,triangles=tris};
       rio.AddComponent<MeshRenderer>().sharedMaterial=agua;
       for(int j=-1;j<=1;j++)Passarela(raiz,new Vector3(92*j,0,92*s));
       for(int x=-420;x<420;x+=7){
          int margem=x%2==0?1:-1;
          var p=new Vector3(x,0,s*Canal(x)+margem*6);
          if(Ponte(p))continue;
          var t=Modelo("Rock_Medium_1",raiz,.48f+Mathf.Abs(Mathf.Sin(x))*.86f);
          t.position=Chao(p);t.Rotate(0,x*17,0);
       }
    }
 }
 void Passarela(Transform raiz,Vector3 p){
    var madeira=Cor("734628");
    for(int j=0;j<25;j++){
       Forma(PrimitiveType.Cube,p+Vector3.forward*(j*.8f-9.6f),new Vector3(5.6f,.32f,.78f),j%2==0?madeira:Cor("985e35"),raiz);
    }
    for(int s=-1;s<=1;s+=2){
       var b=p+Vector3.right*s*2.65f;
       for(int i=-2;i<=2;i++){
          var poste=b+Vector3.forward*i*4.8f;
          Forma(PrimitiveType.Cube,poste,new Vector3(.34f,3,.34f),madeira,raiz);
          if(Mathf.Abs(i)==2)Forma(PrimitiveType.Cube,poste+Vector3.up*1.62f,Vector3.one*.38f,ouro,raiz);
       }
       Forma(PrimitiveType.Cube,b+Vector3.up*1.12f,new Vector3(.21f,.22f,20),madeira,raiz);
    }
 }
}
}
