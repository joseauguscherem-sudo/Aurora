using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 readonly Dictionary<string,AnimationClip> biblioteca=new Dictionary<string,AnimationClip>();
 Animation gesto;
 string pose="";
 float passada,anguloPrevia;
 int pendente=-1;
 float contato;
 Inimigo alvoPendente;
 Vector3 encaixe;Quaternion giroArco;
 Transform maoArco,maoCorda,arco,peito,ombroE,ombroD;
 void PrepararGestos(){
    if(biblioteca.Count==0){
       foreach(var pacote in new[]{"mov_animacoes","mov_animacoes2"})
         foreach(var clipe in Resources.LoadAll<AnimationClip>("Arte/"+pacote)){
            string nomeClipe=clipe.name.Substring(clipe.name.LastIndexOf('|')+1);
            biblioteca[nomeClipe]=clipe;
         }
    }
    gesto=corpo.GetComponentInChildren<Animation>();
    gesto.Stop();gesto.playAutomatically=false;gesto.cullingType=AnimationCullingType.AlwaysAnimate;
    foreach(var par in biblioteca)gesto.AddClip(par.Value,par.Key);
    pose="";pendente=-1;alvoPendente=null;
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
    pose=nomeGesto;
    estado.wrapMode=loop?WrapMode.Loop:WrapMode.ClampForever;
    estado.time=0;
    if(direto)gesto.Play(nomeGesto);else gesto.CrossFade(nomeGesto,loop?.14f:.055f);
 }
 void Locomocao(Vector3 dir,bool corrida,float dt){
    passada=Mathf.MoveTowards(passada,dir.sqrMagnitude>.01f?(corrida?1:.62f):0,dt*5);
    if(montado){
       Gesto("Sitting_Idle_Loop",true,1);
       float altura=h.montaria==0?.78f:h.montaria==1?1.03f:h.montaria==2?.77f:1.03f;
       corpo.localPosition=new Vector3(0,altura+passada*.05f*Mathf.Sin(tempo*11),.22f);
       return;
    }
    if(tempo<esquiva){
       Gesto("Roll",false,3.15f);
       return;
    }
    if(tempo<ataqueAte)return;
    if(F==0&&Input.GetMouseButton(1)&&energia>2&&gruta<0){
       Gesto("Sword_Block",false,1.75f);
       var estado=gesto[pose];
       if(estado.normalizedTime>.38f){estado.normalizedTime=.38f;estado.speed=0;}
       return;
    }
    if(dir.sqrMagnitude<.01f){Gesto(Repouso(),true,1);return;}
    bool recua=Vector3.Dot(dir,jogador.forward)<-.35f;
    bool agua=gruta<0&&Margem(jogador.position)<5&&!Ponte(jogador.position);
    string ciclo=agua?"Walk_Loop":corrida?"Sprint_Loop":"Jog_Fwd_Loop";
    float ritmo=agua?1.48f:corrida?1.16f:1.23f;
    Gesto(ciclo,true,recua?-ritmo:ritmo);
 }
 void IniciarGolpe(int k,Inimigo alvo,bool perto,bool sup){
    if(k==0){combo=tempo-ultimoCorte<1.05f?(combo+1)%3:0;ultimoCorte=tempo;}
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
    pendente=-1;alvoPendente=null;
    bool perto=F==0||F==3;
    if(alvo!=null&&(alvo.hp<=0||!alvo.t||Vector3.Distance(jogador.position,alvo.t.position)>(k==4?44:(perto?4.6f:27)+(k>0?7:0))))alvo=null;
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
    if(F==1&&arco&&tela==Tela.Mundo&&!montado&&pose!="Roll"&&(tempo<ataqueAte||Input.GetMouseButton(1))){
       var frente=jogador.forward;var lado=jogador.right;
       float puxar=tempo<ataqueAte?Mathf.Clamp01((contato-tempo)*15+.3f):1;
       Alcancar(ombroE,maoArco,ombroE.position+frente*.75f,Vector3.down-lado);
       Alcancar(ombroD,maoCorda,ombroD.position+frente*Mathf.Lerp(.52f,.12f,puxar)-lado*.13f+Vector3.up*.09f,lado-frente);
       arco.rotation=jogador.rotation;
       arco.position=maoArco.position-Vector3.up*.71f;
    }else if(arco){arco.localPosition=encaixe;arco.localRotation=giroArco;}
    AtualizarManto();
 }
}
}
