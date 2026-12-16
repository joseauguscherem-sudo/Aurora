using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 readonly Dictionary<string,AnimationClip> biblioteca=new Dictionary<string,AnimationClip>();
 Animation gesto;
 string pose="";
 float passada,anguloPrevia;
 int pendente=-1;
 float contato,orientacaoGolpe;
 Inimigo alvoPendente;
 Vector3 encaixe;Quaternion giroArco;
 Transform maoArco,maoCorda,arco,peito,ombroE,ombroD,antebracoD,armaMao;
 float pesoMira;
 void PrepararGestos(){
    if(biblioteca.Count==0){
       foreach(var pacote in new[]{"mov_animacoes","mov_animacoes2","mov_salto"})
         foreach(var clipe in Resources.LoadAll<AnimationClip>("Arte/"+pacote)){
            string nomeClipe=clipe.name.Substring(clipe.name.LastIndexOf('|')+1);
            biblioteca[nomeClipe]=clipe;
         }
    }
    gesto=corpo.GetComponentInChildren<Animation>();
    gesto.Stop();gesto.playAutomatically=false;gesto.cullingType=AnimationCullingType.AlwaysAnimate;
    foreach(var par in biblioteca)gesto.AddClip(par.Value,par.Key);
    pose="";pendente=-1;alvoPendente=null;CancelarVoo();
    maoArco=maoCorda=arco=peito=ombroE=ombroD=antebracoD=null;pesoMira=0;
    foreach(var t in gesto.GetComponentsInChildren<Transform>()){
       switch(t.name){
          case "spine_03":peito=t;break;
          case "upperarm_l":ombroE=t;break;
          case "upperarm_r":ombroD=t;break;
          case "hand_l":maoArco=t;break;
          case "hand_r":maoCorda=t;break;
          case "lowerarm_r":antebracoD=t;break;
       }
    }
    PrepararPassos();
    passada=0;
    Gesto(montado?"Sitting_Idle_Loop":Repouso(),true,1,true);gesto.Sample();
    if(peito)frenteNoPeito=peito.InverseTransformDirection(corpo.forward);
 }
 string Repouso(){return tela==Tela.Criar?"Idle_Loop":F==0||F==3?"Sword_Idle":F==1?"Idle_Loop":"Spell_Simple_Idle_Loop";}
 void Gesto(string nomeGesto,bool loop,float velocidade,bool reiniciar=false){
    var estado=gesto[nomeGesto];
    if(estado==null){Debug.LogError("Ação ausente "+nomeGesto);return;}
    estado.speed=velocidade;
    if(!reiniciar&&pose==nomeGesto)return;
    bool direto=pose=="";
    float faseInicial=velocidade<0?.999f:0;
    if(!direto&&CicloDePasso(nomeGesto)&&CicloDePasso(pose))faseInicial=Mathf.Repeat(gesto[pose].normalizedTime,1);
    pose=nomeGesto;
    estado.wrapMode=loop?WrapMode.Loop:WrapMode.ClampForever;
    estado.normalizedTime=faseInicial;
    if(direto)gesto.Play(nomeGesto);else gesto.CrossFade(nomeGesto,loop?.14f:.055f);
 }
 bool CicloDePasso(string nomeClipe){return nomeClipe=="Jog_Fwd_Loop"||nomeClipe=="Sprint_Loop"||nomeClipe=="Walk_Loop";}
 void Locomocao(Vector3 dir,float velocidade,bool corrida,float dt){
    bool movendo=velocidade>.25f;
    passada=Mathf.MoveTowards(passada,movendo?Mathf.Clamp01(velocidade/Ritmo.VelocidadeCorrida):0,dt*5);
    bool reterMira=tempo<combate||MouseDireito||tempo<ataqueAte;
    bool rolando=tempo<esquiva;
    var direcao=rolando?impulso:dir;
    float angulo=Vector3.SignedAngle(jogador.forward,direcao,Vector3.up);
    float giro=Ritmo.Direcao(angulo,reterMira&&!rolando,out bool recuar);
    if(!rolando&&(!movendo||tempo<ataqueAte||F==0&&MouseDireito||montado))giro=0;
    if(tempo<ataqueAte&&!rolando)giro=orientacaoGolpe;
    corpo.localRotation=Quaternion.RotateTowards(corpo.localRotation,Quaternion.Euler(0,giro,0),dt*(rolando?1900:tempo<ataqueAte?1320:850));
    corrigirTronco=reterMira&&movendo&&!rolando&&tempo>=ataqueAte;
    if(montado){
       Gesto("Sitting_Idle_Loop",true,1);
       float altura=h.montaria==0?.78f:h.montaria==1?1.03f:h.montaria==2?.77f:1.03f;
       corpo.localPosition=new Vector3(0,altura+passada*.05f*Mathf.Sin(tempo*11),.22f);
       return;
    }
    if(salto.Ativo){
       if(salto.Idade<.36f)Gesto("Jump_Start",false,gesto["Jump_Start"].length/.61f);
       else Gesto("Jump_Loop",true,1);
       return;
    }
    if(tempo<pousoAte&&tempo>=ataqueAte){
       Gesto("Jump_Land",false,gesto["Jump_Land"].length/.38f);return;
    }
    if(tempo<esquiva){
       Gesto("Roll",false,gesto["Roll"].length/.32f);
       return;
    }
    if(tempo<ataqueAte)return;
    if(F==0&&MouseDireito&&energia>2&&gruta<0){
       Gesto("Sword_Block",false,1.75f);
       var estado=gesto[pose];
       if(estado.normalizedTime>.38f){estado.normalizedTime=.38f;estado.speed=0;}
       return;
    }
    if(!movendo){Gesto(Repouso(),true,1);return;}
    bool agua=gruta<0&&Margem(jogador.position)<5&&!Ponte(jogador.position);
    string ciclo=agua?"Walk_Loop":corrida?"Sprint_Loop":"Jog_Fwd_Loop";
    float ritmo=Ritmo.Velocidade(velocidade,agua,corrida,naturalCorrida);
    Gesto(ciclo,true,recuar?-ritmo:ritmo);
 }
 void IniciarGolpe(int k,Inimigo alvo,bool perto,bool sup){
    if(k==0){combo=tempo-ultimoCorte<1.05f?(combo+1)%3:0;ultimoCorte=tempo;}
    orientacaoGolpe=alvo==null?0:Vector3.SignedAngle(jogador.forward,Vector3.ProjectOnPlane(alvo.t.position-jogador.position,Vector3.up),Vector3.up);
    int passo=k==0?combo:k==2?1:2;
    float duracao=sup?.83f:perto?(F==3?.34f:passo==2?.73f:.48f):.54f;
    float ponto=perto?(passo==0?.54f:passo==1?.45f:.32f):.46f;
    string acaoAnimada=perto?(passo==0?"Sword_Regular_A":passo==1?"Sword_Regular_B":"Sword_Regular_C"):
         sup?"Spell_Simple_Enter":"Spell_Simple_Shoot";
    Gesto(acaoAnimada,false,gesto[acaoAnimada].length/duracao,true);
    ataqueAte=tempo+duracao;contato=tempo+ponto*duracao;
    pendente=k;alvoPendente=alvo;
    if(F==1)Som("arco_puxar",.32f);
    else if(sup)Som("carga",.35f);
    else if(perto)Som("dash",.17f);
 }
 void ResolverGolpe(){
    int k=pendente;var alvo=alvoPendente;
    bool perto=F==0||F==3;
    float alcance=k==4?42:(perto?4:26)+(k>0?7:0);
    if(!AlvoValido(alvo,jogador.position,alcance,perto))alvo=null;
    if(k==0&&!perto&&alvo!=null){Disparar(alvo);return;}
    pendente=-1;alvoPendente=null;
    if(k==0&&alvo==null)return;
    AplicarGolpe(k,alvo,perto);
 }
 // Ajuste dos braços em dois segmentos, mantendo o comprimento real dos ossos.
 void Alcancar(Transform ombro,Transform mao,Vector3 destino,Vector3 polo){
    var cotovelo=mao.parent;
    Vector3 e=destino-ombro.position;
    float a=Vector3.Distance(ombro.position,cotovelo.position),b=Vector3.Distance(cotovelo.position,mao.position);
    if(a<.001f||b<.001f)return;
    float d=Mathf.Clamp(e.magnitude,Mathf.Abs(a-b)+.001f,a+b-.001f);
    float x=(a*a+d*d-b*b)/(2*d);
    var braco=e.normalized*x+Vector3.ProjectOnPlane(polo,e).normalized*Mathf.Sqrt(Mathf.Max(0,a*a-x*x));
    ombro.rotation=Quaternion.FromToRotation(cotovelo.position-ombro.position,braco)*ombro.rotation;
    cotovelo.rotation=Quaternion.FromToRotation(mao.position-cotovelo.position,e.normalized*d-braco)*cotovelo.rotation;
 }
 // Giro do pulso em torno do antebraço, em graus, relativo ao antebraço.
 static float TorcaoDoPulso(Transform antebraco,Transform mao){
    var eixo=antebraco.InverseTransformDirection((mao.position-antebraco.position).normalized);
    var q=Quaternion.Inverse(antebraco.rotation)*mao.rotation;
    var v=new Vector3(q.x,q.y,q.z);var proj=Vector3.Project(v,eixo);
    return Mathf.DeltaAngle(0,2*Mathf.Atan2(Mathf.Sign(Vector3.Dot(proj,eixo))*proj.magnitude,q.w)*Mathf.Rad2Deg);
 }
 // O pulso humano gira cerca de 90 graus em cada sentido. Os clipes de golpe passam disso.
 void LimitarPulso(){
    if(!antebracoD||!maoCorda)return;
    float giro=TorcaoDoPulso(antebracoD,maoCorda);
    float limite=Mathf.Clamp(giro,-90,90);
    if(Mathf.Abs(limite-giro)<.01f)return;
    var eixoMundo=(maoCorda.position-antebracoD.position).normalized;
    maoCorda.rotation=Quaternion.AngleAxis(limite-giro,eixoMundo)*maoCorda.rotation;
 }
 // A ponta da espada não atravessa o chão: o braço sobe a mão pelo desnível, sem separar a arma da mão.
 void ErguerArma(){
    if(!armaMao||!maoCorda||!ombroD||F!=0)return;
    float menor=float.MaxValue;Vector3 centro=armaMao.position;
    foreach(var r in armaMao.GetComponentsInChildren<Renderer>())menor=Mathf.Min(menor,r.bounds.min.y);
    float fundo=Chao(centro).y+.04f-menor;
    if(fundo<=0)return;
    var cotovelo=maoCorda.parent;
    var polo=cotovelo.position-Vector3.Lerp(ombroD.position,maoCorda.position,.5f);
    Alcancar(ombroD,maoCorda,maoCorda.position+Vector3.up*Mathf.Min(.34f,fundo*1.2f),polo);
 }
 static float MenorAltura(Transform item){
    float menor=float.MaxValue;
    foreach(var r in item.GetComponentsInChildren<Renderer>())menor=Mathf.Min(menor,r.bounds.min.y);
    return menor;
 }
 // Quando a ponta de baixo do arco entraria no chão, ele gira em torno da mão no sentido que a levanta.
 void AfastarArcoDoChao(){
    float minimo=Chao(arco.position).y+.05f;
    float antes=MenorAltura(arco);
    if(antes>=minimo)return;
    var pivo=maoArco.position;var eixo=corpo.right;
    arco.RotateAround(pivo,eixo,6);
    float depois=MenorAltura(arco);
    arco.RotateAround(pivo,eixo,-6);
    float sinal=depois>antes?1:-1;
    for(int i=0;i<30;i++){
       arco.RotateAround(pivo,eixo,sinal*3);
       if(MenorAltura(arco)>=minimo)break;
    }
 }
 float pesoCostas;
 // Frente do herói no sistema do osso do peito, medida em repouso: na esquiva o tronco gira e a raiz do corpo não.
 Vector3 frenteNoPeito=Vector3.forward,maoNoPeito;Quaternion maoRotNoPeito=Quaternion.identity;bool temMaoNoPeito;
 const float CintaDoArco=70,RaioDaCinta=.27f,RaioDeTransito=.3f;
 // Na esquiva o corpo vai ao chão e um arco de 1,4 m na mão o atravessaria: ele passa para as costas, preso ao peito.
 // O caminho contorna o tronco (nunca o atravessa), e na cinta o arco fica quase de lado para não varrer o chão.
 void PrenderArcoNasCostas(float peso){
    var cima=peito.up;
    var frente=Vector3.ProjectOnPlane(peito.TransformDirection(frenteNoPeito),cima).normalized;
    var direita=Vector3.Cross(cima,frente);
    float w=peso;
    // Ponto de partida: a mão. Na entrada a mão do clipe de rolagem balança muito, então o arco parte da pose que tinha
    // no peito antes da rolagem; na saída parte das costas e vai para a mão de verdade.
    Vector3 meioMao;Quaternion rotMao;
    if(pose=="Roll"&&temMaoNoPeito){meioMao=peito.position+peito.rotation*maoNoPeito;rotMao=peito.rotation*maoRotNoPeito;}
    else{meioMao=arco.position+arco.up*.71f;rotMao=arco.rotation;}
    // posição do meio do arco (a empunhadura), em coordenadas cilíndricas em torno da coluna
    var d=meioMao-peito.position;float altura=Vector3.Dot(d,cima);var radial=d-cima*altura;
    float raio=radial.magnitude;
    float az=Mathf.Atan2(Vector3.Dot(radial,direita),Vector3.Dot(radial,frente))*Mathf.Rad2Deg;
    float azDorso=az<0?-180:180;
    float h=Mathf.Lerp(altura,0,w);
    float r=Mathf.Lerp(raio,RaioDaCinta,w);
    r=Mathf.Max(r,RaioDeTransito*Mathf.Sin(w*Mathf.PI));
    float a=Mathf.Lerp(az,azDorso,w)*Mathf.Deg2Rad;
    var meio=peito.position+cima*h+(frente*Mathf.Cos(a)+direita*Mathf.Sin(a))*r;
    var eixoBase=(cima-frente*.45f).normalized;
    float giro=CintaDoArco*Mathf.Deg2Rad;
    var eixo=(eixoBase*Mathf.Cos(giro)+direita*Mathf.Sin(giro)).normalized;
    var rotCostas=Quaternion.LookRotation(Vector3.ProjectOnPlane(frente,eixo).normalized,eixo);
    arco.rotation=Quaternion.Slerp(rotMao,rotCostas,w);
    arco.position=meio-arco.up*.71f;
    // com as costas rente ao chão, a cinta sobe só o necessário
    float piso=Chao(arco.position).y,menor=MenorAltura(arco);
    if(menor<piso)arco.position+=Vector3.up*Mathf.Min(.14f,piso-menor);
 } void LateUpdate(){
    PosturaDoDragao();
    if(!corpo||!jogador.gameObject.activeInHierarchy||!peito)return;
    if(tela==Tela.Mundo&&!montado&&!salto.Ativo)ApoiarPassos();
    bool jogando=tela==Tela.Mundo&&!montado;
    bool mirando=F==1&&arco&&jogando&&pose!="Roll"&&(tempo<ataqueAte||MouseDireito);
    float alvoMira=pose=="Roll"||!jogando?0:mirando?1:0;
    pesoMira=pose=="Roll"||!jogando?0:Mathf.MoveTowards(pesoMira,alvoMira,Time.deltaTime/(alvoMira>pesoMira?.12f:.24f));
    pesoCostas=F==1&&jogando?Mathf.MoveTowards(pesoCostas,pose=="Roll"?1:0,Time.deltaTime/(pose=="Roll"?.15f:pesoMira>0?.08f:.26f)):0;
    if(F==1&&arco&&jogando&&pesoMira>0){
       var frente=tempo<ataqueAte?corpo.forward:jogador.forward;var lado=Vector3.Cross(Vector3.up,frente);
       float puxar=tempo<ataqueAte?Mathf.Clamp01((contato-tempo)*15+.3f):1;
       // O peso mistura a pose da animação com a de mira: ao largar, o arco e os braços voltam sem estalo.
       var destinoE=Vector3.Lerp(maoArco.position,ombroE.position+frente*.75f,pesoMira);
       var destinoD=Vector3.Lerp(maoCorda.position,ombroD.position+frente*Mathf.Lerp(.52f,.12f,puxar)-lado*.13f+Vector3.up*.09f,pesoMira);
       Alcancar(ombroE,maoArco,destinoE,Vector3.down-lado);
       Alcancar(ombroD,maoCorda,destinoD,lado-frente);
       var posRepouso=maoArco.TransformPoint(encaixe);var rotRepouso=maoArco.rotation*giroArco;
       arco.rotation=Quaternion.Slerp(rotRepouso,Quaternion.LookRotation(frente),pesoMira);
       arco.position=Vector3.Lerp(posRepouso,maoArco.position-Vector3.up*.71f,pesoMira);
    }else if(arco){arco.localPosition=encaixe;arco.localRotation=giroArco;}
    if(arco&&jogando&&pesoMira<1&&pesoCostas<=0)AfastarArcoDoChao();
    if(arco&&jogando&&pesoCostas<=0&&pose!="Roll"){
       maoNoPeito=Quaternion.Inverse(peito.rotation)*(arco.position+arco.up*.71f-peito.position);
       maoRotNoPeito=Quaternion.Inverse(peito.rotation)*arco.rotation;temMaoNoPeito=true;
    }
    if(arco&&jogando&&pesoCostas>0)PrenderArcoNasCostas(pesoCostas);
    if(jogando&&F==0){LimitarPulso();ErguerArma();}
    AtualizarManto();
 }
}
}