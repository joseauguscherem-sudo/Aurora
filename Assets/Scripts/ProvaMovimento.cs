using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
namespace Aurora {
// Provas de movimento do herói em jogo, só para Guerreiro e Arqueiro:
//   --esquiva-video  esquiva de perfil e em três-quartos, em velocidade normal e lenta (quadros em PNG)
//   --corrida-prova  varredura de velocidade da corrida, deslize do pé, voo, joelho e tronco; vídeo de 9 contra 7,5 m/s
//   --camera-video   câmera a 6,7 m contra 5,5 m na mesma rota, em combate e mirando; visibilidade medida; FPS
//   --prova-folga    por que a folga de 0,03 m na conta ainda leva dano na simulação
// Uso: Aurora.exe --corrida-prova -logFile corrida.log -screen-fullscreen 0 -screen-width 1280 -screen-height 720
public partial class Jogo {
 System.Action provaCamera;
 float velocidadeCorrida=Ritmo.VelocidadeCorrida,naturalCorrida=Ritmo.NaturalCorrida;
 static string RaizMovimento(){return Path.Combine(Application.temporaryCachePath,"movimento");}
 // Cada prova apaga só as próprias pastas de quadros.
 static void LimparQuadros(string prefixo){
    string raiz=RaizMovimento();Directory.CreateDirectory(raiz);
    foreach(var d in Directory.GetDirectories(raiz))if(Path.GetFileName(d).StartsWith(prefixo))Directory.Delete(d,true);
 }
 static bool Flag(string nome){return System.Array.IndexOf(System.Environment.GetCommandLineArgs(),nome)>=0;}
 // ---------- terreno ----------
 static List<Vector3> PercursoDeCorrida(Vector3 inicio,float v,float lado){
    var pontos=new List<Vector3>();var p=inicio;
    for(float t=0;t<=CorridaTotal;t+=.1f){
       var d=DirecaoDoPercurso(t);pontos.Add(p);p+=d*v*.1f;
    }
    pontos.Add(p);
    return pontos;
 }
 const float CorridaPartida=.5f,CorridaReta=2.2f,CorridaCurva=3.6f,CorridaReta2=4.3f,CorridaTotal=5.5f;
 static Vector3 DirecaoDoPercurso(float t){
    float hd=t<CorridaReta?0:Mathf.Lerp(0,90,Mathf.SmoothStep(0,1,(t-CorridaReta)/(CorridaCurva-CorridaReta)));
    hd*=Mathf.Deg2Rad;return new Vector3(Mathf.Sin(hd),0,Mathf.Cos(hd));
 }
 static float RumoDoPercurso(float t){return Mathf.Atan2(DirecaoDoPercurso(t).x,DirecaoDoPercurso(t).z)*Mathf.Rad2Deg;}
 bool achouPista;Vector3 pistaAchada;
 // Árvores, pedras e arbustos do cenário: sem colisão, mas tapam a câmera lateral da prova.
 List<Vector3> ObstaculosVisuais(){
    var lista=new List<Vector3>();
    foreach(var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)){
       string n=t.name;
       if(n.Contains("Tree")||n.Contains("Pine")||n.Contains("Rock")||n.Contains("Bush")||n.Contains("casa")||n.Contains("House"))lista.Add(t.position);
    }
    return lista;
 }
 // Terreno plano e livre para a reta, a curva e a parada da corrida mais rápida.
 bool AcharPista(out Vector3 inicio){
    if(achouPista){inicio=pistaAchada;return true;}
    inicio=Vector3.zero;
    var obstaculos=ObstaculosVisuais();int falhaTerreno=0,falhaObstaculo=0;
    foreach(float tolerancia in new[]{.9f,1.5f,2.2f,3.2f})
    foreach(float folga in new[]{8f,6.5f,5f})
    for(int anel=40;anel<=340;anel+=10)for(int g=0;g<36;g++){
       var p0=Chao(Quaternion.Euler(0,g*10+anel,0)*Vector3.forward*anel);float baseY=p0.y;
       bool ok=true;
       foreach(float v in new[]{6f,8f,10f}){
          foreach(var p in PercursoDeCorrida(p0,v,0)){
             foreach(var d in new[]{Vector3.zero,Vector3.right*2.5f,Vector3.left*2.5f,Vector3.forward*2.5f,Vector3.back*2.5f})
                if(!PontoLivreGelo(p.x+d.x,p.z+d.z,baseY,tolerancia)){ok=false;falhaTerreno++;break;}
             if(!ok)break;
             foreach(var o in obstaculos)if((o.x-p.x)*(o.x-p.x)+(o.z-p.z)*(o.z-p.z)<folga*folga){ok=false;falhaObstaculo++;break;}
             if(!ok)break;
          }
          if(!ok)break;
       }
       if(ok){pistaAchada=p0;achouPista=true;inicio=p0;Debug.Log("PISTA em "+p0+" livre de "+obstaculos.Count+" objetos de cenário a "+folga.ToString("0.0")+" m, desnível até "+tolerancia.ToString("0.0")+" m");return true;}
    }
    Debug.Log("PISTA não achada: "+obstaculos.Count+" objetos de cenário; candidatos reprovados por terreno "+falhaTerreno+" e por objeto "+falhaObstaculo);
    return false;
 }
 // ---------- esquiva ----------
 IEnumerator ProvaEsquivaVideo(){
    emProva=true;Application.runInBackground=true;Time.captureFramerate=30;filmar=true;
    string raiz=RaizMovimento();LimparQuadros("esquiva-");
    Vector3 inicio;if(!AcharPista(out inicio))inicio=new Vector3(-15,0,-2);
    foreach(int classe in new[]{1,0}){
       h=new Heroi{nome="Video",caminho=classe*5};h.experiencia[classe]=2000;h.Fixar();treino=false;Entrar(0,h);LimparArena();yield return null;
       foreach(string vista in new[]{"perfil","tresquartos"})
       foreach(float vel in new[]{1f,.25f}){
          pastaVideo=Path.Combine(raiz,"esquiva-"+Caminhos.Familias[classe]+"-"+vista+"-"+(vel>=1?"normal":"lento"));
          Directory.CreateDirectory(pastaVideo);quadroVideo=0;
          Time.timeScale=1;ZerarHeroi(Chao(inicio));
          var deslocamento=vista=="perfil"?new Vector3(-3.4f,1.15f,0):new Vector3(-2.4f,1.55f,-2.7f);
          provaCamera=()=>{
             var alvo=jogador.position+Vector3.up*.95f;
             var pos=jogador.position+deslocamento;pos.y=Mathf.Max(pos.y,Altura(pos)+.9f);
             cam.transform.position=pos;
             cam.transform.rotation=Quaternion.LookRotation(alvo-pos);
          };
          // a esquiva é para a frente do herói: a câmera a -x é um perfil de verdade; a de três-quartos fica atrás e à esquerda
          float s0=tempo;while(tempo-s0<.7f)yield return null;
          Time.timeScale=vel;
          float t0=tempo;bool fez=false;
          while(tempo-t0<1.25f){
             if(!fez&&tempo-t0>=.2f){fez=true;EsquivarTeste(Vector3.forward);}
             yield return CapturarQuadroVideo();
          }
          Time.timeScale=1;
          Debug.Log("ESQUIVAVIDEO "+Caminhos.Familias[classe]+" "+vista+" "+(vel>=1?"normal":"lento")+" quadros "+quadroVideo+" pasta "+pastaVideo);
       }
    }
    provaCamera=null;Time.timeScale=1;Time.captureFramerate=0;
    Application.Quit();
 }
 // ---------- corrida ----------
 sealed class AcumCorrida{
    public int q,plantados,voo,pisadas,anomalias;public float esc,t,incl,dist,clipe;
    public readonly List<float> lista=new List<float>(),joelhos=new List<float>();
    public Vector3 anterior;public bool tem;
 }
 readonly Dictionary<string,AcumCorrida> acumulado=new Dictionary<string,AcumCorrida>();
 readonly bool[] cFirme=new bool[2];
 readonly Vector3[] cAntes=new Vector3[2];
 readonly Transform[] joelhoOsso=new Transform[2];Transform pelveOsso;
 void CorridaPreparar(){
    acumulado.Clear();joelhoOsso[0]=joelhoOsso[1]=null;pelveOsso=null;
    foreach(var o in corpo.GetComponentsInChildren<Transform>()){
       if(o.name=="calf_l")joelhoOsso[0]=o;
       if(o.name=="calf_r")joelhoOsso[1]=o;
       if(o.name=="pelvis")pelveOsso=o;
    }
    for(int i=0;i<2;i++)cFirme[i]=false;
 }
 // Amostra depois do LateUpdate. "Apoiado" = o pé que o próprio jogo considera apoiado (peso > 0,9, ponto do pé a menos de 5,4 cm do chão).
 // Quadro em que o herói foi deslocado mais do que o comando (correção de colisão) não entra na conta.
 void CorridaAmostrar(string marca){
    AcumCorrida a;if(!acumulado.TryGetValue(marca,out a)){a=new AcumCorrida();acumulado[marca]=a;}
    float dt=Mathf.Max(.0001f,Time.deltaTime);
    var plano=new Vector3(jogador.position.x,0,jogador.position.z);
    if(a.tem&&Vector3.Distance(plano,a.anterior)>(Mathf.Max(velocidadeCorrida,5.8f)+1.5f)*dt*1.35f){
       a.anomalias++;a.anterior=plano;cFirme[0]=cFirme[1]=false;return;
    }
    a.q++;a.t+=dt;
    if(a.tem)a.dist+=Vector3.Distance(plano,a.anterior);
    a.anterior=plano;a.tem=true;
    int apoiados=0;float joelhoMax=0;
    for(int i=0;i<2;i++){
       var perna=pernas[i];if(!perna.pe||!perna.ponta)continue;
       var ponto=Vector3.Lerp(perna.pe.position,perna.ponta.position,.63f);
       bool jogo=perna.peso>.9f;
       if(jogo&&!cFirme[i])a.pisadas++;
       if(jogo&&cFirme[i]){var d=ponto-cAntes[i];d.y=0;float v=d.magnitude/dt;a.esc+=v;a.plantados++;a.lista.Add(v);}
       cFirme[i]=jogo;cAntes[i]=ponto;
       if(perna.peso>.1f)apoiados++;
       if(joelhoOsso[i]&&perna.coxa){
          var d2=(joelhoOsso[i].position-perna.coxa.position).normalized;
          joelhoMax=Mathf.Max(joelhoMax,Mathf.Atan2(Vector3.Dot(d2,corpo.forward),-d2.y)*Mathf.Rad2Deg);
       }
    }
    if(apoiados==0)a.voo++;
    a.joelhos.Add(joelhoMax);
    if(pelveOsso&&peito){var eixo=(peito.position-pelveOsso.position).normalized;a.incl+=Mathf.Atan2(Vector3.Dot(eixo,corpo.forward),eixo.y)*Mathf.Rad2Deg;}
    if(gesto&&gesto[pose]!=null)a.clipe+=gesto[pose].speed;
 }
 static float Percentil(List<float> v,float p){if(v.Count==0)return 0;var c=new List<float>(v);c.Sort();return c[Mathf.Min(c.Count-1,(int)(c.Count*p))];}
 string CorridaLinha(string classe,string rotulo,string marca,float v,float natural){
    AcumCorrida a;if(!acumulado.TryGetValue(marca,out a)||a.q==0)return "CORRIDA "+classe+" "+rotulo+" "+marca+": sem quadros";
    return "CORRIDA "+classe+" "+rotulo+" "+marca+": pedido "+v.ToString("0.0")+" m/s; "+ResumoSimples(a);
 }
 static float Maximo(List<float> v){float m=-999;foreach(var x in v)m=Mathf.Max(m,x);return m;}
 // Percurso do herói em linha reta, curva e parada. Quando capturar, grava cada quadro com a câmera lateral que acompanha o rumo.
 IEnumerator CorridaRoteiro(Vector3 inicio,string classe,string rotulo,float velocidade,float natural,bool capturar,bool correr=true){
    velocidadeCorrida=velocidade;naturalCorrida=natural;provaCorrer=correr;
    ZerarHeroi(Chao(inicio));CorridaPreparar();
    float rumoCamera=0;
    provaCamera=capturar?(System.Action)(()=>{
       var alvo=jogador.position+Vector3.up*.95f;
       var lado=Quaternion.Euler(0,rumoCamera+90,0)*Vector3.forward;
       var pos=jogador.position+lado*4.6f+Vector3.up*1.25f;
       pos.y=Mathf.Max(pos.y,Altura(pos)+1.1f);
       cam.transform.position=pos;
       cam.transform.rotation=Quaternion.LookRotation(alvo-pos);
    }):null;
    yield return null;
    float t0=tempo;
    while(true){
       float t=tempo-t0;
       energia=100;
       string marca=t<CorridaPartida?"partida":t<CorridaReta?"reta":t<CorridaCurva?"curva":t<CorridaReta2?"reta2":"parada";
       provaAndar=t<CorridaReta2;
       direcaoProva=DirecaoDoPercurso(Mathf.Min(t,CorridaReta2));
       rumoCamera=Mathf.LerpAngle(rumoCamera,RumoDoPercurso(Mathf.Min(t,CorridaReta2)),.2f);
       if(capturar)yield return CapturarQuadroVideo();else yield return new WaitForEndOfFrame();
       CorridaAmostrar(marca);
       if(t>=CorridaTotal)break;
    }
    provaAndar=false;provaCorrer=false;provaCamera=null;
    foreach(string marca2 in new[]{"reta","curva","parada"})Debug.Log(CorridaLinha(classe,rotulo,marca2,velocidade,natural));
 }
 // Velocidade em linha reta, só para medir o deslize.
 IEnumerator CorridaEmLinha(Vector3 inicio,string classe,float velocidade,float natural,bool correr,System.Action<AcumCorrida> fim){
    velocidadeCorrida=velocidade;naturalCorrida=natural;provaCorrer=correr;
    ZerarHeroi(Chao(inicio));CorridaPreparar();yield return null;
    float t0=tempo;
    while(tempo-t0<2.6f){
       energia=100;provaAndar=true;direcaoProva=Vector3.forward;
       yield return new WaitForEndOfFrame();
       CorridaAmostrar(tempo-t0<.6f?"partida":"reta");
    }
    provaAndar=false;provaCorrer=false;
    AcumCorrida r;acumulado.TryGetValue("reta",out r);fim(r);
 }
 IEnumerator ProvaCorrida(){
    emProva=true;Application.runInBackground=true;Time.captureFramerate=30;
    Vector3 inicio;
    if(!AcharPista(out inicio)){Debug.LogError("sem pista plana para a corrida");Application.Quit(53);yield break;}
    bool gravar=!Flag("--sem-video");filmar=gravar;
    string raiz=RaizMovimento();
    if(gravar)LimparQuadros("corrida-");
    var natural=new Dictionary<int,float>();
    foreach(int classe in new[]{0,1}){
       string nome=Caminhos.Familias[classe];
       h=new Heroi{nome="Corrida",caminho=classe*5};h.experiencia[classe]=2000;h.Fixar();treino=false;Entrar(0,h);LimparArena();yield return null;
       // 1) trote de referência
       AcumCorrida trote=null;
       yield return CorridaEmLinha(inicio,nome,5.8f,Ritmo.NaturalCorrida,false,r=>trote=r);
       if(trote!=null)Debug.Log("VARREDURA-CORRIDA "+nome+" trote 5,8 m/s: "+ResumoSimples(trote));
       // 2) velocidade pedida, com o ritmo de hoje (clipe = velocidade ÷ 8,35)
       foreach(float v in new[]{6f,6.5f,7f,7.5f,8f,9f,10f}){
          AcumCorrida r0=null;
          yield return CorridaEmLinha(inicio,nome,v,Ritmo.NaturalCorrida,true,r=>r0=r);
          if(r0!=null)Debug.Log("VARREDURA-CORRIDA "+nome+" corrida "+v.ToString("0.0")+" m/s, ritmo de hoje: "+ResumoSimples(r0));
       }
       // 3) com o clipe no passo certo: qual "velocidade natural" zera o deslize
       float melhorNatural=Ritmo.NaturalCorrida,melhorEsc=999;
       foreach(float n in new[]{5f,5.5f,6f,6.5f,7f,7.5f,8f,8.35f}){
          AcumCorrida r1=null;
          yield return CorridaEmLinha(inicio,nome,7.5f,n,true,r=>r1=r);
          if(r1==null||r1.plantados==0)continue;
          float esc=Percentil(r1.lista,.5f);
          Debug.Log("VARREDURA-NATURAL "+nome+" 7,5 m/s, natural "+n.ToString("0.00")+": "+ResumoSimples(r1));
          if(esc<melhorEsc){melhorEsc=esc;melhorNatural=n;}
       }
       natural[classe]=melhorNatural;
       Debug.Log("NATURAL-MEDIDO "+nome+": o clipe Sprint_Loop encosta o pé no chão sem deslizar com velocidade natural "+melhorNatural.ToString("0.00")+" (hoje o jogo usa "+Ritmo.NaturalCorrida.ToString("0.00")+"); mediana de deslize mínima "+melhorEsc.ToString("0.00")+" m/s");
    }
    float naturalAjustado=(natural[0]+natural[1])/2;
    Debug.Log("NATURAL-ESCOLHIDO "+naturalAjustado.ToString("0.00"));
    // 4) as variantes, com percurso completo (reta, curva, parada) e vídeo
    foreach(int classe in new[]{0,1}){
       string nome=Caminhos.Familias[classe];
       h=new Heroi{nome="Corrida",caminho=classe*5};h.experiencia[classe]=2000;h.Fixar();treino=false;Entrar(0,h);LimparArena();yield return null;
       var variantes=new[]{
          new{id="A",rotulo="9 m/s, ritmo de hoje",v=9f,n=Ritmo.NaturalCorrida},
          new{id="B",rotulo="7,5 m/s, ritmo de hoje",v=7.5f,n=Ritmo.NaturalCorrida},
          new{id="C",rotulo="7,5 m/s, clipe ajustado",v=7.5f,n=naturalAjustado},
          new{id="D",rotulo="9 m/s, clipe ajustado",v=9f,n=naturalAjustado}};
       foreach(var vr in variantes){
          if(gravar){pastaVideo=Path.Combine(raiz,"corrida-"+nome+"-"+vr.id);Directory.CreateDirectory(pastaVideo);quadroVideo=0;}
          yield return CorridaRoteiro(inicio,nome,vr.id+" "+vr.rotulo,vr.v,vr.n,gravar);
          if(gravar)Debug.Log("CORRIDAVIDEO "+nome+" "+vr.id+" quadros "+quadroVideo+" pasta "+pastaVideo);
       }
    }
    // 5) a mesma comparação a 60 quadros por segundo: o puxão do pé (7,9 cm por quadro) é por quadro, então a 30 o deslize aparece exagerado
    Time.captureFramerate=60;
    foreach(int classe in new[]{0,1}){
       string nome=Caminhos.Familias[classe];
       h=new Heroi{nome="Corrida",caminho=classe*5};h.experiencia[classe]=2000;h.Fixar();treino=false;Entrar(0,h);LimparArena();yield return null;
       foreach(float v in new[]{9f,7.5f})
          yield return CorridaRoteiro(inicio,nome,"60 quadros/s, "+v.ToString("0.0")+" m/s, ritmo de hoje",v,Ritmo.NaturalCorrida,false);
    }
    velocidadeCorrida=Ritmo.VelocidadeCorrida;naturalCorrida=Ritmo.NaturalCorrida;Time.captureFramerate=0;
    Application.Quit();
 }
 string ResumoSimples(AcumCorrida a){
    if(a==null||a.q==0)return "sem quadros";
    return "andou "+(a.dist/a.t).ToString("0.0")+" m/s, clipe ×"+(a.clipe/a.q).ToString("0.00")+", passos/s "+(a.pisadas/a.t).ToString("0.0")
       +", deslize do pé apoiado: média "+(a.plantados>0?(a.esc/a.plantados).ToString("0.00"):"-")+" m/s, mediana "+Percentil(a.lista,.5f).ToString("0.00")+", p90 "+Percentil(a.lista,.9f).ToString("0.00")
       +"; voo "+(100f*a.voo/a.q).ToString("0")+"% dos quadros, joelho pico "+Maximo(a.joelhos).ToString("0")+"° (p90 "+Percentil(a.joelhos,.9f).ToString("0")+"°), tronco "+(a.incl/a.q).ToString("0")+"°, quadros "+a.q+(a.anomalias>0?", descartados "+a.anomalias:"");
 }
}
}
