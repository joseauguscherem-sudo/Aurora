using UnityEngine;
namespace Aurora {
public partial class Jogo {
 void IniciarAviso(Inimigo a,Decisao dec,Vector3 rumo){
    var p=a.t.position;
    a.corpo.perfil=GestosDaEspecie.Escolher(a.e,dec.linha,a.turno);
    a.turno++;a.golpe=dec;a.origem=p;a.alvo=Chao(jogador.position);
    if(dec.linha){
       a.alvo=p;
       // A faixa avisada termina antes da primeira parede.
       for(float d=.5f;d<=dec.alcance+.001f;d+=.5f){
          var fim=Chao(p+rumo*d);
          if(!CaminhoAberto(p,fim)||(Livre(fim)-fim).sqrMagnitude>.001f)break;
          a.alvo=fim;
       }
       if((a.alvo-p).sqrMagnitude<.01f){a.proximo=tempo+.35f;return;}
    }else if(a.e.ia==Instinto.Colosso)a.alvo=p;
    a.jaAcertou=false;a.impacto=tempo+dec.atraso;
    a.marca=Avisar(p,a.alvo,dec.raio,dec.linha);
    MostrarPreparo(a);
    if(a.e.Dragao||a.e.ia==Instinto.Distancia)StartCoroutine(ConjurarRival(a,a.marca));
 }
 bool ExecutarAtaque(Inimigo a){
    if(tempo<a.impacto){MostrarPreparo(a);return false;}
    bool carga=Investida.PercorreLinha(a.e.ia);
    bool atingiu;
    bool terminou=true;
    if(carga){
       float duracao=Investida.Duracao(Vector3.Distance(a.origem,a.alvo));
       float u=Investida.Fracao(tempo-a.impacto,duracao);
       var anterior=a.t.position;
       var novo=Livre(Vector3.Lerp(a.origem,a.alvo,u));
       atingiu=Investida.Passou(anterior.x,anterior.z,novo.x,novo.z,jogador.position.x,jogador.position.z,a.golpe.raio,a.jaAcertou);
       a.t.position=novo;
       var g=a.corpo.perfil;
       a.corpo.Mostrar(g.ataque,g.ponto*u);
       terminou=u>=1;
    }else{
       MostrarPreparo(a);
       Vector3 v=a.alvo-a.origem,d=jogador.position-a.origem;
       atingiu=a.golpe.linha?Investida.Alcancou(d.x,d.z,v.x,v.z,a.golpe.raio):
          Vector3.ProjectOnPlane(jogador.position-a.alvo,Vector3.up).sqrMagnitude<=a.golpe.raio*a.golpe.raio;
    }
    if(atingiu){
       a.jaAcertou=true;
       if(Investida.Machuca(tempo,protegido,CaminhoAberto(a.origem,jogador.position))&&DanoDoRival(a))return true;
    }
    if(!terminou)return false;
    RemoverAviso(a);FinalizarGesto(a);
    a.proximo=tempo+(a.e.Dragao?(a.furia?2:3):1.8f);
    if(a.e.Dragao||a.e.ia==Instinto.Distancia){
       var ponto=a.golpe.linha?Vector3.Lerp(a.origem,a.alvo,.73f):a.alvo;
       Explodir(ponto+Vector3.up*.46f,TomRival(a),a.e.Dragao?1.65f:.72f,2);
       Som(a.e.Dragao?"explosao":"carga_pronta",a.e.Dragao?.54f:.18f);
    }else if(a.e.ia==Instinto.Matilha)Som("mordida",.36f);
    else Som(carga?"dash":"garra",.3f);
    if(!a.golpe.linha)Pulso(a.alvo,a.golpe.raio,TomRival(a),.31f);
    return false;
 }
 // Verdadeiro somente se a morte do personagem substituiu a lista de adversários.
 bool DanoDoRival(Inimigo a){
    if(emProva)AuditarDano(a);
    if(Defender(a))return false;
    float dano=(8+1.3f*a.nivel)*a.memoria.Bonus*(a.chefe?1.35f:1);
    if(a.e.ia==Instinto.Fogo||a.e.ia==Instinto.Vulcao)dano+=6;
    float absorve=Mathf.Min(dano,escudo);escudo-=absorve;vida-=dano-absorve;combate=tempo+5;
    if(absorve<dano)Som("dano");
    if(a.e.ia==Instinto.Gelo)lento=tempo+3;
    if(a.e.ia==Instinto.Acido)energia=0;
    if(vida>0)return false;
    if(treino){Entrar(slot,h);Aviso("Tente de novo, sem perder progresso");return true;}
    a.memoria.Venceu(Vector3.Distance(jogador.position,a.origem)<=6);
    string msg=a.e.nome+" virou "+a.memoria.titulo+"  •  Volte para a revanche";
    Entrar(slot,h);if(h.descanso)jogador.position=sitio;Aviso(msg);return true;
 }
}
}
