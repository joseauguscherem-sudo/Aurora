using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
namespace Aurora {
// --camera-video: a mesma rota com a câmera do jogo a 6,7 m (atual) e a 5,5 m, em combate e mirando.
//    Mede quanto do cenário cabe na tela (inimigos pelos lados, avisos no chão), FPS desta máquina e grava os quadros.
// --prova-folga: por que a folga de 0,03 m na conta ainda leva dano na simulação.
public partial class Jogo {
 sealed class CampoVisual{public float larguraE,larguraD,frente,atras,alturaHeroi,anel;public bool medido;}
 sealed class RegCamera{
    public string nome;public float dist;public bool dinamica;
    public float fpsMedio,fpsP1,msMax;
    public readonly CampoVisual explora=new CampoVisual(),combate=new CampoVisual();
    public int quadros,pertoQ,pertoVis,ladoQ,ladoVis,marcaQ,marcaInteira,marcaParcial,marcaFora,exploraQ,combateQ;
    public float alturaExploraSoma,alturaCombateSoma;public int coladas;
    public readonly Dictionary<string,float> entrada=new Dictionary<string,float>();
    public readonly List<float> ms=new List<float>();
 }
 static bool NaTela(Vector3 v){return v.z>0&&v.x>.03f&&v.x<.97f&&v.y>.03f&&v.y<.97f;}
 float AlturaDoHeroiNaTela(){
    var pe=cam.WorldToViewportPoint(jogador.position);var cabeca=cam.WorldToViewportPoint(jogador.position+Vector3.up*1.85f);
    return Mathf.Abs(cabeca.y-pe.y);
 }
 // O que a câmera enxerga no chão, na altura do herói, a partir do ponto em que o herói pisa.
 void MedirCampoVisual(CampoVisual r){
    float chaoY=Chao(jogador.position).y;var plano=new Plane(Vector3.up,new Vector3(0,chaoY,0));
    var pe=cam.WorldToViewportPoint(jogador.position);
    float Acertar(Vector3 vp,Vector3 eixo,out bool ok){
       var raio=cam.ViewportPointToRay(vp);float d;ok=plano.Raycast(raio,out d);
       return ok?Vector3.Dot(raio.GetPoint(d)-jogador.position,eixo):0;
    }
    bool ok0;
    var direita=Vector3.ProjectOnPlane(cam.transform.right,Vector3.up).normalized;
    var adiante=Vector3.ProjectOnPlane(cam.transform.forward,Vector3.up).normalized;
    r.larguraE=-Acertar(new Vector3(0,pe.y,0),direita,out ok0);
    r.larguraD=Acertar(new Vector3(1,pe.y,0),direita,out ok0);
    r.frente=Acertar(new Vector3(.5f,1,0),adiante,out ok0);if(!ok0)r.frente=99;
    r.atras=-Acertar(new Vector3(.5f,0,0),adiante,out ok0);
    r.alturaHeroi=AlturaDoHeroiNaTela();r.medido=true;
    // maior círculo de aviso em volta do herói que cabe inteiro, sem passar por trás da barra de habilidades (14% de baixo)
    for(float raio=1;raio<=9;raio+=.1f){
       bool cabe=true;
       for(int k=0;k<48&&cabe;k++){
          float a=k*Mathf.PI/24;
          var v=cam.WorldToViewportPoint(new Vector3(jogador.position.x+Mathf.Sin(a)*raio,chaoY,jogador.position.z+Mathf.Cos(a)*raio));
          cabe=v.z>0&&v.x>.03f&&v.x<.97f&&v.y>.14f&&v.y<.97f;
       }
       if(!cabe)break;
       r.anel=raio;
    }
 }
 // A mesma rota nas três câmeras: o Arqueiro anda, para, mira atirando e anda de lado. Os inimigos começam a ~30 m e chegam pelos lados.
 IEnumerator CameraCena(RegCamera r,bool capturar){
    UnityEngine.Random.InitState(7);
    Time.captureFramerate=capturar?30:0;
    if(!capturar){QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;}
    h=new Heroi{nome="Camera",caminho=5};h.experiencia[1]=2000;h.Fixar();treino=false;Entrar(0,h);LimparArena();yield return null;
    Vector3 p0;if(!AcharPista(out p0))p0=new Vector3(-15,0,-2);
    ZerarHeroi(Chao(p0));distancia=r.dist;cameraDinamica=r.dinamica;tensaoCamera=ombroCamera=0;
    var nomes=new Dictionary<Inimigo,string>();
    var jav=CriarRival(Especie.Lista[1],Chao(p0+new Vector3(-24,0,20)),3000);nomes[jav]="javali";
    var l1=CriarRival(Especie.Lista[0],Chao(p0+new Vector3(22,0,12)),3000);nomes[l1]="lobo 1";
    var l2=CriarRival(Especie.Lista[0],Chao(p0+new Vector3(25,0,20)),3000);nomes[l2]="lobo 2";
    inimigos.Add(jav);inimigos.Add(l1);inimigos.Add(l2);
    if(capturar){pastaVideo=Path.Combine(RaizMovimento(),"camera-"+r.nome);Directory.CreateDirectory(pastaVideo);quadroVideo=0;}
    float t0=tempo,ameacaDesde=-1;
    while(tempo-t0<12){
       float t=tempo-t0;
       vida=MaxVida;energia=100;
       if(t<3f){provaMirar=false;provaAtacar=false;provaAndar=true;direcaoProva=Vector3.forward;}
       else if(t<8f){provaAndar=false;provaMirar=true;provaAtacar=true;}
       else{provaMirar=false;provaAtacar=false;provaAndar=true;direcaoProva=Vector3.right;}
       if(capturar)yield return CapturarQuadroVideo();else yield return new WaitForEndOfFrame();
       if(t<.6f)continue;
       bool ameaca=AmeacaPerto();
       if(!ameaca&&!r.explora.medido&&t>=1f)MedirCampoVisual(r.explora);
       if(ameaca&&ameacaDesde<0)ameacaDesde=t;
       if(ameaca&&!r.combate.medido&&t>=ameacaDesde+2f)MedirCampoVisual(r.combate);
       r.quadros++;r.ms.Add(Time.unscaledDeltaTime*1000);
       float altura=AlturaDoHeroiNaTela();
       // câmera dentro do herói ou debaixo do chão
       if(altura>.6f||cam.transform.position.y<Altura(cam.transform.position)+.3f)r.coladas++;
       if(ameaca){r.combateQ++;r.alturaCombateSoma+=altura;}else{r.exploraQ++;r.alturaExploraSoma+=altura;}
       foreach(var a in inimigos){
          if(a.t==null||!nomes.ContainsKey(a))continue;
          var delta=Vector3.ProjectOnPlane(a.t.position-jogador.position,Vector3.up);
          float d=delta.magnitude;
          var vp=cam.WorldToViewportPoint(a.t.position+Vector3.up*a.e.altura*.5f);
          bool vis=NaTela(vp);
          if(vis&&!r.entrada.ContainsKey(nomes[a]))r.entrada[nomes[a]]=d;
          if(d<=12){r.pertoQ++;if(vis)r.pertoVis++;}
          float lateral=Mathf.Abs(Vector3.Dot(delta,Vector3.ProjectOnPlane(cam.transform.right,Vector3.up).normalized));
          if(d<=14&&lateral>=5){r.ladoQ++;if(vis)r.ladoVis++;}
          if(a.marca){
             int total=0,dentro=0;
             foreach(var lr in a.marca.GetComponentsInChildren<LineRenderer>()){
                if(lr.gameObject.name!="Borda")continue;
                for(int i=0;i<lr.positionCount;i++){var w=lr.useWorldSpace?lr.GetPosition(i):lr.transform.TransformPoint(lr.GetPosition(i));total++;if(NaTela(cam.WorldToViewportPoint(w)))dentro++;}
             }
             if(total>0){r.marcaQ++;if(dentro==total)r.marcaInteira++;else if(dentro>0)r.marcaParcial++;else r.marcaFora++;}
          }
       }
    }
    provaAndar=false;provaMirar=false;provaAtacar=false;
    if(!capturar&&r.ms.Count>0){
       var c=new List<float>(r.ms);c.Sort();float soma=0;foreach(var m in c)soma+=m;
       r.fpsMedio=1000f/(soma/c.Count);r.fpsP1=1000f/c[Mathf.Min(c.Count-1,(int)(c.Count*.99f))];r.msMax=c[c.Count-1];
    }
 }
 string CampoLinha(string rotulo,CampoVisual c){
    if(!c.medido)return rotulo+": sem medida; ";
    return rotulo+": herói "+(100*c.alturaHeroi).ToString("0")+"% da altura da tela, cabem "+c.larguraE.ToString("0.0")+" m à esquerda e "+c.larguraD.ToString("0.0")+" m à direita, "+c.atras.ToString("0.0")+" m atrás, círculo de aviso inteiro até "+c.anel.ToString("0.0")+" m de raio; ";
 }
 string CameraLinha(RegCamera r){
    var s=new StringBuilder();
    s.Append("CAMERA ").Append(r.nome).Append(": quadros com a câmera colada no herói ou enterrada: ").Append(r.coladas).Append(" de ").Append(r.quadros).Append("; ");
    s.Append(CampoLinha("exploração",r.explora)).Append(CampoLinha("combate",r.combate));
    s.Append("herói na tela, média: exploração ").Append(r.exploraQ>0?(100*r.alturaExploraSoma/r.exploraQ).ToString("0"):"-").Append("%, combate ").Append(r.combateQ>0?(100*r.alturaCombateSoma/r.combateQ).ToString("0"):"-").Append("%; ");
    s.Append("inimigos a até 12 m visíveis em ").Append(r.pertoQ>0?(100f*r.pertoVis/r.pertoQ).ToString("0"):"-").Append("% dos quadros; ");
    s.Append("inimigos pelos lados (≥5 m) visíveis em ").Append(r.ladoQ>0?(100f*r.ladoVis/r.ladoQ).ToString("0"):"-").Append("%; ");
    s.Append("aviso no chão inteiro na tela em ").Append(r.marcaQ>0?(100f*r.marcaInteira/r.marcaQ).ToString("0"):"-").Append("%, parcial ").Append(r.marcaQ>0?(100f*r.marcaParcial/r.marcaQ).ToString("0"):"-").Append("%, fora ").Append(r.marcaQ>0?(100f*r.marcaFora/r.marcaQ).ToString("0"):"-").Append("% (").Append(r.marcaQ).Append(" amostras); ");
    s.Append("distância em que cada inimigo entrou na tela: ");
    foreach(var par in r.entrada)s.Append(par.Key).Append(" ").Append(par.Value.ToString("0.0")).Append(" m; ");
    return s.ToString();
 }
 IEnumerator ProvaCameraVideo(){
    emProva=true;Application.runInBackground=true;
    LimparQuadros("camera-");
    var configs=new[]{
       new{nome="antiga",dist=6.7f,dinamica=false},
       new{nome="fixa-5.5",dist=5.5f,dinamica=false},
       new{nome="nova",dist=6.7f,dinamica=true}};
    int coladasNaNova=0;
    // 1) FPS e visibilidade sem capturar quadros, no relógio real e sem sincronismo vertical
    foreach(var c in configs){
       var r=new RegCamera{nome=c.nome,dist=c.dist,dinamica=c.dinamica};
       yield return CameraCena(r,false);
       if(r.dinamica)coladasNaNova+=r.coladas;
       Debug.Log(CameraLinha(r));
       Debug.Log("FPS "+c.nome+": média "+r.fpsMedio.ToString("0")+" quadros/s, 1% piores "+r.fpsP1.ToString("0")+" quadros/s, pior quadro "+r.msMax.ToString("0.0")+" ms ("+r.quadros+" quadros; sem captura, sem sincronismo vertical, janela 1280x720, esta máquina)");
    }
    // 2) a mesma rota gravada, quadro a quadro
    foreach(var c in configs){
       if(c.nome=="fixa-5.5")continue;
       var r=new RegCamera{nome=c.nome,dist=c.dist,dinamica=c.dinamica};
       yield return CameraCena(r,true);
       Debug.Log("CAMERAVIDEO "+c.nome+" quadros "+quadroVideo+" pasta "+pastaVideo);
       Debug.Log(CameraLinha(r));
    }
    Time.captureFramerate=0;distancia=6.7f;cameraDinamica=true;
    if(coladasNaNova>0){Debug.LogError("CAMERA FALHA: a câmera nova colou no herói ou entrou no chão em "+coladasNaNova+" quadros");Application.Quit(54);yield break;}
    Application.Quit();
 }
 // ---------- folga ----------
 IEnumerator ProvaFolga(){
    emProva=true;Application.runInBackground=true;Time.captureFramerate=30;
    h=new Heroi{nome="Folga",caminho=0};treino=true;Entrar(0,h);fase=2;
    // 1) as 24 espécies: aviso e raio medidos no jogo, folga de fuga a pé e correndo (0,3 s de reação)
    var baixa5=new List<string>();var baixa75=new List<string>();var baixa9=new List<string>();
    foreach(var e in Especie.Lista){
       var parado=new Registro();
       yield return Cenario(parado,e,new Vector3(0,0,3),new Vector3(0,0,-5),14,Parado,true,.6f,e.Dragao?6000:65);
       if(parado.avisos==0)continue;
       float a=parado.atraso,rr=parado.raio;
       float f58=5.8f*(a-.3f)-rr,f75=7.5f*(a-.3f)-rr,f9=9f*(a-.3f)-rr;
       Debug.Log("FOLGA-TABELA "+e.nome+": aviso "+a.ToString("0.00")+" s, raio "+rr.ToString("0.0")+" m"+(parado.linha?" (linha)":"")+"; folga a pé "+f58.ToString("0.00")+" m, correndo a 7,5 "+f75.ToString("0.00")+" m, correndo a 9 "+f9.ToString("0.00")+" m");
       if(f58<.5f)baixa5.Add(e.nome);if(f75<.5f)baixa75.Add(e.nome);if(f9<.5f)baixa9.Add(e.nome);
    }
    Debug.Log("FOLGA-RESUMO folga menor que 0,5 m a pé: "+baixa5.Count+" espécies; correndo a 7,5 m/s: "+baixa75.Count+"; correndo a 9 m/s: "+baixa9.Count);
    // 2) a simulação, com a reação variando
    foreach(int idx in new[]{6,9,12,21,0,3,1}){
       var e=Especie.Lista[idx];
       float aviso=0,raio=0;float limiteSim=-1;bool quebrou=false;
       foreach(float reacao in new[]{0f,.1f,.2f,.25f,.3f,.35f,.4f}){
          var r=new Registro();float moveu=-1,dImp=-1;bool viu=false;float reacaoPedida=reacao;
          yield return Cenario(r,e,new Vector3(0,0,3),new Vector3(0,0,-5),14,(x,t)=>{
             if(x.avisoEm<0)return;
             if(moveu<0&&Mathf.Abs(jogador.position.x)>.001f)moveu=tempo;
             if(!viu&&x.impactoPrevisto>0&&tempo>=x.impactoPrevisto-.0005f){
                viu=true;dImp=Perigo.Distancia(jogador.position.x,jogador.position.z,x.rival.origem.x,x.rival.origem.z,x.rival.alvo.x,x.rival.alvo.z,x.linha);
             }
             if(tempo>=x.avisoEm+reacaoPedida){direcaoProva=Vector3.right;provaAndar=true;}
          },true,.6f,65);
          aviso=r.atraso;raio=r.raio;
          bool acertou=r.danosNoPrimeiroGolpe>0;
          Debug.Log("FOLGA-SIM "+e.nome+": reação pedida "+reacao.ToString("0.00")+" s; o herói começou a andar "+(moveu<0?"-":(moveu-r.avisoEm).ToString("0.00"))+" s depois do aviso; no impacto estava a "+(dImp<0?"-":dImp.ToString("0.00"))+" m do centro (raio "+raio.ToString("0.00")+" m); "+(acertou?"ACERTADO":"escapou"));
          if(!acertou&&!quebrou)limiteSim=reacao;
          if(acertou)quebrou=true;
       }
       float limiteConta=aviso-raio/5.8f;
       Debug.Log("FOLGA-EXPLICA "+e.nome+": aviso "+aviso.ToString("0.00")+" s, raio "+raio.ToString("0.0")+" m. Na conta o herói a pé (5,8 m/s) escapa se começar a andar até "+limiteConta.ToString("0.000")+" s depois do aviso (folga "+(5.8f*(aviso-.3f)-raio).ToString("0.00")+" m com 0,3 s). Na simulação o maior atraso pedido que escapa é "+limiteSim.ToString("0.00")+" s; diferença de "+(limiteConta-limiteSim).ToString("0.00")+" s.");
    }
    Time.captureFramerate=0;
    Application.Quit();
 }
}
}
