using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;
namespace Aurora {
// Medição do encaixe do herói no pipeline real, depois do LateUpdate: arma ou arco contra o chão, pé plantado,
// cadência da corrida, torção do pulso, arco dentro do tronco, estalo do arco ao largar a mira, tamanho na tela.
// Uso: Aurora.exe --prova-heroi -logFile heroi.log -screen-fullscreen 0 -screen-width 1280 -screen-height 720
public partial class Jogo {
 bool provaCorrer,provaMirar;
 bool MouseDireito{get{return Input.GetMouseButton(1)||provaMirar;}}
 sealed class MedidaHeroi{
    public string fase;public int quadros;
    public float folgaMin=99,velocidadeSoma;public int abaixo;
    public float pesoSoma;public int plantados;public float escorregaSoma;public readonly List<float> escorrega=new List<float>();
    public int[] pisadas=new int[2];public float tempo;
    public float torcaoMin=999,torcaoMax=-999;
    public float arcoNoTroncoMin=99;public float estaloMax,estaloSolta,saltoPeito,saltoPeitoFora;
    public float alturaNaTela;public int telaN;
 }
 static float Torcao(Transform antebraco,Transform mao){
    var eixo=antebraco.InverseTransformDirection((mao.position-antebraco.position).normalized);
    var q=Quaternion.Inverse(antebraco.rotation)*mao.rotation;
    var v=new Vector3(q.x,q.y,q.z);var proj=Vector3.Project(v,eixo);
    float graus=2*Mathf.Atan2(Mathf.Sign(Vector3.Dot(proj,eixo))*proj.magnitude,q.w)*Mathf.Rad2Deg;
    return Mathf.DeltaAngle(0,graus);
 }
 static void PontosDoItem(Transform item,List<Vector3> pontos){
    pontos.Clear();
    foreach(var mf in item.GetComponentsInChildren<MeshFilter>()){
       var m=mf.sharedMesh;if(!m)continue;
       if(m.isReadable){
          var vs=m.vertices;int passoV=Mathf.Max(1,vs.Length/900);
          for(int i=0;i<vs.Length;i+=passoV)pontos.Add(mf.transform.TransformPoint(vs[i]));
          continue;
       }
       var b=m.bounds;
       for(int i=0;i<8;i++)pontos.Add(mf.transform.TransformPoint(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1))));
    }
    foreach(var sk in item.GetComponentsInChildren<SkinnedMeshRenderer>()){
       var m=new Mesh();sk.BakeMesh(m,true);var v=m.vertices;int passo=Mathf.Max(1,v.Length/700);
       for(int i=0;i<v.Length;i+=passo)pontos.Add(sk.transform.TransformPoint(v[i]));
       Object.Destroy(m);
    }
 }
 bool fotosHeroi,detalheHeroi;
 IEnumerator FaseHeroi(MedidaHeroi m,float segundos,System.Action<float> comando,float aquecimento=.5f,bool soltarMira=false,float[] fotosEm=null){
    var tiradas=new bool[fotosEm==null?0:fotosEm.Length];
    var ossos=corpo.GetComponentsInChildren<Transform>();
    Transform Osso(string n){foreach(var t in ossos)if(t.name==n)return t;return null;}
    Transform item=F==1?arco:null;
    if(F==0)foreach(var t in ossos)if(t.name=="espada_aprendiz")item=t;
    var antebracoD=Osso("lowerarm_r");var maoD=Osso("hand_r");var antebracoE=Osso("lowerarm_l");var maoE=Osso("hand_l");
    var pelve=Osso("pelvis");var peitoOsso=Osso("spine_03");
    var pontos=new List<Vector3>();
    bool[] firme=new bool[2];Vector3[] antes=new Vector3[2];
    Vector3 arcoAntes=Vector3.zero,peitoAntes=Vector3.zero;bool temArcoAntes=false;
    float t0=tempo;m.tempo=0;
    while(tempo-t0<segundos){
       comando?.Invoke(tempo-t0);
       yield return new WaitForEndOfFrame();
       for(int k=0;k<tiradas.Length;k++)if(!tiradas[k]&&tempo-t0>=fotosEm[k]){
          tiradas[k]=true;
          if(fotosHeroi)yield return Foto("quadroHeroi"+F+"-"+m.fase.Replace(" ","_")+"-"+k);
       }
       bool medir=tempo-t0>aquecimento;
       if(!medir)continue;
       m.quadros++;m.tempo+=Time.deltaTime;
       // arma ou arco contra o chão
       float dMenor=99,dTronco=99,dSalto=0,dSaltoPeito=0;Vector3 dNoPeito=Vector3.zero;
       if(item){
          PontosDoItem(item,pontos);
          float menor=99;foreach(var p in pontos)menor=Mathf.Min(menor,p.y-Chao(p).y);dMenor=menor;
          if(pontos.Count>0){m.folgaMin=Mathf.Min(m.folgaMin,menor);if(menor<-.03f)m.abaixo++;}
          if(F==1&&pelve&&peitoOsso&&pontos.Count>0){
             var a=pelve.position;var b=peitoOsso.position+(peitoOsso.position-pelve.position)*.6f;
             float perto=99;
             foreach(var p in pontos){
                var ab=b-a;float u=Mathf.Clamp01(Vector3.Dot(p-a,ab)/Mathf.Max(.0001f,ab.sqrMagnitude));
                perto=Mathf.Min(perto,Vector3.Distance(p,a+ab*u));
             }
             m.arcoNoTroncoMin=Mathf.Min(m.arcoNoTroncoMin,perto);dTronco=perto;
          }
          // estalo: deslocamento do arco em relação ao herói de um quadro para o outro
          var meioArco=item.position+item.up*.71f;
          var noPeito=peitoOsso?Quaternion.Inverse(peitoOsso.rotation)*(meioArco-peitoOsso.position):Vector3.zero;// em metros: a escala do osso é diferente de 1
          if(F==1&&temArcoAntes&&m.fase=="esquiva"){dSaltoPeito=Vector3.Distance(noPeito,peitoAntes);if(pose=="Roll")m.saltoPeito=Mathf.Max(m.saltoPeito,dSaltoPeito);else m.saltoPeitoFora=Mathf.Max(m.saltoPeitoFora,dSaltoPeito);}
          peitoAntes=noPeito;dNoPeito=noPeito;
          var local=jogador.InverseTransformPoint(item.position);
          if(temArcoAntes&&F==1&&pose!="Roll"){
             float salto=Vector3.Distance(local,arcoAntes);dSalto=salto;
             if(provaMirar)m.estaloMax=Mathf.Max(m.estaloMax,salto);else if(tempo-t0>1.7f)m.estaloSolta=Mathf.Max(m.estaloSolta,salto);
          }
          arcoAntes=local;temArcoAntes=true;
       }
       if(detalheHeroi&&item&&m.fase=="esquiva")Debug.Log("ESQUIVA-QUADRO "+F+" t="+(tempo-t0).ToString("0.000")+" pose="+pose+" costas="+pesoCostas.ToString("0.00")+" menorAlt="+dMenor.ToString("0.00")+" tronco="+dTronco.ToString("0.00")+" salto="+dSalto.ToString("0.00")+" saltoPeito="+dSaltoPeito.ToString("0.00")+" noPeito="+dNoPeito.ToString("F2")+" peitoAlt="+(peitoOsso.position.y-Chao(peitoOsso.position).y).ToString("0.00")+" peitoUpY="+peitoOsso.up.y.ToString("0.00"));
       // torção do pulso
       if(antebracoD&&maoD){float g=Torcao(antebracoD,maoD);m.torcaoMin=Mathf.Min(m.torcaoMin,g);m.torcaoMax=Mathf.Max(m.torcaoMax,g);}
       // pé plantado: velocidade horizontal em relação ao mundo enquanto o jogo considera o pé apoiado
       for(int i=0;i<2;i++){
          var perna=pernas[i];if(!perna.pe||!perna.ponta)continue;
          bool agora=perna.peso>.9f;
          if(agora&&!firme[i])m.pisadas[i]++;
          var contatoPe=Vector3.Lerp(perna.pe.position,perna.ponta.position,.63f);
          if(agora&&firme[i]&&pose!="Roll"){
             var d=contatoPe-antes[i];d.y=0;
             float v=d.magnitude/Mathf.Max(.0001f,Time.deltaTime);
             m.escorregaSoma+=v;m.plantados++;m.escorrega.Add(v);
          }
          firme[i]=agora;antes[i]=contatoPe;
       }
       // tamanho do herói na tela
       var pe=cam.WorldToViewportPoint(jogador.position);var cabeca=cam.WorldToViewportPoint(jogador.position+Vector3.up*1.85f);
       if(pe.z>0){m.alturaNaTela+=Mathf.Abs(cabeca.y-pe.y);m.telaN++;}
       if(soltarMira&&provaMirar&&tempo-t0>segundos-.1f)provaMirar=false;
    }
 }
 string Linha(string classe,MedidaHeroi m,float velocidade){
    var s=new StringBuilder();
    s.Append("HEROI ").Append(classe).Append(" ").Append(m.fase).Append(": ");
    if(m.folgaMin<90)s.Append("ponta mais baixa ").Append(m.folgaMin.ToString("0.00")).Append(" m do chão (").Append(m.abaixo).Append("/").Append(m.quadros).Append(" quadros abaixo); ");
    if(velocidade>0&&m.tempo>0){
       float cad=(m.pisadas[0]+m.pisadas[1])/m.tempo;
       s.Append("velocidade ").Append(velocidade.ToString("0.0")).Append(" m/s, ").Append(cad.ToString("0.0")).Append(" passos/s, passada ").Append(cad>0?(velocidade/cad).ToString("0.00"):"-").Append(" m; ");
    }
    if(m.plantados>0){
       m.escorrega.Sort();float p90=m.escorrega[Mathf.Min(m.escorrega.Count-1,(int)(m.escorrega.Count*.9f))];
       s.Append("pé plantado desliza ").Append((m.escorregaSoma/m.plantados).ToString("0.00")).Append(" m/s em média (p90 ").Append(p90.ToString("0.00")).Append("); ");
    }
    if(m.torcaoMax>-900)s.Append("pulso ").Append(m.torcaoMin.ToString("0")).Append("° a ").Append(m.torcaoMax.ToString("0")).Append("°; ");
    if(m.arcoNoTroncoMin<90)s.Append("arco a ").Append(m.arcoNoTroncoMin.ToString("0.00")).Append(" m do eixo do tronco; ");
    if(F==1&&m.estaloMax>0)s.Append("maior salto do arco em um quadro ").Append(m.estaloMax.ToString("0.00")).Append(" m; ");
    if(F==1&&m.estaloSolta>0)s.Append("salto do arco ao largar a mira ").Append(m.estaloSolta.ToString("0.00")).Append(" m; ");
    if(F==1&&m.saltoPeito>0)s.Append("maior salto do arco em um quadro, medido no peito, ").Append(m.saltoPeito.ToString("0.00")).Append(" m durante a rolagem e ").Append(m.saltoPeitoFora.ToString("0.00")).Append(" m fora dela; ");
    if(m.telaN>0)s.Append("herói ocupa ").Append((100*m.alturaNaTela/m.telaN).ToString("0")).Append("% da altura da tela");
    return s.ToString();
 }
 // Limites da regressão. A corrida (deslize do pé) e a câmera são só medidas, sem limite: dependem de decisão de design.
 void Verificar(string classe,MedidaHeroi m){
    string id="herói "+classe+": "+m.fase;
    if(m.folgaMin<90){
       float limite=-.03f;
       Conferir(m.folgaMin>=limite,id+": a arma não atravessa o chão","ponta mais baixa a "+m.folgaMin.ToString("0.00")+" m do chão, limite "+limite.ToString("0.00")+" m");
    }
    if(classe=="Guerreiro"&&m.torcaoMax>-900)Conferir(m.torcaoMin>=-92&&m.torcaoMax<=92,id+": pulso dentro de 90°","pulso de "+m.torcaoMin.ToString("0")+"° a "+m.torcaoMax.ToString("0")+"°");
    if(classe=="Arqueiro"&&m.fase=="mira e largar"&&!fotosHeroi)Conferir(m.estaloSolta<=.2f,id+": sem estalo ao largar a mira","maior salto do arco em um quadro "+m.estaloSolta.ToString("0.00")+" m");
    if(classe=="Arqueiro"&&m.arcoNoTroncoMin<90)Conferir(m.arcoNoTroncoMin>=(m.fase=="esquiva"?.1f:.15f),id+": arco fora do tronco","menor distância ao eixo do tronco "+m.arcoNoTroncoMin.ToString("0.00")+" m, limite "+(m.fase=="esquiva"?"0,10":"0,15")+" m (meia profundidade do tronco, de costas, cerca de 0,10 m)");
    if(classe=="Arqueiro"&&m.fase=="esquiva"){
       Conferir(m.saltoPeitoFora<=.3f,id+": o arco não salta ao voltar para a mão","maior deslocamento do arco em um quadro (30 por segundo), no sistema do peito, com o herói de pé: "+m.saltoPeitoFora.ToString("0.00")+" m, limite 0,30 m (antes, medido no corpo: 0,32 m)");
       Conferir(m.saltoPeito<=.45f,id+": o arco acompanha o corpo dentro da rolagem","maior deslocamento em um quadro durante a rolagem: "+m.saltoPeito.ToString("0.00")+" m, limite 0,45 m (o tronco gira meia volta em 2 quadros)");
    }
 }
 IEnumerator ProvaHeroi(){    emProva=true;Application.runInBackground=true;Time.captureFramerate=30;
    falhasCombate=cenariosCombate=0;
    fotosHeroi=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--fotos")>=0;
    detalheHeroi=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--detalhe")>=0;
    if(fotosHeroi){filmar=true;quadroFilme=32;}
    foreach(int classe in new[]{0,1}){
       string nome=Caminhos.Familias[classe];
       h=new Heroi{nome="Medida",caminho=classe*5};h.experiencia[classe]=2000;h.Fixar();treino=false;
       Random.InitState(100+classe);Entrar(0,h);LimparArena();yield return null;
       var rival=CriarRival(Especie.Lista[2],new Vector3(-13,0,.4f),6000);rival.parado=float.MaxValue;inimigos.Add(rival);
       // repouso
       ZerarHeroi(new Vector3(-15,0,-2));var rep=new MedidaHeroi{fase="repouso"};
       yield return FaseHeroi(rep,1.6f,null,.4f,false,new[]{1.2f});Debug.Log(Linha(nome,rep,0));Verificar(nome,rep);
       // trote e corrida em linha reta
       foreach(bool corrida in new[]{false,true}){
          ZerarHeroi(new Vector3(-15,0,-2));provaCorrer=corrida;
          var m=new MedidaHeroi{fase=corrida?"corrida":"trote"};
          float v0=jogador.position.x;
          yield return FaseHeroi(m,corrida?3.2f:4.0f,t=>{provaAndar=true;direcaoProva=Vector3.right;energia=100;},.8f,false,new[]{2.0f});
          float velocidade=(jogador.position.x-v0)/(corrida?3.2f:4.0f);
          Debug.Log(Linha(nome,m,velocidade));Verificar(nome,m);provaCorrer=false;provaAndar=false;
       }
       // ataques em sequência
       ZerarHeroi(new Vector3(-13,0,-2.4f));
       var ata=new MedidaHeroi{fase="ataque"};
       yield return FaseHeroi(ata,4.5f,t=>{provaAtacar=true;protegido=tempo+9;energia=100;},.2f,false,new[]{1.0f,1.12f,1.24f,1.36f,1.48f,1.6f});
       provaAtacar=false;Debug.Log(Linha(nome,ata,0));Verificar(nome,ata);
       // esquivas
       ZerarHeroi(new Vector3(-15,0,-2));
       var esq=new MedidaHeroi{fase="esquiva"};
       float proxima=0;
       yield return FaseHeroi(esq,3.2f,t=>{if(t>=proxima&&tempo>=esquiva){proxima=t+.9f;EsquivarTeste(Vector3.right);energia=100;}},.1f,false,new[]{.08f,.16f,.24f,.32f,.5f});
       Debug.Log(Linha(nome,esq,0));Verificar(nome,esq);
       // mira (Arqueiro) ou defesa (Guerreiro), e soltar
       ZerarHeroi(new Vector3(-15,0,-2));
       var mira=new MedidaHeroi{fase=classe==1?"mira e largar":"defesa e largar"};
       yield return FaseHeroi(mira,2.6f,t=>{provaMirar=t<1.8f;energia=100;},.6f,false,new[]{1.5f,1.85f,1.95f,2.05f,2.15f,2.4f});
       Debug.Log(Linha(nome,mira,0));Verificar(nome,mira);
       provaMirar=false;
    }
    Time.captureFramerate=0;LimparArena();
    Debug.Log("Prova do herói concluída: "+cenariosCombate+" verificações, "+falhasCombate+" falhas");
    if(falhasCombate>0){Application.Quit(51);yield break;}
    Application.Quit();
 }
}
}
