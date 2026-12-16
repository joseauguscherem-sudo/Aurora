using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
namespace Aurora {
// Cenários em jogo do Dragão de Gelo, chamados por --prova-combate. O herói fica no mundo aberto, com o dragão ao norte (+z).
public partial class Jogo {
 sealed class RegistroGelo{
    public Inimigo rival;public Catedral c;
    public readonly float[] fasesEm={-1,-1,-1,-1,-1};
    public float tColisao=-1,tImpacto=-1,impactoPrevisto=-1,danoEm=-1,tGolpe=-1,tChegada=-1,tFim=-1,vidaFinal;
    public int danos;public bool visualDesalinhado;public float menorDistParede=99,deslocamento;
    public Vector3 posInicial;public bool bloqueadoAtras,abertoNoCorredor,parar;public int golpesNaRecuperacao,danosNaSequencia,omitidas=-1,pecas;public float menorV=999;
 }
 Vector3 localDoGelo;bool temLocalDoGelo;
 // Procura terreno que comporte o pouso a 14 m e a muralha, com o dragão ao norte do herói.
 bool AcharLocalDoGelo(out Vector3 heroi){
    if(temLocalDoGelo){heroi=localDoGelo;return true;}
    heroi=Vector3.zero;
    for(int anel=60;anel<=300;anel+=30)for(int g=0;g<24;g++){
       var h0=Chao(Quaternion.Euler(0,g*15,0)*Vector3.forward*anel);
       var pouso=Chao(h0+Vector3.forward*14);float baseY=pouso.y;
       var inicio=Chao(h0+Vector3.forward*20);
       if(!PontoLivreGelo(h0.x,h0.z,baseY)||!PontoLivreGelo(inicio.x,inicio.z,baseY))continue;
       // A prova quer a muralha inteira (três blocos); o jogo aceita menos e encolhe.
       var inteira=Muralha.Montar(pouso.x,pouso.z,h0.x,h0.z,11,(x,z)=>PontoLivreGelo(x,z,baseY));
       if(inteira==null||inteira.Pecas!=3)continue;
       localDoGelo=h0;temLocalDoGelo=true;heroi=h0;return true;
    }
    return false;
 }
 void Rumo(Vector3 alvo,float parar=.35f){
    var d=Vector3.ProjectOnPlane(alvo-jogador.position,Vector3.up);
    provaAndar=d.magnitude>parar;
    if(provaAndar)direcaoProva=d.normalized;
 }
 // Roda uma luta do Gelo já com menos de 50% de vida, até o fim da sequência mais folga.
 IEnumerator RodarGelo(RegistroGelo r,int classe,Vector3 heroiPos,Vector3 dragaoPos,System.Action<RegistroGelo> roteiro,float maximo=45,float depoisDoFim=1.2f,int especie=17){
    h=new Heroi{nome="Gelo",caminho=classe*5};h.experiencia[classe]=2000;h.Fixar();treino=false;
    Entrar(0,h);LimparArena();yield return null;
    ZerarHeroi(heroiPos);
    var a=CriarRival(Especie.Lista[especie],dragaoPos,6000);a.hp=a.max*.45f;r.rival=a;inimigos.Add(a);
    r.posInicial=heroiPos;
    float t0=tempo,fim=-1,hpAnt=a.hp;int ultima=-1;
    while(tempo-t0<maximo){
       roteiro?.Invoke(r);
       float v0=vida;
       yield return null;
       if(vida<v0-.01f){r.danos++;if(r.danoEm<0)r.danoEm=tempo;if(r.tFim<0)r.danosNaSequencia++;}
       var c=a.cat;
       if(c!=null){
          r.c=c;
          if(c.fase!=ultima){
             ultima=c.fase;r.fasesEm[c.fase]=tempo;
             if(c.fase==3){ConferirMarca(a);r.impactoPrevisto=a.impacto;}
          }
          if(r.tColisao<0&&muralhaAtiva!=null)for(int i=0;i<muralhaAtiva.Pecas;i++)if(muralhaAtiva.Colide(i)){r.tColisao=tempo;break;}
          if(c.caiu&&r.tImpacto<0)r.tImpacto=tempo;
          if(muralhaAtiva!=null){
             if(r.omitidas<0){r.pecas=muralhaAtiva.Pecas;r.omitidas=0;for(int i=0;i<muralhaAtiva.Pecas;i++)if(!muralhaAtiva.viva[i])r.omitidas++;}
             // Posição do herói em relação à linha da muralha enquanto os blocos estão de pé.
             bool tudoAlto=true;for(int i=0;i<muralhaAtiva.Pecas;i++)if(muralhaAtiva.viva[i]&&muralhaAtiva.altura[i]<.99f)tudoAlto=false;
             if(tudoAlto){float uu,vv;muralhaAtiva.Local(jogador.position.x,jogador.position.z,out uu,out vv);r.menorV=Mathf.Min(r.menorV,vv);}
             foreach(var b in blocosGelo){
                if(!b)continue;
                int i=int.Parse(b.name.Substring(14));
                bool colide=muralhaAtiva.Colide(i),visivel=b.localScale.y>Muralha.ColideAcima+.02f;
                // Só importa a colisão existir sem gelo visível (ou o contrário) fora da faixa de transição.
                if(colide!=visivel&&Mathf.Abs(b.localScale.y-Muralha.ColideAcima)>.06f)r.visualDesalinhado=true;
             }
             for(int i=0;i<muralhaAtiva.Pecas;i++)if(muralhaAtiva.viva[i])r.menorDistParede=Mathf.Min(r.menorDistParede,muralhaAtiva.Distancia(jogador.position.x,jogador.position.z,i));
          }
       }
       if(a.hp<hpAnt-.01f){if(r.tGolpe<0)r.tGolpe=tempo;if(c!=null&&c.fase==4)r.golpesNaRecuperacao++;}
       hpAnt=a.hp;
       r.deslocamento=Mathf.Max(r.deslocamento,Vector3.Distance(jogador.position,r.posInicial));
       if(r.c!=null&&a.cat==null&&fim<0){fim=tempo+depoisDoFim;r.tFim=tempo;}
       if(fim>=0&&tempo>=fim)break;
       if(vida<=0||r.parar)break;
    }
    r.vidaFinal=vida;provaAndar=false;provaAtacar=false;
 }
 bool provaCameraAtiva,provaSemEfeitos;
 Vector3 provaCamPos;Quaternion provaCamRot;
 string pastaVideo;int quadroVideo;
 IEnumerator CapturarQuadroVideo(){
    yield return new WaitForEndOfFrame();
    var img=ScreenCapture.CaptureScreenshotAsTexture();
    if(img){File.WriteAllBytes(Path.Combine(pastaVideo,"q"+quadroVideo.ToString("D4")+".png"),img.EncodeToPNG());Destroy(img);}
    quadroVideo++;
 }
 // Grava a sequência do Gelo, quadro a quadro, em duas versões: "rig" (sem nenhum efeito de impacto, para ver a animação)
 // e "completo" (com efeitos e o Guerreiro usando o corredor seguro). Janela de 1280x720 a 30 quadros por segundo.
 IEnumerator ProvaGeloVideo(){
    emProva=true;Application.runInBackground=true;Time.captureFramerate=30;filmar=true;
    Vector3 heroi;
    if(!AcharLocalDoGelo(out heroi)){Debug.LogError("sem terreno para o Gelo");Application.Quit(52);yield break;}
    var inicioDragao=Chao(heroi+Vector3.forward*20);
    foreach(string modo in new[]{"rig","completo"}){
       pastaVideo=Path.Combine(Application.temporaryCachePath,"gelo-"+modo);
       if(Directory.Exists(pastaVideo))Directory.Delete(pastaVideo,true);
       Directory.CreateDirectory(pastaVideo);quadroVideo=0;
       provaSemEfeitos=modo=="rig";
       h=new Heroi{nome="Video",caminho=0};h.experiencia[0]=2000;h.Fixar();treino=false;Entrar(0,h);LimparArena();yield return null;
       ZerarHeroi(heroi);
       var a=CriarRival(Especie.Lista[17],inicioDragao,6000);a.hp=a.max*.45f;inimigos.Add(a);
       provaCameraAtiva=true;
       float t0=tempo,fimEm=-1;int ultima=-1,etapa=0;Vector3 entrada=Vector3.zero,saida=Vector3.zero,golpe=Vector3.zero;
       Vector3 camSuave=Vector3.zero;bool iniciou=false;
       while(tempo-t0<40){
          var c=a.cat;
          if(c!=null&&c.fase!=ultima){ultima=c.fase;Debug.Log("GELOQUADRO "+modo+" fase "+c.fase+" quadro "+quadroVideo);}
          // Roteiro do herói só na versão completa: entra pelo corredor seguro e ataca na recuperação.
          if(modo=="completo"&&c!=null&&c.fase>=3){
             if(etapa==0){
                int seguro=1-c.muro.perigo;float a0,b0,a1,b1,rr;c.muro.Corredor(seguro,out a0,out b0,out a1,out b1,out rr);
                entrada=Chao(new Vector3(a0,0,b0));saida=Chao(new Vector3(a1,0,b1));
                if(Vector3.Distance(entrada,jogador.position)>Vector3.Distance(saida,jogador.position)){var tr=entrada;entrada=saida;saida=tr;}
                golpe=c.pouso-Vector3.forward*2.6f;etapa=1;
             }
             if(etapa==1){Rumo(entrada,.5f);if(Vector3.Distance(jogador.position,entrada)<.6f)etapa=2;}
             else if(etapa==2){Rumo(saida,.5f);if(Vector3.Distance(jogador.position,saida)<.6f)etapa=3;}
             else{Rumo(golpe,.3f);if(Vector3.Distance(jogador.position,c.pouso)<3.6f)provaAtacar=true;}
          }
          // Câmera: no rig, três-quartos de frente seguindo o dragão; no completo, plano aberto que mostra dragão, muralha e herói.
          var alvo=a.t.position+Vector3.up*2.4f;
          if(modo=="rig"){
             float yawBase=a.t.eulerAngles.y;
             var pos=alvo+Quaternion.Euler(0,yawBase+90,0)*Vector3.forward*20f+Vector3.up*3.5f;
             camSuave=iniciou?Vector3.Lerp(camSuave,pos,.07f):pos;iniciou=true;
             provaCamPos=camSuave;provaCamRot=Quaternion.LookRotation(alvo-camSuave);
          }else{
             var meio=(Chao(heroi+Vector3.forward*14)+heroi)/2+Vector3.up*2;
             var pos=meio+Vector3.right*10f+Vector3.up*27f-Vector3.forward*17f;
             camSuave=iniciou?Vector3.Lerp(camSuave,pos,.1f):pos;iniciou=true;
             provaCamPos=camSuave;provaCamRot=Quaternion.LookRotation(meio+Vector3.up*1f-camSuave);
          }
          yield return CapturarQuadroVideo();
          if(a.cat==null&&ultima>=0&&fimEm<0)fimEm=tempo+1.5f;
          if(fimEm>=0&&tempo>=fimEm)break;
       }
       provaCameraAtiva=false;provaAndar=false;provaAtacar=false;
       Debug.Log("GELOVIDEO "+modo+" quadros "+quadroVideo+" pasta "+pastaVideo);
       LimparArena();LimparMuralha();
    }
    provaSemEfeitos=false;Time.captureFramerate=0;
    Application.Quit();
 } static bool Ate(float a,float b){return a>=0&&b>=0&&a<=b+.001f;}
 IEnumerator ConferirCatedralDeGelo(){
    Vector3 heroi;
    if(!AcharLocalDoGelo(out heroi)){Conferir(false,"Dragão de Gelo: terreno","nenhum terreno plano com espaço para a muralha foi encontrado");yield break;}
    var inicioDragao=Chao(heroi+Vector3.forward*20);
    RegistroGelo r;
    // ---- A: a sequência completa, uma vez, com o herói parado ----
    int antesCatedrais=catedraisIniciadas,antesFurias=furiasDisparadas;
    r=new RegistroGelo();
    yield return RodarGelo(r,0,heroi,inicioDragao,x=>{},45,6);
    var c=r.c;
    bool ordem=c!=null&&r.fasesEm[0]>=0&&Ate(r.fasesEm[0],r.fasesEm[1])&&Ate(r.fasesEm[1],r.fasesEm[2])&&Ate(r.fasesEm[2],r.fasesEm[3])&&Ate(r.fasesEm[3],r.fasesEm[4])&&r.tFim>0;
    Conferir(ordem,"Gelo: sequência completa","pouso, finca, muralha, marca, impacto e recuperação em ordem; fases em "+string.Join(", ",System.Array.ConvertAll(r.fasesEm,x=>x.ToString("0.0")))+" e fim em "+r.tFim.ToString("0.0")+" s");
    Conferir(catedraisIniciadas-antesCatedrais==1&&furiasDisparadas-antesFurias==1,"Gelo: a fúria dispara uma vez","fúria "+(furiasDisparadas-antesFurias)+" vez, sequência "+(catedraisIniciadas-antesCatedrais)+" vez em 45 s de luta com menos de 50% de vida");
    float avisoMuro=r.tColisao-r.fasesEm[1];
    Conferir(r.fasesEm[1]>=0&&r.tColisao>=0&&avisoMuro>=1.5f,"Gelo: o aviso da muralha vem antes da colisão","a geada aparece no chão e a colisão só começa "+avisoMuro.ToString("0.00")+" s depois");
    float avisoGelo=r.impactoPrevisto-r.fasesEm[3];
    Conferir(r.fasesEm[3]>=0&&r.tImpacto>=0&&avisoGelo>=2f&&r.tImpacto>=r.impactoPrevisto-.05f,"Gelo: o corredor é marcado antes da queda","aviso de "+avisoGelo.ToString("0.00")+" s, queda em "+r.tImpacto.ToString("0.00")+" s, prevista para "+r.impactoPrevisto.ToString("0.00")+" s");
    Conferir(r.danosNaSequencia==0&&r.tFim>0,"Gelo: zero dano a quem fica fora do corredor perigoso","herói parado na linha do eixo, fora dos dois corredores, não levou dano durante a sequência (os golpes normais de fúria depois dela não contam)");
    yield return null;yield return null;
    Conferir(muralhaAtiva==null&&GameObject.Find("Catedral de Geada")==null&&!r.visualDesalinhado,"Gelo: o gelo e a colisão somem juntos","depois da recuperação não resta peça, linha, poeira nem colisão; durante a descida a colisão só existe enquanto o bloco está visível");
    // ---- B: o corredor perigoso machuca uma vez, só no impacto ----
    r=new RegistroGelo();bool entrou=false;Vector3 centroPerigo=Vector3.zero;
    yield return RodarGelo(r,0,heroi,inicioDragao,x=>{
       if(x.c!=null&&x.c.fase==3&&!entrou){
          entrou=true;float a0,b0,a1,b1,rr;x.c.muro.Corredor(x.c.muro.perigo,out a0,out b0,out a1,out b1,out rr);
          centroPerigo=Chao(new Vector3((a0+a1)/2,0,(b0+b1)/2));jogador.position=centroPerigo;
       }
       if(entrou&&x.c!=null&&x.c.fase==3)jogador.position=centroPerigo;
    },45,.5f);
    Conferir(r.danosNaSequencia==1&&r.danoEm>=r.impactoPrevisto-.001f,"Gelo: nenhum dano antes do impacto","quem entra no corredor marcado leva um dano só, em "+r.danoEm.ToString("0.00")+" s, impacto previsto em "+r.impactoPrevisto.ToString("0.00")+" s");
    // ---- C: o corredor seguro, o Guerreiro chega e acerta dentro da recuperação ----
    r=new RegistroGelo();int etapa=0;Vector3 entradaSegura=Vector3.zero,saidaSegura=Vector3.zero,paraOGolpe=Vector3.zero;
    yield return RodarGelo(r,0,heroi,inicioDragao,x=>{
       var cc=x.c;if(cc==null||cc.fase<3)return;
       if(etapa==0){
          int seguro=1-cc.muro.perigo;float a0,b0,a1,b1,rr;cc.muro.Corredor(seguro,out a0,out b0,out a1,out b1,out rr);
          entradaSegura=Chao(new Vector3(a0,0,b0));saidaSegura=Chao(new Vector3(a1,0,b1));
          // A entrada fica do lado do dragão ou do herói, conforme o eixo: o herói vem do sul.
          if(Vector3.Distance(entradaSegura,jogador.position)>Vector3.Distance(saidaSegura,jogador.position)){var troca=entradaSegura;entradaSegura=saidaSegura;saidaSegura=troca;}
          paraOGolpe=cc.pouso-Vector3.forward*2.6f;etapa=1;
       }
       if(etapa==1){Rumo(entradaSegura,.5f);if(Vector3.Distance(jogador.position,entradaSegura)<.6f)etapa=2;}
       else if(etapa==2){Rumo(saidaSegura,.5f);if(Vector3.Distance(jogador.position,saidaSegura)<.6f)etapa=3;}
       else{Rumo(paraOGolpe,.3f);if(Vector3.Distance(jogador.position,cc.pouso)<3.6f){if(r.tChegada<0)r.tChegada=tempo;provaAtacar=true;}}
    },45,.5f);
    float janela=r.fasesEm[4]>=0?r.fasesEm[4]+TempoRecupera:-1;
    Conferir(r.danosNaSequencia==0&&r.tChegada>=0,"Gelo: o corredor seguro é alcançável a pé","o herói andou pelo corredor sem gelo e chegou ao dragão em "+r.tChegada.ToString("0.00")+" s, sem dano");
    Conferir(r.golpesNaRecuperacao>=1&&r.tGolpe<=janela,"Gelo: o Guerreiro tem uma chance real de contra-atacar","o Guerreiro chegou em "+r.tChegada.ToString("0.00")+" s e acertou "+r.golpesNaRecuperacao+" golpe(s) com o dragão recuperando (impacto em "+r.tImpacto.ToString("0.00")+" s, recuperação até "+janela.ToString("0.00")+" s)");
    // ---- D: o Arqueiro não acerta de trás do bloco, acerta pelo corredor seguro ----
    r=new RegistroGelo();bool medidoAtras=false,medidoCorredor=false;Vector3 ponto=Vector3.zero;
    yield return RodarGelo(r,1,heroi,inicioDragao,x=>{
       var cc=x.c;if(cc==null||cc.fase<3)return;
       if(!medidoAtras){
          medidoAtras=true;
          x.bloqueadoAtras=!CaminhoAberto(jogador.position,cc.pouso);
          int seguro=1-cc.muro.perigo;float u=cc.muro.CentroDoCorredor(seguro);float px,pz;cc.muro.Ponto(u,3f,out px,out pz);ponto=Chao(new Vector3(px,0,pz));
       }
       Rumo(ponto,.4f);
       if(Vector3.Distance(jogador.position,ponto)<.7f){
          if(!medidoCorredor){medidoCorredor=true;x.abertoNoCorredor=CaminhoAberto(jogador.position,cc.pouso);}
          provaAtacar=true;
       }
    },45,.5f);
    Conferir(r.bloqueadoAtras,"Gelo: a muralha bloqueia o tiro de quem fica atrás do bloco","com a muralha de pé, o caminho do herói parado ao dragão está fechado");
    Conferir(r.abertoNoCorredor&&r.danosNaSequencia==0&&r.golpesNaRecuperacao>=1,"Gelo: o Arqueiro acerta pela abertura do corredor seguro","de dentro do corredor a linha abre e "+r.golpesNaRecuperacao+" tiro(s) acertam com o dragão recuperando, sem dano ao herói");
    // ---- E: a muralha não prende nem empurra o herói ----
    r=new RegistroGelo();Vector3 sobreALinha=Vector3.zero;bool postou=false;
    yield return RodarGelo(r,0,heroi,inicioDragao,x=>{
       var cc=x.c;if(cc==null)return;
       if(cc.fase==1&&!postou){postou=true;float cx,cz;cc.muro.Ponto(0,0,out cx,out cz);sobreALinha=Chao(new Vector3(cx,0,cz));jogador.position=sobreALinha;}
       if(postou&&cc.fase>=1&&cc.fase<=3)jogador.position=sobreALinha;
    },45,.3f);
    Conferir(postou&&Vector3.Distance(jogador.position,sobreALinha)<.05f&&r.omitidas==1&&r.pecas==3&&r.menorDistParede>=.9f&&r.menorDistParede<90,"Gelo: o herói em cima da linha não é empurrado","parado sobre o centro da futura muralha: o bloco que cairia nele não nasceu ("+r.omitidas+" de "+r.pecas+" peças omitida), ele não saiu do lugar e o bloco mais próximo ficou a "+r.menorDistParede.ToString("0.00")+" m");
    r=new RegistroGelo();bool pronto=false;float zParede=0;
    yield return RodarGelo(r,0,heroi,inicioDragao,x=>{
       var cc=x.c;if(cc==null||cc.fase<3)return;
       if(!pronto){pronto=true;float cx,cz;cc.muro.Ponto(0,0,out cx,out cz);zParede=cz;}
       // Anda reto para o centro do bloco: a colisão tem que segurá-lo do lado do herói.
       Rumo(new Vector3(jogador.position.x,0,zParede+6),.2f);
    },45,.2f);
    Conferir(pronto&&r.menorV<900&&r.menorV>=Muralha.Espessura/2-.05f,"Gelo: a colisão segura o herói do lado certo","empurrando para dentro do bloco com ele de pé, o herói ficou a no mínimo "+(r.menorV-Muralha.Espessura/2).ToString("0.00")+" m da face, do lado dele; só passou depois de a muralha baixar");
    // ---- F: reiniciar a luta no meio da muralha não deixa objeto ativo ----
    r=new RegistroGelo();bool reiniciou=false;
    yield return RodarGelo(r,0,heroi,inicioDragao,x=>{
       if(!reiniciou&&x.c!=null&&x.c.fase==3){reiniciou=true;Entrar(0,h);x.parar=true;}
    },20,.2f);
    yield return null;yield return null;
    int sobras=0;foreach(var obj in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))if(obj&&(obj.name=="Catedral de Geada"||obj.name.StartsWith("Bloco de gelo")||obj.name.StartsWith("Gelo caído")||obj.name.StartsWith("Lasca ")||obj.name=="Área de perigo"))sobras++;
    Conferir(reiniciou&&muralhaAtiva==null&&sobras==0,"Gelo: reiniciar a luta não deixa objeto ativo","depois de Entrar no meio da marca: colisão nula, "+sobras+" objeto(s) de gelo ou aviso na cena");
    // ---- G: parede bloqueia o sopro de outro dragão ----
    LimparArena();
    var teste=new RegistroGelo();
    yield return SoproContraMuralha(teste,heroi,inicioDragao);
    LimparArena();LimparMuralha();
 }
 // Com a muralha de pé, um dragão de linha (Raio) não ataca nem fere quem está atrás do bloco; sem ela, ataca e fere.
 IEnumerator SoproContraMuralha(RegistroGelo r,Vector3 heroi,Vector3 inicioDragao){
    foreach(bool comMuralha in new[]{true,false}){
       h=new Heroi{nome="Sopro",caminho=0};h.Fixar();treino=false;Entrar(0,h);LimparArena();yield return null;
       ZerarHeroi(heroi);
       var pouso=Chao(heroi+Vector3.forward*14);
       if(comMuralha){
          var m=Muralha.Montar(pouso.x,pouso.z,heroi.x,heroi.z,11,(x,z)=>PontoLivreGelo(x,z,pouso.y));
          if(m==null){Conferir(false,"Gelo: a parede bloqueia o sopro","sem espaço para montar a muralha de teste");yield break;}
          for(int i=0;i<m.Pecas;i++)m.altura[i]=1;
          CriarBlocosDeGelo(m);AplicarAlturaDoGelo(1);muralhaAtiva=m;
       }
       var a=CriarRival(Especie.Lista[18],pouso,6000);inimigos.Add(a);a.alerta=tempo+999;
       var rr=new RegistroGelo();int avisos=0;int danos=0;float t0=tempo;bool ativo=false;
       while(tempo-t0<5){
          float v0=vida;yield return null;
          if(vida<v0-.01f)danos++;
          bool agora=a.impacto>0;if(agora&&!ativo)avisos++;ativo=agora;
       }
       if(comMuralha)Conferir(danos==0&&!CaminhoAberto(pouso,heroi),"Gelo: a parede bloqueia o sopro","com a muralha de pé, o dragão de linha não fere o herói parado atrás do bloco em 5 s (avisos "+avisos+", danos "+danos+")");
       else Conferir(avisos>=1&&danos>=1,"Gelo: controle do sopro sem a muralha","sem a muralha o mesmo dragão ataca ("+avisos+" aviso) e fere ("+danos+" dano)");
       LimparMuralha();
    }
 }
}
}
