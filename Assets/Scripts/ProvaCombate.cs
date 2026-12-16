using UnityEngine;
using System.Collections;
using System.Collections.Generic;
namespace Aurora {
// Jogador-teste em jogo: roda o ExecutarAtaque real com um herói temporário no pátio (arena plana e isolada).
// Uso: Aurora.exe --prova-combate -logFile combate.log -screen-fullscreen 0 -screen-width 1280 -screen-height 720
// Cada cenário registra espécie, golpe, instante do aviso, instante do dano e resultado. Falha com exit 50.
public partial class Jogo {
 sealed class Registro{
    public Inimigo rival;
    public float avisoEm=-1,impactoPrevisto,danoEm=-1,fimGolpe=-1;
    public int avisos,danos,danosNoPrimeiroGolpe;
    public bool linha,estavaAtivo,furia;
    public float raio,atraso,desvioY,lentoAte;
    public float impactoPrevistoMenos(float s){return impactoPrevisto-s;}
    public string ataque,aviso;
    public readonly List<float> inicios=new List<float>();
    public readonly List<bool> formas=new List<bool>();
    public readonly List<float> atrasos=new List<float>();
    public readonly List<float> raios=new List<float>();
 }
 int falhasCombate,cenariosCombate;
 void Conferir(bool ok,string cenario,string detalhe){
    cenariosCombate++;
    if(ok)Debug.Log("COMBATE OK "+cenario+" :: "+detalhe);
    else{falhasCombate++;Debug.LogError("COMBATE FALHA "+cenario+" :: "+detalhe);}
 }
 string Resumo(Registro r){
    return "aviso "+(r.avisoEm<0?"-":(r.avisoEm).ToString("0.00"))+"s impacto "+(r.impactoPrevisto<=0?"-":r.impactoPrevisto.ToString("0.00"))
       +"s dano "+(r.danoEm<0?"-":r.danoEm.ToString("0.00"))+"s danos "+r.danos+" avisos "+r.avisos+" golpe "+(r.ataque??"-")+" forma "+(r.avisos==0?"-":r.linha?"linha":"círculo");
 }
 void LimparArena(){
    foreach(var a in inimigos){if(a.marca)Destroy(a.marca.gameObject);if(a.t)Destroy(a.t.gameObject);}
    inimigos=new List<Inimigo>();CancelarVoo();pendente=-1;alvoPendente=null;
 }
 Inimigo CriarRival(Especie e,Vector3 p,float pontos=65){
    var a=new Inimigo{e=e,nivel=1,hp=pontos,max=pontos,memoria=new Rival{id=1},casa=Chao(p),t=Modelo(e.modelo,null,e.altura),proximo=tempo+.5f};
    a.t.position=Chao(p);
    var rumo=Vector3.ProjectOnPlane(jogador.position-p,Vector3.up);
    if(rumo.sqrMagnitude>.01f)a.t.forward=rumo.normalized;
    PrepararRival(a);a.alerta=tempo+9999;
    return a;
 }
 // Mesma sequência do Alt no Update: proteção de 0,26 s, impulso de 0,28 s e custo de energia.
 void EsquivarTeste(Vector3 direcao){
    pousoAte=0;impulso=direcao;esquiva=tempo+.28f;protegido=Mathf.Max(protegido,tempo+.26f);energia-=25;
 }
 void ZerarHeroi(Vector3 posicao){
    provaAndar=false;direcaoProva=Vector3.forward;jogador.position=posicao;
    vida=MaxVida;energia=100;escudo=0;protegido=0;esquiva=0;lento=0;combate=0;contra=0;defesa=0;ataqueAte=0;
    Array_Zerar(espera);
 }
 static void Array_Zerar(float[] v){for(int i=0;i<v.Length;i++)v[i]=0;}
 // Roda um cenário até o fim do primeiro golpe mais folga, ou até o tempo máximo. O roteiro comanda o herói.
 IEnumerator Cenario(Registro r,Especie e,Vector3 posRival,Vector3 posHeroi,float maximo,System.Action<Registro,float> roteiro,bool terminaNoGolpe=true,float folga=.35f,float pontosRival=65,float fracaoVida=1){
    LimparArena();ZerarHeroi(posHeroi);
    var a=CriarRival(e,posRival,pontosRival);a.hp=a.max*fracaoVida;r.rival=a;inimigos.Add(a);
    float inicio=tempo,fimEm=-1;
    while(tempo-inicio<maximo){
       roteiro?.Invoke(r,tempo-inicio);
       float antes=vida;
       yield return null;
       if(vida<antes-.01f){r.danos++;if(r.danoEm<0)r.danoEm=tempo;}
       bool ativo=a.impacto>0;
       if(ativo&&!r.estavaAtivo){
          ConferirMarca(a);
          r.avisos++;r.inicios.Add(tempo);r.formas.Add(a.golpe.linha);r.atrasos.Add(a.golpe.atraso);r.raios.Add(a.golpe.raio);
          if(r.avisos==1){r.avisoEm=tempo;r.impactoPrevisto=a.impacto;r.linha=a.golpe.linha;r.raio=a.golpe.raio;r.atraso=a.golpe.atraso;
             r.ataque=a.corpo.perfil.ataque;r.aviso=a.corpo.perfil.aviso;}
       }
       if(!ativo&&r.estavaAtivo&&r.fimGolpe<0){r.fimGolpe=tempo;r.danosNoPrimeiroGolpe=r.danos;fimEm=tempo+folga;}
       r.estavaAtivo=ativo;
       if(ativo)r.desvioY=Mathf.Max(r.desvioY,Mathf.Abs(a.t.position.y-Chao(a.t.position).y));
       if(r.lentoAte<lento)r.lentoAte=lento;
       if(vida<=0)break;
       if(terminaNoGolpe&&fimEm>=0&&tempo>=fimEm)break;
    }
    if(r.fimGolpe<0)r.danosNoPrimeiroGolpe=r.danos;
 }
 // O herói fica no lugar em que começou e só reage conforme o roteiro.
 static void Parado(Registro r,float t){}
 void Sair(Registro r,float depois){
    if(r.avisoEm>=0&&tempo>=r.avisoEm+depois){direcaoProva=Vector3.right;provaAndar=true;}
 }
 // Auditor: cada dano é conferido de forma independente da regra que o liberou.
 readonly List<string> alertas=new List<string>();
 readonly Dictionary<Inimigo,float> danoPorImpacto=new Dictionary<Inimigo,float>();
 void Alertar(string texto){if(!alertas.Contains(texto))alertas.Add(texto);}
 void AuditarDano(Inimigo a){
    string quem=a.e.nome+" ("+a.corpo.perfil.ataque+")";
    var p=jogador.position;
    if(tempo+.001f<a.impacto)Alertar(quem+": dano antes do contato");
    if(!CaminhoAberto(a.origem,p))Alertar(quem+": dano através de cobertura");
    if(tempo<protegido)Alertar(quem+": dano durante a proteção da esquiva");
    if(!Perigo.Contem(p.x,p.z,a.origem.x,a.origem.z,a.alvo.x,a.alvo.z,a.golpe.raio+.01f,a.golpe.linha))Alertar(quem+": dano fora da área de perigo");
    if(danoPorImpacto.TryGetValue(a,out var antes)&&Mathf.Abs(antes-a.impacto)<.0005f)Alertar(quem+": mais de um dano no mesmo golpe");
    danoPorImpacto[a]=a.impacto;
 }
 // O desenho no chão tem que ser a área que machuca: mesma largura e mesmo comprimento, nem maior nem menor.
 void ConferirMarca(Inimigo a){
    if(!a.marca)return;
    string quem=a.e.nome+" ("+a.corpo.perfil.ataque+")";
    float menor=float.MaxValue,maior=0;int pontos=0;
    foreach(var lr in a.marca.GetComponentsInChildren<LineRenderer>()){
       if(lr.gameObject.name!="Borda")continue;
       for(int i=0;i<lr.positionCount;i++){
          var v=lr.GetPosition(i);
          float d=Perigo.Distancia(v.x,v.z,a.origem.x,a.origem.z,a.alvo.x,a.alvo.z,a.golpe.linha);
          menor=Mathf.Min(menor,d);maior=Mathf.Max(maior,d);pontos++;
       }
    }
    float raio=a.golpe.raio;
    if(pontos==0)Alertar(quem+": aviso sem desenho de área");
    else if(Mathf.Abs(maior-raio)>.06f||(!a.golpe.linha&&Mathf.Abs(menor-raio)>.06f))
       Alertar(quem+": a área desenhada não é a área de dano (desenho "+menor.ToString("0.00")+" a "+maior.ToString("0.00")+" m, dano "+raio.ToString("0.00")+" m)");
 }
 // Todas as 24 espécies, no mesmo pátio: parada diante do golpe e saindo de lado. Só as regras de contato são exigidas.
 IEnumerator VarrerEspecies(){
    h.caminho=0;treino=true;Entrar(0,h);fase=2;
    int semAtaque=0;var linhas=new List<string>();var apertadas=new List<string>();
    foreach(var e in Especie.Lista){
       var parado=new Registro();
       yield return Cenario(parado,e,new Vector3(0,0,3),new Vector3(0,0,-5),14,Parado,true,.6f,e.Dragao?6000:65);
       var lado=new Registro();
       yield return Cenario(lado,e,new Vector3(0,0,3),new Vector3(0,0,-5),14,(x,t)=>Sair(x,.3f),true,.6f,e.Dragao?6000:65);
       if(parado.avisos==0)semAtaque++;
       else{
          // Folga de fuga correndo (5,8 m/s) com 0,3 s de reação: metros além da borda da área.
          float folga=5.8f*(parado.atraso-.3f)-parado.raio;
          if(folga<.5f)apertadas.Add(e.nome+" (aviso "+parado.atraso.ToString("0.00")+" s, raio "+parado.raio.ToString("0.0")+" m, folga "+folga.ToString("0.00")+" m)");
       }
       string resumo=e.nome+": parado "+(parado.avisos==0?"não atacou em 14 s":parado.danosNoPrimeiroGolpe>0?"foi acertado":"o golpe errou")
          +" (aviso "+(parado.avisos==0?"-":(parado.impactoPrevisto-parado.avisoEm).ToString("0.00")+"s")+", "+(parado.avisos==0?"-":parado.linha?"linha":"círculo")+" raio "+parado.raio.ToString("0.0")+"); saindo de lado "+(lado.avisos==0?"não atacou":lado.danosNoPrimeiroGolpe>0?"foi acertado":"escapou");
       linhas.Add(resumo);Debug.Log("VARREDURA "+resumo);
    }
    if(apertadas.Count>0)Debug.LogWarning("COMBATE ACHADO fuga apertada: correndo, com 0,3 s de reação, o herói sai da área com folga menor que 0,5 m em "+apertadas.Count+" espécie(s); só a esquiva resolve: "+string.Join("; ",apertadas.ToArray()));
    if(semAtaque>0)Debug.LogWarning("COMBATE ACHADO "+semAtaque+" espécie(s) não atacaram o herói parado em 14 s no pátio");
    Conferir(linhas.Count==Especie.Lista.Length,"varredura das 24 espécies","cada espécie rodou parada e de lado, "+semAtaque+" sem ataque");
 } IEnumerator ProvaCombate(){
    emProva=true;Application.runInBackground=true;Time.captureFramerate=30;
    falhasCombate=cenariosCombate=0;
    h=new Heroi{nome="Teste",caminho=0};treino=true;
    Entrar(0,h);fase=2;
    var javali=Especie.Lista[1];var corvo=Especie.Lista[5];
    var rivalPos=new Vector3(0,0,3);var heroiPos=new Vector3(0,0,-5);
    Registro r;
    // ---- Javali de Ardósia: investida em linha, aviso 1,2 s, raio 1,7 ----
    r=new Registro();yield return Cenario(r,javali,rivalPos,heroiPos,8,Parado);
    float longe=r.danoEm-r.impactoPrevisto;
    Conferir(r.avisos>=1&&r.danosNoPrimeiroGolpe==1&&r.danoEm>=r.impactoPrevisto-.001f&&r.impactoPrevisto-r.avisoEm>=1.1f&&longe<.9f,"javali parado na faixa","um dano só depois do aviso de "+(r.impactoPrevisto-r.avisoEm).ToString("0.00")+"s; atraso até o contato "+longe.ToString("0.00")+"s; "+Resumo(r));
    var perto=new Registro();yield return Cenario(perto,javali,rivalPos,new Vector3(0,0,.5f),8,Parado);
    float curto=perto.danoEm-perto.impactoPrevisto;
    Conferir(perto.danosNoPrimeiroGolpe==1&&longe>curto+.12f,"javali só acerta quando passa pelo alvo","herói perto leva o dano "+curto.ToString("0.00")+"s após o aviso, herói longe "+longe.ToString("0.00")+"s: a faixa não acerta de uma vez");
    r=new Registro();yield return Cenario(r,javali,rivalPos,heroiPos,8,(x,t)=>Sair(x,.3f));
    Conferir(r.avisos>=1&&r.danosNoPrimeiroGolpe==0&&r.fimGolpe>0,"javali: sair da faixa no aviso","sem dano; "+Resumo(r));
    float fimErro=r.fimGolpe;
    r=new Registro();yield return Cenario(r,javali,rivalPos,heroiPos,8,(x,t)=>{
       if(x.avisoEm>=0&&tempo>=x.impactoPrevistoMenos(.18f)&&esquiva<=0)EsquivarTeste(Vector3.right);});
    Conferir(r.avisos>=1&&r.danosNoPrimeiroGolpe==0,"javali: esquiva no instante do impacto","sem dano; "+Resumo(r));
    r=new Registro();yield return Cenario(r,javali,rivalPos,heroiPos,8,(x,t)=>{if(x.avisoEm>=0)protegido=Mathf.Max(protegido,x.impactoPrevisto+.5f);});
    Conferir(r.avisos>=1&&r.danosNoPrimeiroGolpe==0&&r.fimGolpe>0,"javali: proteção cobre a passagem","o herói ficou na faixa e não foi ferido; "+Resumo(r));
    // recuperação: depois do golpe a criatura espera antes do próximo aviso
    r=new Registro();yield return Cenario(r,javali,rivalPos,new Vector3(4,0,-5),11,Parado,false);
    bool temSegundo=r.inicios.Count>=2;
    float espera2=temSegundo?r.inicios[1]-r.fimGolpe:-1;
    Conferir(r.fimGolpe>0&&temSegundo&&espera2>=1.6f,"javali: recuperação depois do golpe","segundo aviso "+espera2.ToString("0.00")+"s depois do fim do primeiro golpe (mínimo 1,6); avisos "+r.avisos);
    // cobertura: a fonte entre a criatura e o herói impede o aviso e o dano
    var cober=new Vector3(5,0,13.5f);var herCober=new Vector3(5,0,4.5f);
    bool fechado=!CaminhoAberto(cober,herCober)&&Vector3.Distance(cober,herCober)<=10;
    r=new Registro();yield return Cenario(r,javali,cober,herCober,4,Parado,false);
    Conferir(fechado&&r.avisos==0&&r.danos==0,"javali: cobertura da fonte","caminho fechado "+fechado+", nenhum aviso e nenhum dano em 4 s; "+Resumo(r));
    var aberto=new Vector3(1.5f,0,13.5f);var herAberto=new Vector3(1.5f,0,4.5f);
    r=new Registro();yield return Cenario(r,javali,aberto,herAberto,8,Parado);
    Conferir(CaminhoAberto(aberto,herAberto)&&r.avisos>=1&&r.danosNoPrimeiroGolpe==1,"javali: controle sem cobertura","mesma distância sem a fonte: ataca e acerta; "+Resumo(r));
    // interrupção: tiro preciso do Arqueiro durante o aviso
    h.caminho=5;Entrar(0,h);fase=2;
    bool disparou=false;
    r=new Registro();yield return Cenario(r,javali,rivalPos,heroiPos,6,(x,t)=>{
       if(x.avisoEm>=0&&!disparou&&tempo>=x.avisoEm+.25f){disparou=true;provaAtacar=true;}
       else provaAtacar=false;},false);
    provaAtacar=false;
        float pausaInterrompido=r.inicios.Count>=2?r.inicios[1]-r.fimGolpe:99;
    Conferir(r.avisos>=1&&r.danosNoPrimeiroGolpe==0&&r.rival.hp<r.rival.max&&r.fimGolpe>0&&r.fimGolpe<r.impactoPrevisto&&pausaInterrompido>=2.5f,"javali: interrupção pelo Arqueiro","o tiro durante o aviso cancela a primeira investida (fim em "+r.fimGolpe.ToString("0.00")+"s, antes do impacto em "+r.impactoPrevisto.ToString("0.00")+"s); vida do rival "+r.rival.hp+"/"+r.rival.max+"; a criatura só tenta de novo "+pausaInterrompido.ToString("0.0")+"s depois; "+Resumo(r));
    h.caminho=0;Entrar(0,h);fase=2;
    // ---- Corvo Agoureiro: rasante em linha, aviso 0,78 s, raio 1,6 ----
    var corvoPos=new Vector3(0,0,3);
    r=new Registro();yield return Cenario(r,corvo,corvoPos,heroiPos,8,Parado);
    float reacao=r.impactoPrevisto-r.avisoEm;
    Conferir(r.avisos>=1&&r.danosNoPrimeiroGolpe==1&&r.danoEm>=r.impactoPrevisto-.001f&&reacao>=.7f,"corvo parado na faixa","um dano só depois de "+reacao.ToString("0.00")+"s de aviso; "+Resumo(r));
    r=new Registro();yield return Cenario(r,corvo,corvoPos,heroiPos,8,(x,t)=>Sair(x,.2f));
    Conferir(r.avisos>=1&&r.danosNoPrimeiroGolpe==0&&r.fimGolpe>0,"corvo: sair da faixa no aviso","sem dano; "+Resumo(r));
    r=new Registro();yield return Cenario(r,corvo,corvoPos,heroiPos,8,(x,t)=>{
       if(x.avisoEm>=0&&tempo>=x.impactoPrevistoMenos(.15f)&&esquiva<=0)EsquivarTeste(Vector3.right);});
    Conferir(r.avisos>=1&&r.danosNoPrimeiroGolpe==0,"corvo: esquiva no instante do impacto","sem dano; "+Resumo(r));
    r=new Registro();yield return Cenario(r,corvo,cober,herCober,4,Parado,false);
    Conferir(r.avisos==0&&r.danos==0,"corvo: cobertura da fonte","sem aviso e sem dano; "+Resumo(r));
    // ---- Dragões: um por vez, a 14 m do herói ----
    var dragaoPos=new Vector3(0,0,9);
    var atqs=new Dictionary<string,string>();
    foreach(int indice in new[]{16,17,18}){
       var dragao=Especie.Lista[indice];
       r=new Registro();yield return Cenario(r,dragao,dragaoPos,heroiPos,10,Parado,true,.5f,6000);
       float aviso=r.impactoPrevisto-r.avisoEm;
       Conferir(r.avisos>=1&&r.danosNoPrimeiroGolpe==1&&r.danoEm>=r.impactoPrevisto-.001f&&aviso>=.9f,dragao.nome+" parado: aviso legível","um dano só depois de "+aviso.ToString("0.00")+"s; "+Resumo(r));
       atqs[dragao.modelo]=r.ataque+"/"+(r.linha?"linha":"círculo")+"/raio "+r.raio.ToString("0.0")+"/aviso "+r.atraso.ToString("0.00");
       if(dragao.ia==Instinto.Gelo)Conferir(r.lentoAte>0,dragao.nome+": o gelo reduz a velocidade","lento até "+r.lentoAte.ToString("0.0")+"s");
       float margem=r.raio;
       var fuga=new Registro();
       yield return Cenario(fuga,dragao,dragaoPos,heroiPos,10,(x,t)=>Sair(x,.2f),true,.5f,6000);
       float distanciaPossivel=5.8f*(fuga.impactoPrevisto-fuga.avisoEm-.2f);
       Conferir(fuga.avisos>=1&&fuga.danosNoPrimeiroGolpe==0&&distanciaPossivel>margem,dragao.nome+": sair da área a tempo","sem dano; o herói percorre "+distanciaPossivel.ToString("0.0")+" m durante o aviso para uma área de raio "+margem.ToString("0.0")+" m; "+Resumo(fuga));
    }
    Conferir(new HashSet<string>(atqs.Values).Count==3,"dragões distintos no jogo","fogo, gelo e raio com forma, raio ou aviso diferentes: "+string.Join(" | ",new List<string>(atqs.Values).ToArray()));
    // fase abaixo de 50% de vida: alterna linha e círculo, com aviso legível
    var furias=new List<string>();
    foreach(int indice in new[]{16,17,18}){
       var dragao=Especie.Lista[indice];
       r=new Registro();
       yield return Cenario(r,dragao,dragaoPos,heroiPos,26,(x,t)=>{protegido=tempo+9;},false,0,6000,.45f);
       bool linhaVista=r.formas.Contains(true),circuloVisto=r.formas.Contains(false);
       float menor=9;foreach(var at in r.atrasos)menor=Mathf.Min(menor,at);
       var forma=new System.Text.StringBuilder();
       for(int k=0;k<r.formas.Count;k++)forma.Append(r.formas[k]?"L":"C").Append(r.raios[k].ToString("0.0")).Append("/").Append(r.atrasos[k].ToString("0.00")).Append(" ");
       furias.Add(forma.ToString().Trim());
       Conferir(r.rival.furia&&r.avisos>=3&&linhaVista&&circuloVisto&&menor>1,dragao.nome+": fase de fúria","avisos "+r.avisos+" com formas "+string.Join(",",r.formas.ConvertAll(l=>l?"linha":"círculo").ToArray())+" e menor aviso "+menor.ToString("0.00")+"s");
    }
    protegido=0;
    var assinaturaFuria=new HashSet<string>();
    foreach(var s in furias)assinaturaFuria.Add(s);
    Debug.Log("Fúria, sequência de golpes (forma, raio/aviso) de fogo, gelo e raio: "+string.Join(" | ",new List<string>(furias).ToArray()));
    if(assinaturaFuria.Count<3)Debug.LogWarning("COMBATE ACHADO na fúria os dragões de fogo, gelo e raio fazem exatamente os mesmos golpes (mesma forma, raio e aviso); só a cor e o efeito mudam");
    Debug.Log("Registro de gestos: "+string.Join(" ; ",new List<string>(atqs.Keys).ConvertAll(k=>k+"="+atqs[k]).ToArray()));
    yield return VarrerEspecies();
    yield return ConferirCatedralDeGelo();
    yield return CenarioRampa(javali);
    // ---- Bestiário aberto pela pausa, câmera lenta e retorno ----
    yield return ConferirBestiarioPelaPausa();
    yield return ConferirTrocaDeCaminho();
    Conferir(alertas.Count==0,"auditor de contato","nenhum dano antes do contato, através de cobertura, durante a esquiva, fora da área de perigo ou repetido no mesmo golpe, e todas as áreas desenhadas coincidem com a área de dano"+(alertas.Count==0?"":": "+string.Join(" | ",alertas.ToArray())));
    LimparArena();Time.captureFramerate=0;
    Debug.Log("Prova de combate concluída: "+cenariosCombate+" verificações, "+falhasCombate+" falhas");
    if(falhasCombate>0){Application.Quit(50);yield break;}
    Application.Quit();
 }
 // Borda e rampa: a investida acompanha o terreno inclinado do mundo aberto e ainda acerta no fim da faixa.
 IEnumerator CenarioRampa(Especie e){
    treino=false;h.caminho=0;h.Fixar();Entrar(0,h);LimparArena();
    yield return null;
    Vector3 p0=Vector3.zero,p1=Vector3.zero;float melhor=0;
    for(int anel=60;anel<=260;anel+=40)for(int g=0;g<24;g++)for(int d=0;d<8;d++){
       var centro=Chao(Quaternion.Euler(0,g*15,0)*Vector3.forward*anel);
       var direcao=Quaternion.Euler(0,d*45,0)*Vector3.forward;
       var fim=Chao(centro+direcao*9);
       float inclinacao=Mathf.Abs(fim.y-centro.y)/9;
       if(inclinacao<.1f||inclinacao>.6f||inclinacao<=melhor)continue;
       if(Margem(centro)<9||Margem(fim)<9||Ponte(centro)||Ponte(fim))continue;
       if((Livre(centro)-centro).sqrMagnitude>.01f||(Livre(fim)-fim).sqrMagnitude>.01f||!CaminhoAberto(centro,fim))continue;
       melhor=inclinacao;p0=centro;p1=fim;
    }
    if(melhor<=0){Conferir(false,"javali: rampa","nenhum trecho inclinado livre encontrado");yield break;}
    var r=new Registro();
    yield return Cenario(r,e,p0,p1,8,Parado);
    Conferir(r.avisos>=1&&r.danosNoPrimeiroGolpe==1&&r.danoEm>=r.impactoPrevisto-.001f&&r.desvioY<.35f,"javali: rampa de "+(melhor*100).ToString("0")+"%","a investida desliza sobre o terreno (maior afastamento do chão "+r.desvioY.ToString("0.00")+" m) e acerta no fim da faixa; desnível "+(p1.y-p0.y).ToString("0.0")+" m em 9 m; "+Resumo(r));
 } // Troca de caminho dentro da família: só fora de combate, sem tocar em classe, maestria nem progresso.
 IEnumerator ConferirTrocaDeCaminho(){
    treino=false;h=new Heroi{nome="Troca",caminho=0,moedas=77,xp=123};h.experiencia[0]=400;h.Fixar();
    Entrar(0,h);LimparArena();yield return null;
    var antes=JsonUtility.ToJson(h);int maestria=h.Maestria(0);
    combate=tempo+4;
    bool emCombateBloqueia=!PodeTrocar(1);
    combate=0;
    bool foraLibera=PodeTrocar(1);
    bool outraFamiliaRecusa=!PodeTrocar(6)&&!h.Escolher(6);
    bool raroExigeChefe=!PodeTrocar(3)&&!h.Escolher(3);
    bool trocou=h.Escolher(1);Vestir();Salvar();
    var copia=JsonUtility.FromJson<Heroi>(JsonUtility.ToJson(h));
    bool preservou=copia.caminho==1&&copia.classeFixa==1&&copia.experiencia[0]==400&&copia.moedas==77&&copia.xp==123&&copia.nome=="Troca"&&copia.Maestria(0)==maestria&&F==0;
    h.Escolher(0);
    bool voltou=h.caminho==0&&h.Maestria(0)==maestria;
    Conferir(emCombateBloqueia&&foraLibera,"troca de caminho: só fora de combate","em combate recusa, fora de combate libera");
    Conferir(outraFamiliaRecusa&&raroExigeChefe,"troca de caminho: só dentro da família e sem pular a prova de chefe","outra família e dificuldade 4 sem chefe são recusadas");
    Conferir(trocou&&preservou&&voltou,"troca de caminho: preserva classe, maestria e progresso","caminho 1 gravado e relido, classe fixa "+copia.classeFixa+", maestria "+maestria+" mantida, voltar ao caminho 0 também");
 } IEnumerator ConferirBestiarioPelaPausa(){
    // Entra no mundo (fora do pátio), abre a pausa e o bestiário como os botões fazem.
    treino=false;h.caminho=0;h.Fixar();Entrar(0,h);
    LimparArena();
    yield return null;
    Menu(Tela.Pausa);yield return null;
    var posicao=jogador.position;var antes=JsonUtility.ToJson(h);
    var posCamera=cam.transform.position;var rotCamera=cam.transform.rotation;var campo=cam.fieldOfView;
    int cameras=Camera.allCamerasCount;
    AbrirBestiario();
    yield return null;yield return null;
    int filhos=estudio.childCount;
    bool abriu=tela==Tela.Bestiario&&exemplar!=null&&origemLivro==Tela.Pausa&&!jogador.gameObject.activeSelf;
    for(int i=0;i<3;i++){VerEspecie(pagina+1);yield return null;}
    yield return null;
    int modelos=0;foreach(Transform t in estudio)if(t.name==exemplar.e.modelo)modelos++;
    bool semDuplicar=modelos==1&&estudio.childCount==filhos&&Camera.allCamerasCount==cameras;
    // câmera lenta: o mesmo número de quadros avança metade do tempo
    acaoPagina=2;lentoLivro=false;tempoPagina=0;rodadaPagina=0;ExibirExemplar(0);
    float t0=tempoPagina,real=0;for(int i=0;i<6;i++){yield return null;real+=Time.unscaledDeltaTime;}float normal=(tempoPagina-t0)/Mathf.Max(.0001f,real);
    lentoLivro=true;acaoPagina=2;tempoPagina=0;rodadaPagina=0;ExibirExemplar(0);
    t0=tempoPagina;real=0;for(int i=0;i<6;i++){yield return null;real+=Time.unscaledDeltaTime;}float lento2=(tempoPagina-t0)/Mathf.Max(.0001f,real);
    bool devagar=Mathf.Abs(normal-1)<.1f&&Mathf.Abs(lento2-.5f)<.06f;
    // girar com o botão direito não é simulável aqui; o giro é só do modelo (giroPagina), nunca do herói
    var giroAntes=jogador.rotation;giroPagina+=90;yield return null;
    bool giroSoDoModelo=jogador.rotation==giroAntes;
    FecharBestiario();yield return null;yield return null;
    bool voltou=tela==Tela.Pausa&&exemplar==null&&jogador.gameObject.activeSelf&&jogador.position==posicao&&JsonUtility.ToJson(h)==antes
       &&(cam.transform.position-posCamera).sqrMagnitude<.0001f&&Quaternion.Angle(cam.transform.rotation,rotCamera)<.01f&&Mathf.Abs(cam.fieldOfView-campo)<.01f;
    int sobrou=0;foreach(var pele in estudio.GetComponentsInChildren<SkinnedMeshRenderer>(true))sobrou++;
    Conferir(abriu,"bestiário pela pausa: abre","tela "+tela+", origem "+origemLivro);
    Conferir(semDuplicar,"bestiário: sem modelo nem câmera duplicados","modelos "+modelos+", filhos "+estudio.childCount+"/"+filhos+", câmeras "+Camera.allCamerasCount+"/"+cameras);
    Conferir(devagar,"bestiário: câmera lenta","avanço da prévia por segundo real: normal "+normal.ToString("0.00")+"x, lenta "+lento2.ToString("0.00")+"x");
    Conferir(giroSoDoModelo,"bestiário: o giro não move o herói","rotação do herói inalterada");
    Conferir(voltou&&sobrou==0,"bestiário: volta à pausa sem alterar nada","tela "+tela+", herói e câmera idênticos, save inalterado, sobras "+sobrou);
    Menu(Tela.Inicio);
 }
}
}
