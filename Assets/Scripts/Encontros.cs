using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 class Inimigo {
    public Transform t,marca; public Especie e;public Rival memoria;
    public int nivel,turno; public float hp,max,proximo,impacto,volta,parado,dot,alerta;
    public Vector3 casa,origem,alvo; public Decisao golpe;
    public bool chefe,furia,jaAcertou,catedralFeita;
    public Catedral cat;
    public float inicioRetorno,fimRetorno;
    public CorpoRival corpo;
    public float inicioReacao,forcaReacao;
    public Vector3 baseVisual,vetorReacao;
 }
 List<Inimigo> inimigos=new List<Inimigo>();
 bool pertoDragao;
 void Povoar(){
   LimparMuralha();
   foreach(var a in inimigos){if(a.t)Destroy(a.t.gameObject);if(a.marca)Destroy(a.marca.gameObject);}
   inimigos=new List<Inimigo>();
   for(int i=0;i<8;i++)for(int k=0;k<12;k++){
       int id=i*12+k;
       int b=k==11?16+i%5:k<3?new[]{0,4,6,10,12,21,22,23}[i]:(i*3+k)%16;
       var e=Especie.Lista[b];var d=Norte(i);
       Vector3 p=d*(47+30*k)+Vector3.Cross(Vector3.up,d)*((k%3-1)*Mathf.Min(23,3+2*k));
       p=Chao(p);var a=new Inimigo{e=e,memoria=h.Memoria(id),casa=p,nivel=1+i*2+k,chefe=k==11||k==5};
       a.max=(48+a.nivel*12)*(a.chefe?2.5f:1)*a.memoria.Bonus;
       a.hp=a.max;a.t=Modelo(e.modelo,null,e.altura);a.t.position=p;PrepararRival(a);inimigos.Add(a);
   }
 }
 void ReagirAoGolpe(Inimigo a,Vector3 origem,float peso){
    if(a.t.childCount==0)return;
    var visual=a.t.GetChild(0);
    if(a.forcaReacao<=0)a.baseVisual=visual.localPosition;
    a.inicioReacao=tempo;
    a.forcaReacao=peso*(a.chefe?.34f:1);
    a.vetorReacao=Vector3.ProjectOnPlane(a.t.position-origem,Vector3.up).normalized;
 }
 void AtualizarReacao(Inimigo a){
    if(a.forcaReacao<=0)return;
    var visual=a.t.GetChild(0);
    float t=Mathf.Clamp01((tempo-a.inicioReacao)/.24f);
    if(t>=1||a.hp<=0){visual.localPosition=a.baseVisual;a.forcaReacao=0;return;}
    float impacto=Mathf.Sin(Mathf.PI*Mathf.Sqrt(t))*(1-t)*a.forcaReacao;
    visual.localPosition=a.baseVisual+a.t.InverseTransformVector((a.vetorReacao*.22f+Vector3.up*.046f)*impacto);
 }
 void ChamarMatilha(Inimigo lider){
    bool chamou=false;
    foreach(var b in inimigos){
       if(b==lider || b.hp<=0 || b.e.ia!=Instinto.Matilha ||
          (b.t.position-lider.t.position).sqrMagnitude>1600 ||
          (b.t.position-jogador.position).sqrMagnitude>48*48)continue;
       if(b.alerta<=tempo)chamou=true;
       b.alerta=tempo+7;
    }
    if(chamou){Som("uivo",.42f);Aviso("Uivo de alerta • A matilha está a caminho");}
 }
 void AtualizarBatalha(float dt){
    pertoDragao=false;
    foreach(var a in inimigos){
      AtualizarReacao(a);
      if(a.hp<=0){
         if(tempo<a.volta)continue;
         a.t.position=a.casa;a.furia=false;a.turno=0;a.alerta=0;a.catedralFeita=false;a.cat=null;
         a.fimRetorno=0;a.parado=0;a.proximo=tempo+.7f;
         a.corpo.atual=null;a.corpo.Mostrar(a.corpo.perfil.descanso,0);
         a.max=(48+a.nivel*12)*(a.chefe?2.5f:1)*a.memoria.Bonus;a.hp=a.max;
      }
      Vector3 p=a.t.position;
      float d=Vector3.Distance(jogador.position,p);
      if(d>100&&a.impacto==0){if(a.cat!=null){a.cat=null;LimparMuralha();}a.t.gameObject.SetActive(false);continue;}
      if(!a.t.gameObject.activeSelf)a.t.gameObject.SetActive(true);
      if(a.e.Dragao&&d<30){
         pertoDragao=true;
         if(!a.furia && a.hp<=a.max*.5f){
            a.furia=true;furiasDisparadas++;Som("rosnado");Aviso("Fúria • O dragão alterna sopro e explosão");
            Explodir(p+Vector3.up*3,Cor("ff783c"),2,2);
         }
      }
      if(a.dot>tempo){Ferir(a,dt*12);if(a.hp<=0)continue;}
      if(a.e.ia==Instinto.Gelo&&a.furia&&!a.catedralFeita&&a.cat==null&&a.impacto<=0&&d<40)IniciarCatedral(a);
      if(a.cat!=null){if(AtualizarCatedral(a,dt))return;continue;}
      if(a.impacto>0){
         if(ExecutarAtaque(a))return;
         continue;
      }
      if(a.parado>tempo||treino&&fase==0){MoverRival(a,Vector3.zero,dt);continue;}
      if(a.fimRetorno>tempo){
         var g=a.corpo.perfil;
         a.corpo.Mostrar(g.ataque,Mathf.Lerp(g.ponto,1,Mathf.InverseLerp(a.inicioRetorno,a.fimRetorno,tempo)));
         continue;
      }
      var dec=new Decisao(a.e.ia,a.memoria,d,Vector3.Distance(a.casa,p),a.hp/a.max,a.alerta>tempo,tempo>=a.proximo,a.turno+a.memoria.id);
      Vector3 rumo=Vector3.ProjectOnPlane(jogador.position-p,Vector3.up).normalized;
      if(dec.acao==Acao.Avisar){
        if(!CaminhoAberto(p,jogador.position)){a.proximo=tempo+.24f;MoverRival(a,Vector3.zero,dt);continue;}
        if(a.e.ia==Instinto.Matilha&&!treino){
           // Um aliado pode chegar quando outro já começou o aviso.
           foreach(var b in inimigos)
             if(b!=a && b.hp>0 && b.e.ia==Instinto.Matilha && (b.t.position-p).sqrMagnitude<144 && b.impacto>0)
                a.proximo=Mathf.Max(a.proximo,b.impacto+.32f);
           if(a.proximo>tempo){MoverRival(a,Vector3.zero,dt);continue;}
           foreach(var b in inimigos)
             if(b!=a && b.hp>0 && b.e.ia==Instinto.Matilha && (b.t.position-p).sqrMagnitude<144)
                b.proximo=Mathf.Max(b.proximo,tempo+dec.atraso+.32f);
        }
        if(rumo.sqrMagnitude>.001f)a.t.forward=rumo;
        IniciarAviso(a,dec,rumo);continue;
      }
      float vel=3.5f;
      switch(dec.acao){
        case Acao.Patrulhar: rumo=a.casa+Norte((int)(tempo/5+a.memoria.id)%8)*4-p;vel=1;break;
        case Acao.Voltar: rumo=a.casa-p;vel=6;break;
        case Acao.Recuar:case Acao.Fugir:rumo=-rumo;vel=4;break;
        case Acao.Flanquear:rumo+=Vector3.Cross(Vector3.up,rumo)*(a.memoria.id%2==0?1:-1);break;
        default:if(d<2.15f)rumo=Vector3.zero;break;
      }
      MoverRival(a,rumo.sqrMagnitude>.02f?Vector3.ClampMagnitude(rumo,1)*vel*dt:Vector3.zero,dt);
    }
    Poderes();
 }
 void Ferir(Inimigo a,float dano){
    if(a.hp<=0)return;
    if(!treino && a.e.ia==Instinto.Matilha && a.alerta<=tempo)ChamarMatilha(a);
    if(dano>=1)RegistrarImpacto(a,Mathf.Min(dano,a.hp));
    a.hp-=dano;a.alerta=tempo+7;combate=tempo+4;

    if(a.hp>0)return;
    RemoverAviso(a);a.dot=0;a.volta=tempo+75;
    if(a.cat!=null){a.cat=null;LimparMuralha();}
    StartCoroutine(Tombar(a));
    if(treino){a.volta=tempo+9999;Etapa();return;}
    int antes=h.moedas;h.Vitoria(a.memoria.id,a.nivel,a.chefe);
    Aviso(a.e.nome+" derrotado  •  +"+(h.moedas-antes)+" moedas");Salvar();
 }
}
}
