using UnityEngine;
using System.Collections;
namespace Aurora {
public partial class Jogo {
 readonly Salto salto=new Salto();
 float pousoAte;
 bool TentarSaltar(){
    if(montado||gruta>=0||pendente>=0||tempo<esquiva||tempo<ataqueAte||tempo<pousoAte||energia<12)return false;
    if(!salto.Comecar(jogador.position.y))return false;
    energia-=12;corpo.localPosition=Vector3.zero;
    foreach(var perna in pernas)perna.apoiada=false;
    Som("pulo",.4f);return true;
 }
 void AtualizarSalto(float dt){
    if(!salto.Ativo)return;
    var pos=jogador.position;
    pos.y=salto.Avancar(dt,pos.y);
    jogador.position=pos;
    if(!salto.Ativo){
       pousoAte=tempo+.18f;
       Som("passo",.63f);proximoPasso=tempo+.17f;
       if(pos.y<-.37f&&Margem(pos)<6&&!Ponte(pos)){
          pos.y=-.29f;StartCoroutine(Respingo(pos,sessaoVisual));
       }
    }
 }
 sealed class Perna {
    public Transform pe,ponta,coxa;
    public float peso,desnivel;
    public Vector3 ancora,normal;
    public bool apoiada;
 }
 readonly Perna[] pernas={new Perna(),new Perna()};
 bool corrigirTronco;
 float proximoPasso;
 int contatosPe;
 void PrepararPassos(){
    corrigirTronco=false;proximoPasso=tempo;contatosPe=0;
    var ossos=gesto.GetComponentsInChildren<Transform>();
    for(int i=0;i<2;i++){
       string lado=i==0?"_l":"_r";
       var perna=pernas[i];
       perna.apoiada=false;perna.peso=perna.desnivel=0;
       perna.pe=perna.ponta=perna.coxa=null;
       foreach(var t in ossos){
          if(t.name=="foot"+lado)perna.pe=t;
          if(t.name=="ball"+lado)perna.ponta=t;
          if(t.name=="thigh"+lado)perna.coxa=t;
       }
    }
 }
 float PisoDePasso(Vector3 p){return gruta>=0?fundoGruta.y:Chao(p).y;}
 void ApoiarPassos(){
    bool ciclo=CicloDePasso(pose);
    if(ciclo&&corrigirTronco){
       float giro=Vector3.SignedAngle(corpo.forward,jogador.forward,Vector3.up);
       peito.rotation=Quaternion.AngleAxis(Mathf.Clamp(giro,-60,60)*.72f,Vector3.up)*peito.rotation;
    }
    float baseY=jogador.position.y;
    float ajusteAnterior=corpo.localPosition.y;
    float baixo=0;
    foreach(var perna in pernas){
       if(!perna.pe||!perna.ponta||!perna.coxa)return;
       var pe=perna.pe.position;
       var ponta=perna.ponta.position;
       var centro=Vector3.Lerp(pe,ponta,.63f);
       float altura=Mathf.Min(pe.y-.086f,ponta.y-.018f)-baseY-ajusteAnterior;
       perna.peso=pose=="Roll"?0:Ritmo.Apoio(altura);
       float y=PisoDePasso(centro);
       perna.desnivel=Mathf.Clamp(y-baseY,-.21f,.21f)*perna.peso;
       baixo=Mathf.Min(baixo,perna.desnivel);
       if(!ciclo||perna.peso<.12f)perna.apoiada=false;
       if(ciclo&&perna.peso>.67f&&!perna.apoiada){
          perna.ancora=centro;perna.apoiada=true;
          if(tempo>=proximoPasso){
             contatosPe++;proximoPasso=tempo+.145f;
             bool agua=gruta<0&&y<-.37f&&Margem(centro)<6&&!Ponte(centro);
             Som("passo",agua?.17f:passada>.85f?.37f:.26f);
             if(agua)StartCoroutine(Respingo(new Vector3(centro.x,-.29f,centro.z),sessaoVisual));
          }
       }
       float dx=PisoDePasso(centro+Vector3.right*.12f)-PisoDePasso(centro-Vector3.right*.12f);
       float dz=PisoDePasso(centro+Vector3.forward*.12f)-PisoDePasso(centro-Vector3.forward*.12f);
       perna.normal=Vector3.RotateTowards(Vector3.up,new Vector3(-dx,.24f,-dz).normalized,.43f,0);
    }
    float ajuste=Mathf.MoveTowards(ajusteAnterior,baixo*.76f,Time.deltaTime*1.85f);
    corpo.localPosition=Vector3.up*ajuste;
    foreach(var perna in pernas){
       if(perna.peso<.01f)continue;
       var pe=perna.pe;
       var centro=Vector3.Lerp(pe.position,perna.ponta.position,.63f);
       var corrige=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(Vector3.up,perna.normal),perna.peso);
       var destino=centro+corrige*(pe.position-centro)+Vector3.up*(perna.desnivel-ajuste*perna.peso);
       if(perna.apoiada){
          var arrasto=Vector3.ProjectOnPlane(perna.ancora-centro,Vector3.up);
          destino+=Vector3.ClampMagnitude(arrasto,.079f)*perna.peso;
       }
       if((destino-pe.position).sqrMagnitude<.000001f)continue;
       var rotacao=corrige*pe.rotation;
       Vector3 polo=Vector3.ProjectOnPlane(pe.parent.position-perna.coxa.position,pe.position-perna.coxa.position);
       if(polo.sqrMagnitude<.0001f)polo=corpo.forward;
       Alcancar(perna.coxa,pe,destino,polo);
       pe.rotation=rotacao;
    }
 }
 IEnumerator Respingo(Vector3 pos,int sessao){
    var raiz=new GameObject("Passo no rio").transform;raiz.position=pos;
    var onda=Fita(raiz,Cor("98ebf4"),.1f,25);
    var gotas=new LineRenderer[5];
    for(int j=0;j<gotas.Length;j++)gotas[j]=Fita(raiz,Cor("d2fcff"),.048f,3);
    for(float t=0;t<.44f&&sessao==sessaoVisual&&tela==Tela.Mundo;t+=Time.deltaTime){
       float u=t/.44f;
       onda.widthMultiplier=.09f*(1-u);
       for(int j=0;j<25;j++){
          float a=j*Mathf.PI/12;
          onda.SetPosition(j,new Vector3(Mathf.Sin(a),0,Mathf.Cos(a))*(.09f+u*.62f));
       }
       for(int j=0;j<gotas.Length;j++){
          var v=Quaternion.Euler(0,72*j,0)*Vector3.forward*(.66f+.2f*j)+Vector3.up*(1.7f+.25f*j);
          for(int k=0;k<3;k++){
             float s=Mathf.Max(0,t-k*.035f);
             gotas[j].SetPosition(k,v*s-Vector3.up*6.7f*s*s);
          }
          gotas[j].widthMultiplier=.056f*(1-u);
       }
       yield return null;
    }
    Destroy(raiz.gameObject);
 }
}
}
