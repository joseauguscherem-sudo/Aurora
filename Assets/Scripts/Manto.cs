using UnityEngine;
namespace Aurora {
public partial class Jogo {
 Mesh tecido;
 Transform gola;
 const int col=19,fil=16;
 Vector3 direcaoCapa;
 float arrastoCapa;
 readonly Vector3[] dobras=new Vector3[col*fil],normaisPano=new Vector3[col*fil];
 float enrolado;
 readonly float[] comprimentos={.87f,.54f,1.05f,.59f,.96f,1.14f};
 void Tecer(){
    if(tecido)Destroy(tecido);
    gola=new GameObject("Manto").transform;gola.SetParent(corpo,false);
    tecido=new Mesh{name="Lã, debrum e bordado"};tecido.MarkDynamic();
    var pano=new System.Collections.Generic.List<int>();
    var uv=new Vector2[col*fil];
    for(int j=0;j<fil;j++)for(int i=0;i<col;i++)uv[j*col+i]=new Vector2(i/(col-1f),j/(fil-1f));
    for(int j=0;j<fil-1;j++)for(int i=0;i<col-1;i++){
       int a=j*col+i;
       pano.AddRange(new[]{a,a+1,a+col,a+col,a+1,a+col+1});
    }
    tecido.vertices=dobras;tecido.uv=uv;
    tecido.subMeshCount=2;tecido.SetTriangles(pano,0);
    pano.Reverse();tecido.SetTriangles(pano,1);
    gola.gameObject.AddComponent<MeshFilter>().sharedMesh=tecido;
    gola.gameObject.AddComponent<MeshRenderer>();
    direcaoCapa=-jogador.forward;arrastoCapa=enrolado=0;
    AtualizarCorManto();AtualizarManto();
 }
 void AtualizarCorManto(){
    var tinta=Color.Lerp(tons[F],tons[h.cor],.82f);
    gola.GetComponent<MeshRenderer>().sharedMaterials=new[]{
       Acabamento("Manto",Color.Lerp(Cor("140f25"),tinta,.49f)),Mat(Color.Lerp(Cor("140f25"),tinta,.13f))
    };
 }
 void AtualizarManto(){
    if(!gola||!ombroD||!ombroE)return;
    bool rola=pose=="Roll";
    enrolado=Mathf.MoveTowards(enrolado,rola?1:0,Time.deltaTime*(rola?16:7));

    var meio=(ombroD.position+ombroE.position)*.5f;
    Vector3 lateral=(ombroD.position-ombroE.position).normalized;
    VestesEmMovimento(meio,lateral);
    if(rola)direcaoCapa=-jogador.forward;
    float dt=Time.deltaTime;
    direcaoCapa=Vector3.RotateTowards(-jogador.forward,direcaoCapa,.86f,0);
    direcaoCapa=Vector3.Slerp(direcaoCapa,-jogador.forward,1-Mathf.Exp(-8*dt));
    arrastoCapa=Mathf.Lerp(arrastoCapa,passada,1-Mathf.Exp(-9*dt));
    float vento=tela==Tela.Criar?Time.unscaledTime:tempo;
    var eixo=(meio-cintura.position).normalized;
    var atras=-Vector3.Cross(lateral,eixo).normalized;
    float largura=Mathf.Clamp(Vector3.Distance(ombroD.position,ombroE.position)*.69f,.255f,.35f);
    float comprimento=montado?.51f:comprimentos[F];
    bool longa=!montado&&(F==2||F==4||F==5);
    for(int j=0;j<fil;j++){
       float t=j/(fil-1f);
       for(int i=0;i<col;i++){
          float u=i/(col-1f)*2-1;
          float ondula=Mathf.Sin(vento*4.3f-5*t+u*2)*(.016f+.07f*arrastoCapa)*t;
          float prega=.027f*Mathf.Cos(u*12+t*1.8f);
          float arrasto=.2f+Mathf.Min(1,t*12)*.068f+t*((longa?.283f:.16f)+.31f*arrastoCapa)+prega*Mathf.Clamp01(t*5)+ondula-.048f*u*u;
          float caimento=t*comprimento*(1-.23f*u*u-.12f*arrastoCapa);
          var centro=Vector3.Lerp(meio,cintura.position+Vector3.up*.49f,Mathf.Clamp01(t*1.65f));
          Vector3 pos=centro+lateral*(u*largura*(1+t*.44f))+Vector3.Slerp(atras,direcaoCapa,t*.78f)*arrasto+
             Vector3.up*(.044f-caimento+.045f*(1-u*u)+ondula*.4f);
          if(enrolado>0){
             // Na cambalhota o tecido se dobra junto às costas e acompanha a coluna.
             var dobrado=meio-eixo*(t*.59f-.04f)+lateral*(u*largura*.88f)+atras*(.24f-.07f*u*u+.038f*Mathf.Sin(9*t+u));
             pos=Vector3.Lerp(pos,dobrado,Mathf.SmoothStep(0,1,enrolado));
             pos.y=Mathf.Max(pos.y,jogador.position.y+.018f);
          }
          dobras[j*col+i]=gola.InverseTransformPoint(pos);
       }
    }
    // Face e forro têm a mesma malha e sentidos opostos. A soma automática cancelaria as normais.
    for(int j=0;j<fil;j++)for(int i=0;i<col;i++){
       int k=j*col+i;
       Vector3 horizontal=dobras[i==col-1?k:k+1]-dobras[i==0?k:k-1];
       Vector3 vertical=dobras[j==fil-1?k:k+col]-dobras[j==0?k:k-col];
       Vector3 normal=Vector3.Cross(horizontal,vertical).normalized;
       normaisPano[k]=normal.sqrMagnitude>.5f?normal:Vector3.back;
    }
    tecido.vertices=dobras;tecido.normals=normaisPano;tecido.RecalculateBounds();
 }
}
}
