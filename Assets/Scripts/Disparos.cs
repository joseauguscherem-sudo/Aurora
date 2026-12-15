using UnityEngine;
namespace Aurora {
public partial class Jogo {
 bool emVoo;
 float fimVoo,inicioVoo;
 Vector3 origemVoo,saidaVoo,destinoVoo,pontoAlvo;
 Transform projetil;
 LineRenderer nucleo,esteira,heliceA,heliceB;
 Vector3 lateralVoo,verticalVoo;
 void CancelarVoo(){
    emVoo=false;
    if(projetil)Destroy(projetil.gameObject);
    projetil=null;
 }
 void Disparar(Inimigo alvo){
    emVoo=true;inicioVoo=tempo;origemVoo=jogador.position;
    saidaVoo=maoArco.position;
    pontoAlvo=alvo.t.position;
    destinoVoo=pontoAlvo+Vector3.up*Mathf.Clamp(alvo.e.altura*.53f,.37f,2.6f);
    fimVoo=tempo+Contato.Viagem(Vector3.Distance(origemVoo,pontoAlvo),F==1);
    Vector3 frente=(destinoVoo-saidaVoo).normalized;
    lateralVoo=Vector3.Cross(Vector3.up,frente).normalized;
    verticalVoo=Vector3.Cross(frente,lateralVoo);
    projetil=new GameObject("Disparo de "+Caminhos.Familias[F]).transform;
    var cor=F==1?Cor("38e668"):F==2?Cor("297bff"):F==4?Cor("ffad2e"):Cor("28dcb1");
    nucleo=Fita(projetil,Color.white,F==1?.075f:.155f,13);
    esteira=Fita(projetil,cor,F==1?.26f:.48f,13);
    heliceA=Fita(projetil,cor,.055f,13);heliceB=Fita(projetil,cor,.055f,13);
    foreach(var r in new[]{nucleo,esteira,heliceA,heliceB}){
       r.useWorldSpace=true;
       var largura=r.widthMultiplier;
       r.startWidth=largura*.07f;r.endWidth=largura;
       if(r!=nucleo){r.startColor=new Color(cor.r,cor.g,cor.b,.18f);r.endColor=cor;}
    }
    Som(F==1?"arco_soltar":"carga_pronta",.52f);
    AnimarDisparo();
 }
 void AnimarDisparo(){
    float u=Mathf.InverseLerp(inicioVoo,fimVoo,tempo);
    float cauda=Mathf.Min(.81f,2.85f/Mathf.Max(.1f,Vector3.Distance(saidaVoo,destinoVoo)));
    for(int j=0;j<13;j++){
       float v=j/12f,t=Mathf.Max(0,u-cauda*(1-v));
       float arco=(F==1?.07f:.21f)*4*t*(1-t);
       var p=Vector3.Lerp(saidaVoo,destinoVoo,t)+Vector3.up*arco;
       float a=t*21+v*7;
       var raio=(lateralVoo*Mathf.Cos(a)+verticalVoo*Mathf.Sin(a))*(F==1?.069f:.22f)*Mathf.Sin(Mathf.PI*v);
       nucleo.SetPosition(j,p);esteira.SetPosition(j,p);
       heliceA.SetPosition(j,p+raio);heliceB.SetPosition(j,p-raio);
    }
 }
 void ConcluirVoo(){
    var alvo=alvoPendente;
    pendente=-1;alvoPendente=null;
    CancelarVoo();
    // A direção foi decidida no lançamento. Virar a câmera depois não desvia o disparo.
    if(alvo==null||!alvo.t||alvo.hp<=0)return;
    float tolerancia=Mathf.Clamp(alvo.e.altura*.45f,.74f,2.6f);
    if((alvo.t.position-pontoAlvo).sqrMagnitude>tolerancia*tolerancia||!CaminhoAberto(origemVoo,alvo.t.position)){
       Pulso(destinoVoo,.46f,tons[F],.15f);return;
    }
    AplicarGolpe(0,alvo,false,origemVoo);
 }
}
}
