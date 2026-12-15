using UnityEngine;
namespace Aurora {
public partial class Jogo {
 Mesh tecido;
 Transform gola;
 const int col=13,fil=12;
 readonly Vector3[] dobras=new Vector3[col*fil];
 readonly float[] comprimentos={.87f,.54f,1.05f,.59f,.96f,1.14f};
 void Tecer(){
    if(tecido)Destroy(tecido);
    gola=new GameObject("Manto").transform;gola.SetParent(corpo,false);
    tecido=new Mesh{name="Lã, debrum e bordado"};tecido.MarkDynamic();
    var pano=new System.Collections.Generic.List<int>();var borda=new System.Collections.Generic.List<int>();
    for(int j=0;j<fil-1;j++)for(int i=0;i<col-1;i++){
       int a=j*col+i;
       bool fita=i==0||i==col-2||j==fil-2||j==1||
         (j>=3&&j<=6&&Mathf.Abs(i-5.5f)+Mathf.Abs(j-4.5f)==2);
       var indices=fita?borda:pano;
       indices.AddRange(new[]{a,a+1,a+col,a+col,a+1,a+col+1});
    }
    tecido.vertices=dobras;tecido.subMeshCount=2;
    tecido.SetTriangles(pano,0);tecido.SetTriangles(borda,1);
    gola.gameObject.AddComponent<MeshFilter>().sharedMesh=tecido;
    var tinta=Color.Lerp(tons[F],tons[h.cor],.52f);
    var baseTecido=Color.Lerp(Cor("140f25"),tinta,.35f);
    gola.gameObject.AddComponent<MeshRenderer>().sharedMaterials=new[]{Mat(baseTecido),Mat(tinta)};
    AtualizarManto();
 }
 void AtualizarManto(){
    if(!gola||!ombroD||!ombroE)return;
    bool rola=pose=="Roll";
    gola.gameObject.SetActive(!rola);

    var meio=(ombroD.position+ombroE.position)*.5f;
    Vector3 lateral=(ombroD.position-ombroE.position).normalized;
    VestesEmMovimento(meio,lateral);
    if(rola)return;
    var atras=-Vector3.Cross(lateral,(meio-cintura.position).normalized).normalized;
    float largura=Mathf.Clamp(Vector3.Distance(ombroD.position,ombroE.position)*.69f,.255f,.35f);
    float comprimento=montado?.51f:comprimentos[F];
    for(int j=0;j<fil;j++){
       float t=j/(fil-1f);
       for(int i=0;i<col;i++){
          float u=i/(col-1f)*2-1;
          float ondula=Mathf.Sin(tempo*4.3f-5*t+u*2)*(.016f+.07f*passada)*t;
          float prega=.027f*Mathf.Cos(u*12+t*1.8f);
          float arrasto=.143f+Mathf.Min(1,t*6)*.096f+t*(.17f+.31f*passada)+prega+ondula-.063f*u*u;
          float caimento=t*comprimento*(1-.23f*u*u-.12f*passada);
          var centro=Vector3.Lerp(meio,cintura.position+Vector3.up*.49f,Mathf.Clamp01(t*1.65f));
          Vector3 pos=centro+lateral*(u*largura*(1+t*.44f))+Vector3.Slerp(atras,-jogador.forward,t*.55f)*arrasto+
             Vector3.up*(.044f-caimento+.045f*(1-u*u)+ondula*.4f);
          dobras[j*col+i]=gola.InverseTransformPoint(pos);
       }
    }
    tecido.vertices=dobras;tecido.RecalculateNormals();tecido.RecalculateBounds();
 }
}
}
