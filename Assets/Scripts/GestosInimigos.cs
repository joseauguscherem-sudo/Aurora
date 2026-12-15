using UnityEngine;
using System.Collections;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 sealed class CorpoRival {
    public readonly Animation anim;
    public readonly Dictionary<string,AnimationState> clipes=new Dictionary<string,AnimationState>();
    public GestosDaEspecie perfil;
    public readonly Transform boca;
    public readonly Vector3 baseVisual;
    public string atual;
    public float ciclo;
    public CorpoRival(Transform raiz,Especie especie){
       baseVisual=raiz.GetChild(0).localPosition;
       anim=raiz.GetComponentInChildren<Animation>(true);
       perfil=GestosDaEspecie.Escolher(especie,true,0);
       if(!anim)return;
       foreach(AnimationState s in anim){
          string nome=s.name.Substring(s.name.LastIndexOf('|')+1);
          clipes[nome]=s;
       }
       foreach(var osso in anim.GetComponentsInChildren<Transform>(true)){
          if(osso.name=="mandibula"||osso.name=="hand_l")boca=osso;
          if(!boca&&osso.name=="cabeca")boca=osso;
       }
       anim.Stop();anim.playAutomatically=false;
       Mostrar(perfil.descanso,0);
    }
    public bool Tem(string nome){return nome==null||clipes.ContainsKey(nome);}
    public bool Completo(GestosDaEspecie g){
       return Tem(g.descanso)&&Tem(g.passo)&&Tem(g.corrida)&&Tem(g.aviso)&&Tem(g.ataque)&&Tem(g.reacao)&&Tem(g.queda);
    }
    // O mesmo relógio que governa o dano posiciona a animação. A pausa não adianta o golpe.
    public void Mostrar(string nome,float fase){
       if(!anim||nome==null||!clipes.TryGetValue(nome,out var s))return;
       if(atual!=nome){
          s.wrapMode=WrapMode.ClampForever;s.speed=0;
          if(atual==null)anim.Play(s.name);else anim.CrossFade(s.name,.082f);
          atual=nome;
       }
       s.normalizedTime=Mathf.Clamp01(fase);
    }
    // Aplica uma pose na hora, sem mistura entre clipes, para medir a malha. Chame Restaurar depois.
    public bool Amostrar(string nome,float fase){
       if(!anim||nome==null||!clipes.TryGetValue(nome,out var s))return false;
       foreach(var outro in clipes.Values){outro.enabled=false;outro.weight=0;}
       s.enabled=true;s.weight=1;s.wrapMode=WrapMode.ClampForever;s.speed=0;
       s.normalizedTime=Mathf.Clamp01(fase);
       anim.Sample();
       return true;
    }
    public void Restaurar(){
       if(!anim)return;
       foreach(var s in clipes.Values){s.enabled=false;s.weight=0;}
       anim.Stop();atual=null;Mostrar(perfil.descanso,0);
    }
    public void Andar(float metros,float dt){
       var nome=metros>.05f?(metros>2?perfil.corrida:perfil.passo):perfil.descanso;
       if(!clipes.TryGetValue(nome,out var s))return;
       float ritmo=metros<.05f?1:Mathf.Clamp(metros/(metros>2?4.1f:1.65f),.53f,1.56f);
       if(nome=="Dragon_Flying"||nome=="Voo")ritmo=1;
       ciclo=Mathf.Repeat(ciclo+dt*ritmo/Mathf.Max(.04f,s.length),1);
       Mostrar(nome,ciclo);
    }
 }
 void PrepararRival(Inimigo a){
    a.corpo=new CorpoRival(a.t,a.e);
    a.baseVisual=a.corpo.baseVisual;
    a.corpo.ciclo=Mathf.Repeat(a.memoria.id*.38197f,1);
    if(!a.corpo.Completo(a.corpo.perfil))Debug.LogError("Ações incompletas em "+a.e.modelo);
 }
 void MoverRival(Inimigo a,Vector3 delta,float dt){
    Vector3 antes=a.t.position;
    var dir=Vector3.ProjectOnPlane(delta,Vector3.up);
    if(dir.sqrMagnitude>.000001f){
       var rumo=Quaternion.LookRotation(dir);
       a.t.rotation=Quaternion.RotateTowards(a.t.rotation,rumo,dt*(a.e.Dragao?105:455));
       float alinhamento=Vector3.Dot(a.t.forward,dir.normalized);
       a.t.position=Livre(antes+delta*Mathf.Clamp01(.25f+alinhamento));
    }
    float vel=Vector3.Distance(antes,a.t.position)/Mathf.Max(.0001f,dt);
    var g=a.corpo.perfil;
    if(a.forcaReacao>0&&g.reacao!=null)a.corpo.Mostrar(g.reacao,(tempo-a.inicioReacao)/.24f);
    else a.corpo.Andar(vel,dt);
 }
 void MostrarPreparo(Inimigo a){
    float fase=Mathf.Clamp01(1-(a.impacto-tempo)/a.golpe.atraso);
    var g=a.corpo.perfil;
    bool linha=Investida.PercorreLinha(a.e.ia);
    float transicao=g.aviso==null?0:linha?1:.58f;
    if(g.aviso!=null&&fase<=transicao)a.corpo.Mostrar(g.aviso,fase/transicao);
    else a.corpo.Mostrar(g.ataque,g.ponto*Mathf.InverseLerp(transicao,1,fase));
    bool salto=a.e.ia==Instinto.Emboscada;
    if(!salto&&a.e.ia!=Instinto.Matilha&&a.e.ia!=Instinto.Guarda)return;
    float u=Mathf.SmoothStep(0,1,Mathf.InverseLerp(salto?.51f:.68f,1,fase));
    if(u<=0||!CaminhoAberto(a.origem,a.alvo))return;
    var distancia=Vector3.Distance(a.origem,a.alvo);
    var contato=Vector3.MoveTowards(a.origem,a.alvo,Mathf.Max(0,distancia-(salto?.95f:1.33f)));
    var p=Livre(Vector3.Lerp(a.origem,contato,u));
    if(salto)p.y+=Mathf.Sin(u*Mathf.PI)*Mathf.Min(.94f,distancia*.18f);
    a.t.position=p;
 }
 void FinalizarGesto(Inimigo a){
    a.inicioRetorno=tempo;
    a.fimRetorno=tempo+(a.e.Dragao?.5f:a.e.ia==Instinto.Colosso?.43f:.23f);
    a.corpo.Mostrar(a.corpo.perfil.ataque,a.corpo.perfil.ponto);
 }
 void RemoverAviso(Inimigo a){
    if(a.marca)Destroy(a.marca.gameObject);
    a.marca=null;a.impacto=0;a.jaAcertou=false;
 }
 void InterromperRival(Inimigo a,float segundos){
    RemoverAviso(a);
    a.t.position=Chao(a.t.position);
    a.parado=Mathf.Max(a.parado,tempo+segundos);
    a.proximo=Mathf.Max(a.proximo,a.parado+.4f);
    a.fimRetorno=0;
 }
 IEnumerator Tombar(Inimigo a){
    var corpoInimigo=a.corpo;
    float inicio=tempo,duracao=a.e.Dragao?1.7f:1.03f;
    int sessao=sessaoVisual;
    bool noPatio=treino;
    var suporte=a.t.GetChild(0);
    a.forcaReacao=0;suporte.localPosition=corpoInimigo.baseVisual;
    a.t.position=Chao(a.t.position);
    while(a.t&&a.hp<=0&&sessao==sessaoVisual&&tempo-inicio<duracao+.52f&&tela!=Tela.Inicio&&(!noPatio||treino)){
       float s=tempo-inicio;
       corpoInimigo.Mostrar(corpoInimigo.perfil.queda,s/duracao);
       float recolher=Mathf.SmoothStep(0,1,Mathf.InverseLerp(duracao+.14f,duracao+.52f,s));
       suporte.localPosition=corpoInimigo.baseVisual-Vector3.up*recolher*(a.e.altura+.1f);
       yield return null;
    }
    if(!a.t)yield break;
    if(noPatio){Destroy(a.t.gameObject);yield break;}
    suporte.localPosition=corpoInimigo.baseVisual;
    if(a.hp<=0)a.t.gameObject.SetActive(false);
 }
}
}
