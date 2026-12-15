using UnityEngine;
using System.Collections;
namespace Aurora {
public partial class Jogo {
 float ataqueAte,divinoAte;
 Transform Avisar(Vector3 p,Vector3 alvo,float raio,bool linha){
    var t=new GameObject("Área de perigo").transform;
    var eixo=Vector3.ProjectOnPlane(alvo-p,Vector3.up);
    var lateral=Vector3.Cross(Vector3.up,eixo.normalized)*raio;
    var cantos=new[]{p+lateral,alvo+lateral,alvo-lateral,p-lateral};
    for(int j=0;j<2;j++){
       var r=new GameObject("Borda").AddComponent<LineRenderer>();r.transform.SetParent(t,false);
       r.useWorldSpace=true;r.loop=true;r.sharedMaterial=Mat(j==0?Cor("301727"):Cor("ff6c33"));
       r.widthMultiplier=j==0?.32f:.15f;r.positionCount=linha?128:80;
       for(int i=0;i<r.positionCount;i++){
          float f=i*2*Mathf.PI/r.positionCount;
          Vector3 v=linha?Vector3.Lerp(cantos[i/32],cantos[(i/32+1)%4],(i%32)/32f):
              alvo+new Vector3(Mathf.Sin(f),0,Mathf.Cos(f))*raio;
          v=Chao(v);
          if(Margem(v)<7)v.y=Mathf.Max(v.y,-.35f);
          r.SetPosition(i,v+Vector3.up*(.085f+j*.05f));
       }
    }return t;
 }
 void Pulso(Vector3 p,float raio,Color cor,float dur){StartCoroutine(Expandir(p,raio,cor,dur));}
 IEnumerator Expandir(Vector3 p,float raio,Color cor,float dur){
    var t=new GameObject("Onda").transform;
    var r=t.gameObject.AddComponent<LineRenderer>();r.positionCount=48;r.loop=true;r.useWorldSpace=false;
    r.sharedMaterial=Mat(cor);t.position=p+Vector3.up*.3f;
    for(int i=0;i<48;i++)r.SetPosition(i,Quaternion.Euler(0,i*7.5f,0)*Vector3.forward);
    for(float s=0;s<dur;s+=Time.deltaTime){
       t.localScale=Vector3.one*(.1f+raio*s/dur);r.widthMultiplier=.5f*(1-s/dur);yield return null;
    }Destroy(t.gameObject);
 }
 IEnumerator Coluna(Vector3 p,float altura,Color cor){
    var t=Forma(PrimitiveType.Cylinder,p,Vector3.one,cor);
    for(float s=0;s<1.8f;s+=Time.deltaTime){
       float y=altura*Mathf.Sin(s*Mathf.PI/1.8f);float w=1+altura*.02f;
       t.localScale=new Vector3(w,y/2,w);t.position=p+Vector3.up*y/2;yield return null;
    }Destroy(t.gameObject);
 }
 void Poderes(){
    sol.intensity=tempo<divinoAte?.32f:1.16f;
    alvoEmMira=null;
    if(montado||salto.Ativo||tempo<esquiva)return;
    bool perto=F==0||F==3;
    float alcance=perto?4:26;
    if(pendente<0)alvoEmMira=MaisProximo(jogador.position,alcance,perto);
    else if(AlvoValido(alvoPendente,jogador.position,alcance,perto))alvoEmMira=alvoPendente;
    if(pendente>=0){
       if(emVoo){AnimarDisparo();if(tempo>=fimVoo)ConcluirVoo();}
       else if(tempo>=contato)ResolverGolpe();
       return;
    }
    int k=Input.GetKeyDown(KeyCode.R)?4:Input.GetKeyDown(KeyCode.F)?3:Input.GetKeyDown(KeyCode.E)?2:Input.GetKeyDown(KeyCode.Q)?1:Input.GetMouseButton(0)?0:-1;
    if(provaAtacar)k=0;
    if(provaSuprema)k=4;
    if(k<0||tempo<espera[k]||tempo<ataqueAte||tempo<esquiva)return;
    int m=h.Maestria(F);if(!treino&&k>m){Aviso("Requer maestria "+k);return;}
    bool sup=k==4;bool divino=sup&&h.Classe.Divino(m);
    Vector3 p=jogador.position;
    var alvo=k==0?alvoEmMira:MaisProximo(p,sup?42:alcance+7,perto);
    if(k==0&&alvo==null)return;
    IniciarGolpe(k,alvo,perto,sup);
    espera[k]=tempo+new[]{.25f,3,6,11,divino?65:28}[k];
 }
 void AplicarGolpe(int k,Inimigo alvo,bool perto,Vector3? disparo=null){
    int m=h.Maestria(F);var c=h.Classe;var dom=c.dom;
    bool sup=k==4,divino=sup&&c.Divino(m);
    var cor=tons[F];var p=disparo??jogador.position;
    Som(sup?"explosao":perto||disparo.HasValue?"acerto":F==1?"arco_soltar":"carga_pronta");
    Vector3 centro=alvo==null?p+jogador.forward*4:alvo.t.position;
    float escala=c.Escala(m);
    float raio=sup?(divino?55:10+escala*2):k==0?1:3+k;
    if(k==1&&F==0)centro=p;
    if(k==1&&F==1)raio=8;
    if(k==1&&F==3&&alvo!=null){
       jogador.position=Livre(centro+jogador.forward*1.7f);
       jogador.forward=-jogador.forward;yaw+=180;protegido=tempo+.45f;
    }
    if(k==1&&F==4)escudo+=Mathf.Min(Mathf.Max(0,40-escudo),10);
    if(k==2){
       if(F==0||F==3){jogador.position=Livre(Vector3.MoveTowards(p,centro,Mathf.Min(6,Mathf.Max(0,(p-centro).magnitude-2))));protegido=tempo+.4f;}
       if(F==1)jogador.position=Livre(p-jogador.forward*4);
       if(F==4)vida=Mathf.Min(MaxVida,vida+35);
    }
    if(k==3){escudo=20+2*m;if(F==4||F==5)vida=Mathf.Min(MaxVida,vida+25);}
    if(sup){
       Aviso(c.suprema);if(divino)divinoAte=tempo+2;
       StartCoroutine(Suprema(centro,raio,dom==Dom.Fogo?Cor("ff6525"):cor,F,divino));
       if(divino)StartCoroutine(Coluna(centro,230,cor));
       if(dom==Dom.Cura)vida=MaxVida;
       if(dom==Dom.Barreira||dom==Dom.Voo||dom==Dom.Profecia)protegido=tempo+5;
    }
    if(F==5&&(sup||k==2||k==1))StartCoroutine(Invocar(centro,dom,h));
    bool revide=F==0&&k==1&&contra>tempo;
    if(revide){contra=0;raio=6;}

    if(perto){
       var direcao=Vector3.ProjectOnPlane(centro-p,Vector3.up);
       var rot=direcao.sqrMagnitude>.001f?Quaternion.LookRotation(direcao):jogador.rotation;
       StartCoroutine(Cortar(p,rot,cor,k>0?2:combo,k==0?direcao.magnitude:0));
    }
    Explodir(centro+Vector3.up*.8f,cor,sup?4:revide?2.4f:k>0?1.5f:.78f,F);
    if(treino&&k>0)QuebrarVasos(centro,raio);
    if(k>0&&!sup)Pulso(centro,raio,cor,.35f);
    if(!perto&&!disparo.HasValue)StartCoroutine(Rastro(p+Vector3.up,centro+Vector3.up,cor));
    foreach(var b in inimigos){
       if(b.hp<=0)continue;
       var v=b.t.position-centro;
       if(k==1&&F==1){
         var rumo=b.t.position-p;
         if(rumo.magnitude>30||Vector3.Dot(jogador.forward,rumo.normalized)<.85f||!CaminhoAberto(p,b.t.position))continue;
         StartCoroutine(Rastro(p+Vector3.up,b.t.position+Vector3.up,cor));
       }else if(k==0?b!=alvo:v.magnitude>raio)continue;
       if(k>0&&!sup&&!CaminhoAberto(p,b.t.position))continue;
       if(k==1&&F==2)b.parado=tempo+1;
       if(k==1&&F==5)b.dot=tempo+3;
       float dano=(17+2*h.Nivel+h.forja*3)*(1+k*.37f)*(sup?2.2f*escala:1);
       if(k>0){
        switch(dom){
          case Dom.Gelo:case Dom.Tempo:case Dom.Fios:case Dom.Raizes:b.parado=tempo+(sup?5:1.5f);break;
          case Dom.Fogo:case Dom.Veneno:case Dom.Luz:b.dot=tempo+(sup?7:3);break;
          case Dom.Onda:case Dom.Impacto:b.t.position=Livre(b.t.position+(b.t.position-p).normalized*4);break;
          case Dom.Sombra:protegido=tempo+1;break;
          case Dom.Dreno:vida=Mathf.Min(MaxVida,vida+dano*.22f);break;
          case Dom.Perfurar:case Dom.Cortes:dano*=b.hp<b.max*.4f?2:1.1f;break;
          case Dom.Raio:case Dom.Rajada:case Dom.Estrelas:StartCoroutine(Coluna(b.t.position,12,cor));dano*=1.25f;break;
        }
       }
       if(F==1&&b.impacto>tempo&&b.golpe.linha&&Vector3.Dot(jogador.forward,(b.t.position-p).normalized)>.94f){
           Destroy(b.marca.gameObject);b.impacto=0;b.parado=tempo+1.8f;b.proximo=tempo+3;Aviso("Investida interrompida!");Som("carga_pronta");
       }
       if(revide)dano*=2.8f;
       if(F==0&&k==0&&combo==2)dano*=1.65f;
       if(!treino)b.memoria.Observar(Vector3.Distance(p,b.t.position));
       ReagirAoGolpe(b,p,k>0?1:.68f);
       Ferir(b,dano);
    }
 }
 bool AlvoValido(Inimigo b,Vector3 origem,float distancia,bool perto,bool aliado=false){
    if(b==null||b.hp<=0||!b.t)return false;
    Vector3 v=b.t.position-origem;
    float angulo=aliado?1:Vector3.Dot(jogador.forward,Vector3.ProjectOnPlane(v,Vector3.up).normalized);
    return Contato.NaMira(v.magnitude,distancia,angulo,perto)&&CaminhoAberto(origem,b.t.position);
 }
 Inimigo MaisProximo(Vector3 p,float alcance,bool perto=false,bool aliado=false){
    Inimigo a=null;
    float melhor=float.MaxValue;
    foreach(var b in inimigos){
       if(b.hp<=0||!b.t)continue;
       Vector3 v=b.t.position-p;
       if(v.sqrMagnitude>alcance*alcance||!AlvoValido(b,p,alcance,perto,aliado))continue;
       float nota=perto||aliado?v.magnitude:Contato.Prioridade(v.magnitude,
             Vector3.Dot(jogador.forward,Vector3.ProjectOnPlane(v,Vector3.up).normalized),F==1&&Input.GetMouseButton(1));
       if(nota>=melhor)continue;
       melhor=nota;a=b;
    }return a;
 }
 IEnumerator Rastro(Vector3 p,Vector3 alvo,Color cor){
    var t=Forma(PrimitiveType.Sphere,p,Vector3.one*.34f,cor);
    for(float s=0;s<.18f;s+=Time.deltaTime){t.position=Vector3.Lerp(p,alvo,s/.18f);yield return null;}
    Destroy(t.gameObject);
 }
 IEnumerator Invocar(Vector3 p,Dom dom,Heroi dono){
    string id=dom==Dom.Dragao?"chefe_dragao_raio":dom==Dom.Fera?"lobo_alfa":dom==Dom.Mortos?"lobisomem":dom==Dom.Elementais?"arvore_meshy":"espirito_agua";
    var t=Modelo(id,null,2.5f);t.position=p;
    float fim=tempo+8,vez=tempo;int sessao=sessaoVisual;
    var rodada=inimigos;
    while(sessao==sessaoVisual&&tempo<fim&&h==dono&&tela!=Tela.Inicio&&rodada==inimigos){
       var b=MaisProximo(t.position,19,false,true);
       if(b!=null&&tela==Tela.Mundo){
          t.position=Chao(Vector3.MoveTowards(t.position,b.t.position,7*Time.deltaTime));
          if((t.position-b.t.position).magnitude<2&&tempo>=vez){Ferir(b,24+h.Nivel);vez=tempo+1;Animar(t,"Attack");}
       }yield return null;
    }Destroy(t.gameObject);
 }
}
}
