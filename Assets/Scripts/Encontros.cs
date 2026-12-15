using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 class Inimigo {
    public Transform t,marca; public Especie e;public Rival memoria;
    public int nivel,turno; public float hp,max,proximo,impacto,volta,parado,dot,alerta;
    public Vector3 casa,origem,alvo; public Decisao golpe;
    public bool chefe;
 }
 List<Inimigo> inimigos=new List<Inimigo>();
 bool pertoDragao;
 void Povoar(){
   foreach(var a in inimigos){Destroy(a.t.gameObject);if(a.marca)Destroy(a.marca.gameObject);}
   inimigos=new List<Inimigo>();
   for(int i=0;i<8;i++)for(int k=0;k<12;k++){
       int id=i*12+k;
       int b=k==11?16+i%5:k<3?new[]{0,4,6,10,12,21,22,23}[i]:(i*3+k)%16;
       var e=Especie.Lista[b];var d=Norte(i);
       Vector3 p=d*(47+30*k)+Vector3.Cross(Vector3.up,d)*((k%3-1)*Mathf.Min(23,3+2*k));
       var a=new Inimigo{e=e,memoria=h.Memoria(id),casa=p,nivel=1+i*2+k,chefe=k==11||k==5};
       a.max=(48+a.nivel*12)*(a.chefe?2.5f:1)*a.memoria.Bonus;
       a.hp=a.max;a.t=Modelo(e.modelo,null,e.altura);a.t.position=p;inimigos.Add(a);
   }
 }
 void AtualizarBatalha(float dt){
    pertoDragao=false;
    foreach(var a in inimigos){
      if(a.hp<=0){
         if(tempo<a.volta)continue;
         a.t.position=a.casa;a.hp=a.max;
      }
      Vector3 p=a.t.position;
      float d=Vector3.Distance(jogador.position,p);
      if(d>100&&a.impacto==0){a.t.gameObject.SetActive(false);continue;}
      if(!a.t.gameObject.activeSelf)a.t.gameObject.SetActive(true);
      if(a.e.Dragao&&d<30)pertoDragao=true;
      if(a.dot>tempo){Ferir(a,dt*12);if(a.hp<=0)continue;}
      if(a.impacto>0){
         if(tempo<a.impacto)continue;
         a.impacto=0;Destroy(a.marca.gameObject);a.proximo=tempo+(a.e.Dragao?3:1.8f);
         Vector3 v=a.alvo-a.origem;
         float u=Mathf.Clamp01(Vector3.Dot(jogador.position-a.origem,v)/Mathf.Max(.001f,v.sqrMagnitude));
         Vector3 centro=a.golpe.linha?a.origem+u*v:a.alvo;
         if(a.e.ia==Instinto.Investida||a.e.ia==Instinto.Emboscada)a.t.position=Livre(a.alvo);
         Pulso(a.alvo,a.golpe.raio,Cor("ff6834"),.35f);
         if(Vector3.Distance(jogador.position,centro)<=a.golpe.raio && tempo>=protegido){
            if(Defender(a))continue;
            float dano=(8+1.3f*a.nivel)*a.memoria.Bonus*(a.chefe?1.35f:1);
            if(a.e.ia==Instinto.Fogo||a.e.ia==Instinto.Vulcao)dano+=6;
            float absorve=Mathf.Min(dano,escudo);escudo-=absorve;vida-=dano-absorve;combate=tempo+5;
            if(absorve<dano)Som("dano");
            if(a.e.ia==Instinto.Gelo)lento=tempo+3;
            if(a.e.ia==Instinto.Acido)energia=0;
            if(vida<=0){
              if(treino){Entrar(slot,h);Aviso("Tente de novo, sem perder progresso");return;}
              a.memoria.Venceu(F==0||F==3);
              string msg=a.e.nome+" virou "+a.memoria.titulo+"  •  Volte para a revanche";
              Entrar(slot,h);if(h.descanso)jogador.position=sitio;Aviso(msg);return;
            }
         }continue;
      }
      if(a.parado>tempo||treino&&fase==0)continue;
      var dec=new Decisao(a.e.ia,a.memoria,d,Vector3.Distance(a.casa,p),a.hp/a.max,a.alerta>tempo,tempo>=a.proximo,a.turno+a.memoria.id);
      Vector3 rumo=(jogador.position-p).normalized;
      if(dec.acao==Acao.Avisar){
        a.turno++;a.golpe=dec;a.origem=p;a.alvo=jogador.position;
        if(dec.linha)a.alvo=p+rumo*dec.alcance;
        else if(a.e.ia==Instinto.Colosso)a.alvo=p;
        a.impacto=tempo+dec.atraso;
        a.marca=Avisar(p,a.alvo,dec.raio,dec.linha);
        Animar(a.t,"Attack");continue;
      }
      float vel=3.5f;
      switch(dec.acao){
        case Acao.Patrulhar: rumo=a.casa+Norte((int)(tempo/5+a.memoria.id)%8)*4-p;vel=1;break;
        case Acao.Voltar: rumo=a.casa-p;vel=6;break;
        case Acao.Recuar:case Acao.Fugir:rumo=-rumo;vel=4;break;
        case Acao.Flanquear:rumo+=Vector3.Cross(Vector3.up,rumo)*(a.memoria.id%2==0?1:-1);break;
        default:if(d<2.15f)rumo=Vector3.zero;break;
      }
      if(rumo.sqrMagnitude>.02f){
         a.t.forward=rumo.normalized;a.t.position=Livre(p+Vector3.ClampMagnitude(rumo,1)*vel*dt);
         Animar(a.t,a.e.Dragao?"Flying":vel>2?"Gallop":"Walk");
      }else Animar(a.t,a.e.Dragao?"Flying":"Idle");
    }
    Poderes();
 }
 void Ferir(Inimigo a,float dano){
    if(a.hp<=0)return;
    a.hp-=dano;a.alerta=tempo+7;combate=tempo+4;
    if(a.e.ia==Instinto.Matilha)foreach(var b in inimigos)
      if(b.e.ia==Instinto.Matilha&&Vector3.Distance(b.t.position,a.t.position)<40)b.alerta=tempo+6;
    if(a.hp>0)return;
    if(a.marca)Destroy(a.marca.gameObject);a.impacto=0;a.dot=0;a.volta=tempo+75;
    a.t.gameObject.SetActive(false);
    if(treino){a.volta=tempo+9999;Etapa();return;}
    int antes=h.moedas;h.Vitoria(a.memoria.id,a.nivel,a.chefe);
    Aviso(a.e.nome+" derrotado  •  +"+(h.moedas-antes)+" moedas");Salvar();
 }
}
}
