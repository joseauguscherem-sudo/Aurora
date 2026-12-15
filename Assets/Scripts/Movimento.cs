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
 Transform maoArco,maoCorda,arco,peito,ombroE,ombroD;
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
    maoArco=maoCorda=arco=peito=ombroE=ombroD=null;
    foreach(var t in gesto.GetComponentsInChildren<Transform>()){
       switch(t.name){
          case "spine_03":peito=t;break;
          case "upperarm_l":ombroE=t;break;
          case "upperarm_r":ombroD=t;break;
          case "hand_l":maoArco=t;break;
          case "hand_r":maoCorda=t;break;
       }
    }
    PrepararPassos();
    passada=0;
    Gesto(montado?"Sitting_Idle_Loop":Repouso(),true,1,true);gesto.Sample();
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
    passada=Mathf.MoveTowards(passada,movendo?Mathf.Clamp01(velocidade/9f):0,dt*5);
    bool reterMira=tempo<combate||Input.GetMouseButton(1)||tempo<ataqueAte;
    bool rolando=tempo<esquiva;
    var direcao=rolando?impulso:dir;
    float angulo=Vector3.SignedAngle(jogador.forward,direcao,Vector3.up);
    float giro=Ritmo.Direcao(angulo,reterMira&&!rolando,out bool recuar);
    if(!rolando&&(!movendo||tempo<ataqueAte||F==0&&Input.GetMouseButton(1)||montado))giro=0;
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
    if(F==0&&Input.GetMouseButton(1)&&energia>2&&gruta<0){
       Gesto("Sword_Block",false,1.75f);
       var estado=gesto[pose];
       if(estado.normalizedTime>.38f){estado.normalizedTime=.38f;estado.speed=0;}
       return;
    }
    if(!movendo){Gesto(Repouso(),true,1);return;}
    bool agua=gruta<0&&Margem(jogador.position)<5&&!Ponte(jogador.position);
    string ciclo=agua?"Walk_Loop":corrida?"Sprint_Loop":"Jog_Fwd_Loop";
    float ritmo=Ritmo.Velocidade(velocidade,agua,corrida);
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
 void LateUpdate(){
    if(!corpo||!jogador.gameObject.activeInHierarchy||!peito)return;
    if(tela==Tela.Mundo&&!montado&&!salto.Ativo)ApoiarPassos();
    if(F==1&&arco&&tela==Tela.Mundo&&!montado&&pose!="Roll"&&(tempo<ataqueAte||Input.GetMouseButton(1))){
       var frente=tempo<ataqueAte?corpo.forward:jogador.forward;var lado=Vector3.Cross(Vector3.up,frente);
       float puxar=tempo<ataqueAte?Mathf.Clamp01((contato-tempo)*15+.3f):1;
       Alcancar(ombroE,maoArco,ombroE.position+frente*.75f,Vector3.down-lado);
       Alcancar(ombroD,maoCorda,ombroD.position+frente*Mathf.Lerp(.52f,.12f,puxar)-lado*.13f+Vector3.up*.09f,lado-frente);
       arco.rotation=Quaternion.LookRotation(frente);
       arco.position=maoArco.position-Vector3.up*.71f;
    }else if(arco){arco.localPosition=encaixe;arco.localRotation=giroArco;}
    AtualizarManto();
 }
}
}
