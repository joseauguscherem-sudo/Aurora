using UnityEngine;
using System.Collections;
using System.IO;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 bool emProva;
 string pastaProva;
 void TestarSlots(){
    emProva=true;pastaProva=Path.Combine(Application.temporaryCachePath,"TesteSlots-aurora-v1");Directory.CreateDirectory(pastaProva);
    try{
       if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--save-a")>=0){
          slot=1;h=new Heroi{nome="Primeiro",moedas=314,rosto=2,cabelo=3,tez=1,cor=4,modelo=1};h.Fixar();h.Explorar(23);h.Coletar(3,0);Salvar();
          File.Copy(Arquivo(1),Path.Combine(pastaProva,"referencia"),true);
       }else{
          var a=Ler(1);
          if(a==null||!a.Coletou(3,0)||a.rosto!=2||a.cabelo!=3||a.tez!=1||a.cor!=4||a.modelo!=1||a.moedas!=314||!a.Visitou(23)||a.Explorar(23)||a.classeFixa!=1||a.Escolher(5))throw new System.Exception("Classe mudou");
          slot=2;h=new Heroi{nome="Segundo",caminho=5};h.Fixar();Salvar();
          if(Ler(2).rosto!=0||Ler(2).cabelo!=0||Ler(2).tesouros!=0||Ler(2).Descobertos!=0||Ler(2).classeFixa!=2||File.ReadAllText(Arquivo(1))!=File.ReadAllText(Path.Combine(pastaProva,"referencia")))throw new System.Exception("Save mudou");
          string segundo=File.ReadAllText(Arquivo(2));
          slot=3;h=new Heroi{nome="Terceiro",caminho=15,moedas=99};h.experiencia[3]=500000;h.Fixar();
          // Mesma família é livre, outra família é recusada e a dificuldade 4 exige chefe.
          if(h.Escolher(18)||h.Escolher(5)||!h.Escolher(16))throw new System.Exception("Troca de caminho");
          Salvar();
          var terceiro=Ler(3);
          if(terceiro==null||terceiro.nome!="Terceiro"||terceiro.caminho!=16||terceiro.classeFixa!=4||terceiro.experiencia[3]!=500000||terceiro.moedas!=99||terceiro.Maestria(3)!=80)throw new System.Exception("Terceiro slot");
          h.Escolher(15);Salvar();
          terceiro=Ler(3);
          if(terceiro.caminho!=15||terceiro.classeFixa!=4||terceiro.experiencia[3]!=500000||terceiro.Maestria(3)!=80)throw new System.Exception("Troca preservou a maestria");
          if(File.ReadAllText(Arquivo(1))!=File.ReadAllText(Path.Combine(pastaProva,"referencia"))||File.ReadAllText(Arquivo(2))!=segundo||Ler(1).classeFixa!=1||Ler(2).classeFixa!=2)throw new System.Exception("Isolamento com três slots");
          Debug.Log("SAVE OK: classe fixa e isolamento verificados");
          Debug.Log("SAVE OK: três slots, troca de caminho dentro da família e isolamento verificados");
       }
       Application.Quit(0);
    }catch(System.Exception e){Debug.LogError(e);Application.Quit(10);}
 }
 bool filmar;
 int quadroFilme;
 bool provaDistancia;
 IEnumerator ConferirContato(){
    Time.captureFramerate=30;
    var rumo=Quaternion.Euler(0,22.5f,0)*Vector3.forward;
    var lateral=fonte-Vector3.right*2.55f;
    for(int k=0;k<12;k++)lateral=Livre(lateral+Vector3.right*.36f);
    Vector3 alvoCamera=rumo*15+Vector3.up*1.4f;
    Vector3 cameraTeste=LimitarCamera(alvoCamera,alvoCamera+rumo*8);
    if((lateral-fonte).magnitude<2.44f||lateral.x>=fonte.x||(cameraTeste-alvoCamera).magnitude>2.1f){
       Debug.LogError("Falha de colisão na vila");Application.Quit(39);yield break;
    }
    Debug.Log("Colisão da fonte e câmera diante da casa validadas");
    var inimigo=inimigos[0];
    inimigo.t.position=jogador.position-Vector3.forward;
    if(MaisProximo(jogador.position,4,true)!=null||CaminhoAberto(rumo*13,rumo*28)||!CaminhoAberto(Vector3.zero,Vector3.forward*30)){
       Debug.LogError("Falha de mira ou parede");Application.Quit(30);yield break;
    }
    inimigo.t.position=jogador.position+Vector3.forward*3;
    provaAtacar=true;yield return null;provaAtacar=false;
    inimigo.t.position+=Vector3.forward*2;
    while(pendente>=0)yield return null;
    if(inimigo.hp!=65){Debug.LogError("Contato fora de alcance");Application.Quit(31);yield break;}
    Debug.Log("Costas, parede e saída do alcance validadas");
    for(int i=0;i<2;i++){
       h.Escolher((i+1)*5);Entrar(0,h);inimigo=inimigos[0];
       inimigo.t.position=jogador.position+Vector3.forward*10;
       provaDistancia=true;
       provaAtacar=true;yield return null;provaAtacar=false;
       float limite=tempo+1.6f;
       while(!emVoo&&tempo<limite)yield return null;
       if(!emVoo||inimigo.hp!=65||!projetil){
          Debug.LogError("Dano antes do voo");Application.Quit(32);yield break;
       }
       if(i==0)inimigo.t.position+=Vector3.right*3;
       while(emVoo&&tempo<limite){
          if(filmar&&i==1&&tempo>inicioVoo+(fimVoo-inicioVoo)*.48f&&!capturouVoo){
             capturouVoo=true;yield return Foto("quadroDisparo");
          }else yield return null;
       }
       if(emVoo||pendente>=0||projetil||(i==0?inimigo.hp!=65:inimigo.hp>=65)){
          Debug.LogError("Falha na chegada do disparo "+i);Application.Quit(33);yield break;
       }
       if(filmar&&i==1){yield return null;yield return null;yield return Foto("quadroImpacto");}
       provaDistancia=false;
    }
    if(ultimoDano<=0||alvoEmMira!=inimigos[0]){
       Debug.LogError("Falha no destaque do alvo");Application.Quit(36);yield break;
    }
    Debug.Log("Disparo desviado e impacto após voo validados");
    h.Escolher(0);Entrar(0,h);Time.captureFramerate=0;
 }
 bool capturouVoo;
 IEnumerator ConferirPassos(){
    Time.captureFramerate=30;
    provaAndar=true;direcaoProva=Vector3.right;
    for(int i=0;i<24;i++)yield return null;
    if(Vector3.Dot(corpo.forward,Vector3.right)<.94f||contatosPe<1||!pernas[0].ponta||!pernas[1].ponta){
       Debug.LogError("Falha no passo lateral "+contatosPe+" "+pose+" "+corpo.forward);
       Application.Quit(28);yield break;
    }
    if(filmar)yield return Foto("quadroLateral");
    combate=tempo+2;direcaoProva=Vector3.back;
    for(int i=0;i<15;i++)yield return null;
    if(gesto[pose].speed>=0||Vector3.Dot(corpo.forward,Vector3.forward)<.92f){
       Debug.LogError("Recuo fora da guarda");Application.Quit(29);yield break;
    }
    if(filmar)yield return Foto("quadroRecuo");
    Debug.Log("Passo lateral e recuo validados, apoios "+contatosPe);
    provaAndar=false;direcaoProva=Vector3.forward;
    if(!TentarSaltar()||TentarSaltar()){Debug.LogError("Falha no impulso");Application.Quit(34);yield break;}
    float topo=0;
    for(int i=0;i<30;i++){
       yield return null;
       topo=Mathf.Max(topo,jogador.position.y);
       if(filmar&&(i==3||i==10||i==15||i==21))yield return Foto("quadroSalto"+i);
    }
    if(salto.Ativo||topo<1||Mathf.Abs(jogador.position.y)>.01f||!gesto["Jump_Land"].clip){
       Debug.LogError("Pouso inválido");Application.Quit(35);yield break;
    }
    Debug.Log("Salto validado, altura "+topo);
    Time.captureFramerate=0;
    Entrar(0,h);
 }
 IEnumerator Ensaio(){
    // Animação isolada de partículas e adversários, com a mesma malha do pátio.
    filmar=true;Time.captureFramerate=24;editar=detalhe=false;aproxima=0;
    for(int j=0;j<3;j++){
       h.caminho=j==2?10:0;h.rosto=j==2?2:3;h.cor=F;
       anguloPrevia=new[]{-18,72,157}[j];Vestir();
       string clipe=j==0?"Sword_Regular_A":"Jog_Fwd_Loop";
       passada=j==0?0:.8f;
       float ritmo=j==0?1.4f:j==1?1.23f:.62f;
       Gesto(clipe,true,ritmo,true);
       int frames=Mathf.CeilToInt(gesto[clipe].length*24/ritmo);
       for(int i=0;i<=frames+1;i++){
          if(i%4==0||i==frames+1)yield return Foto("quadroP"+j+"-"+i);
          else yield return null;
       }
    }
    filmar=false;Time.captureFramerate=0;anguloPrevia=0;h.cor=0;
 }
 Vector3 direcaoProva=Vector3.forward;
 bool provaAndar,provaAtacar,provaSuprema;
 IEnumerator Foto(string nome){
    int quadros=nome.StartsWith("quadro")?0:nome=="corte"||nome.StartsWith("suprema")?1:nome.StartsWith("visual")?5:12;
    for(int i=0;i<quadros;i++)yield return null;
    yield return new WaitForEndOfFrame();
    var img=ScreenCapture.CaptureScreenshotAsTexture();
    if(!img){
       var rt=RenderTexture.GetTemporary(1280,720,24);
       var anterior=RenderTexture.active;
       cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
       img=new Texture2D(1280,720,TextureFormat.RGB24,false);
       img.ReadPixels(new Rect(0,0,1280,720),0,0);img.Apply();
       cam.targetTexture=null;RenderTexture.active=anterior;RenderTexture.ReleaseTemporary(rt);
    }
    File.WriteAllBytes(Path.Combine(Application.temporaryCachePath,"Aurora-"+nome+".png"),img.EncodeToPNG());
    Destroy(img);
 }
 // Frente, lado e por baixo (sem a plataforma) das espécies com defeitos de modelo ou clipes de maior risco.
 IEnumerator FotografarVistas(){
    AbrirBestiario();Time.captureFramerate=30;
    var chao=new List<Renderer>();
    foreach(var rd in estudio.GetComponentsInChildren<Renderer>(true))if(rd.gameObject.name=="Cylinder")chao.Add(rd);
    var vistas=new[]{new[]{180f,0},new[]{90f,0},new[]{216f,35}};
    foreach(int i in new[]{0,1,4,5,6,9,12,13,16}){
       VerEspecie(i);
       for(int v=0;v<3;v++){
          giroPagina=vistas[v][0];elevacaoProva=vistas[v][1];
          foreach(var rd in chao)rd.enabled=elevacaoProva==0;
          for(int k=0;k<8;k++)yield return null;
          yield return Foto("quadroVista"+i+"-"+v);
       }
    }
    elevacaoProva=0;foreach(var rd in chao)rd.enabled=true;
    FecharBestiario();Time.captureFramerate=0;
 }
 // Dragão de Gelo no bestiário: frente, perfil e três-quartos, em repouso, preparando o golpe, no contato e caído.
 IEnumerator FotografarGelo(){
    AbrirBestiario();Time.captureFramerate=30;
    VerEspecie(17);
    var vistas=new[]{180f,90f,135f};var nomes=new[]{"frente","perfil","tresquartos"};
    for(int v=0;v<3;v++){
       foreach(int gesto in new[]{0,1,2,3}){
          acaoPagina=gesto;tempoPagina=0;rodadaPagina=0;giroPagina=vistas[v];ExibirExemplar(0);
          if(gesto==2){tempoPagina=exemplar.golpe.atraso*.62f;ExibirExemplar(0);}
          if(gesto==3){tempoPagina=1.45f;ExibirExemplar(0);}
          if(gesto==1)for(int k=0;k<14;k++)yield return null;
          for(int k=0;k<8;k++)yield return null;
          yield return Foto("quadroGelo-"+nomes[v]+"-"+new[]{"repouso","movimento","ataque","queda"}[gesto]);
       }
    }
    FecharBestiario();Time.captureFramerate=0;
 }
 int quadrosFora;
 IEnumerator ConferirCatalogo(bool fotos){
    var antes=jogador.position;quadrosFora=0;
    AbrirBestiario();Time.captureFramerate=30;
    if(fotos)for(int k=0;k<18;k++)yield return null;
    for(int i=0;i<Especie.Lista.Length;i++){
       if(i>0)VerEspecie(i);
       var a=exemplar;
       for(int j=0;j<2;j++){
          var perfil=GestosDaEspecie.Escolher(a.e,j==0,j);
          if(!a.corpo.Completo(perfil)){
             Debug.LogError("Repertório incompleto "+a.e.modelo+" "+string.Join(",",a.corpo.clipes.Keys));
             Application.Quit(41);yield break;
          }
       }
       yield return null;
       string fora=ConferirQuadroLivro(a);
       if(fora!=null){Debug.LogError("ENQUADRE "+a.e.modelo+": "+fora);quadrosFora++;}
       else Debug.Log("ENQUADRE OK "+a.e.modelo);
       if(fotos){
          yield return Foto("quadroEspecie"+i);
          if(i==0||i==1||i==2||i==5||i==16){
             acaoPagina=2;tempoPagina=0;ExibirExemplar(0);
             giroPagina=270;
             for(int j=0;j<3;j++){
                tempoPagina=a.golpe.atraso*(.3f+.35f*j);ExibirExemplar(0);
                for(int k=0;k<4;k++)yield return null;
                yield return Foto("quadroAtaque"+i+"-"+j);
             }
             acaoPagina=3;tempoPagina=1.46f;ExibirExemplar(0);
             for(int k=0;k<6;k++)yield return null;
             yield return Foto("quadroQueda"+i);acaoPagina=0;
          }
       }
    }
    FecharBestiario();Time.captureFramerate=0;
    if(tela!=Tela.Inicio||jogador.position!=antes||exemplar!=null){Debug.LogError("Saída do bestiário");Application.Quit(42);yield break;}
    if(quadrosFora>0){Debug.LogError("Bestiário com "+quadrosFora+" espécie(s) fora do quadro");Application.Quit(43);yield break;}
    Debug.Log("Bestiário validado para "+Especie.Lista.Length+" espécies");
 }
 IEnumerator Prova(){
    emProva=true;Application.runInBackground=true;
    if(Resources.LoadAll<AnimationClip>("Arte/mov_animacoes2").Length<6){Debug.LogError("Biblioteca incompleta");Application.Quit(21);yield break;}
    if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--criaturas")>=0){
       yield return ConferirCatalogo(true);
       if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--por-baixo")>=0)yield return FotografarVistas();
       if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--gelo-vistas")>=0)yield return FotografarGelo();
       Application.Quit(0);yield break;
    }
    yield return Foto("menu");
    yield return ConferirCatalogo(false);
    var viajante=new Heroi{nome="Teste",chefes=1};
    viajante.Memoria(1).Venceu(true);
    var copia=JsonUtility.FromJson<Heroi>(JsonUtility.ToJson(viajante));
    if(copia.Memoria(1).vitorias!=1){Debug.LogError("Falha na memória JSON");Application.Quit(2);yield break;}
    h=copia;Menu(Tela.Criar);yield return Foto("criacao");
    for(int j=0;j<4;j++){
       h.rosto=j;h.cabelo=new[]{0,4,2,1}[j];editar=detalhe=true;aproxima=1;
       Vestir();yield return Foto("visualRosto"+j);
       if(j>0&&partesAplicadas!=totalPartes){Debug.LogError("Rosto incompleto");Application.Quit(23);yield break;}
    }
    editar=detalhe=false;aproxima=0;
    for(int j=1;j<6;j++){
       h.caminho=j*5;h.rosto=new[]{0,1,2,3,2,3}[j];h.cabelo=new[]{0,4,2,1,3,5}[j];
       Vestir();yield return Foto("visual"+j);
    }
    anguloPrevia=162;editar=true;
    for(int j=0;j<6;j++){
       h.caminho=j*5;h.cor=j;Vestir();yield return Foto("visualCapa"+j);
    }
    anguloPrevia=0;editar=false;
    if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--filmar")>=0){
       yield return Ensaio();
       h.rosto=0;h.modelo=2;
       for(int i=0;i<6;i++){
          h.caminho=i*5;Vestir();yield return Foto("visualCapuz"+i);
       }
       h.modelo=0;
    }
    h.rosto=0;h.cabelo=0;h.cor=0;
    if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--retratos")>=0){Application.Quit(0);yield break;}
    h.caminho=0;treino=true;Entrar(0,copia);yield return Foto("patio");
    filmar=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--filmar")>=0;
    yield return ConferirPassos();
    yield return ConferirContato();
    if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--filmar")>=0){
       h.rosto=3;h.cabelo=1;Vestir();
       Time.captureFramerate=24;filmar=true;provaAtacar=true;
       inimigos[0].hp=inimigos[0].max=5000;
       for(int i=0;i<132;i++){
          quadroFilme=i;
          if(i==40)provaAtacar=false;
          if(i==52){esquiva=tempo+.28f;impulso=Vector3.right;}
          if(i==62)provaAndar=true;
          if(i==88)TentarSaltar();
          if(i==120)provaAndar=false;
          yield return Foto("quadro"+i.ToString("D3"));
       }
       Application.Quit(0);yield break;
    }
    for(int f=0;f<6;f++){
       if((h.rosto>0&&partesAplicadas!=totalPartes)||!tecido||pecas[1].GetChild(1).localScale.x>.15f||!maoCorda||!maoArco||!peito||!cintura){Debug.LogError("Traje inválido");Application.Quit(22);yield break;}
       foreach(var n in tecido.normals)if(!(n.sqrMagnitude>.94f)){
           Debug.LogError("Normal inválida no manto");Application.Quit(27);yield break;
       }
       if(F!=f){Application.Quit(6);yield break;}
       provaAtacar=true;yield return null;provaAtacar=false;
       if(pendente!=0||inimigos[0].hp<65){Debug.LogError("Golpe sem preparação");Application.Quit(20);yield break;}
       while(pendente>=0)yield return null;
       if(inimigos[0].hp>=65||h.xp>0){Debug.LogError("Treino inválido "+f);Application.Quit(7);yield break;}
       Debug.Log("Treino validado "+Caminhos.Familias[F]);
       if(f==0){
          yield return new WaitForSeconds(.13f);yield return Foto("corte");
          if(ultimoDano!=19||alvoEmMira!=inimigos[0]){Debug.LogError("Dano incorreto no painel");Application.Quit(37);yield break;}
       }
       while(tempo<ataqueAte)yield return null;
       provaSuprema=true;yield return null;provaSuprema=false;while(pendente>=0)yield return null;
       if(fase==0 && inimigos[0].hp>0){Debug.LogError("Suprema falhou "+f);Application.Quit(8);yield break;}
       yield return new WaitForSeconds(.39f);
       yield return Foto("suprema"+f);
       yield return new WaitForSeconds(1.38f);
       if(GameObject.Find("Suprema "+Caminhos.Familias[f])){Application.Quit(9);yield break;}
       Debug.Log("Suprema validada "+Caminhos.Familias[f]);
       h.rosto=(f+1)%6%4;h.cabelo=(f+1)%6;
       TrocarTreino();
    }
    Confirmar();
    yield return Foto("vila");
    jogador.position=fonte-Vector3.forward*3.6f;
    yield return new WaitForSeconds(.38f);yield return Foto("fonte");
    jogador.position=Vector3.zero;
    var antes=JsonUtility.ToJson(h);
    var partida=jogador.position;
    Menu(Tela.Pausa);Retocar();
    if(originalAtelie==null){Debug.LogError("Ateliê indisponível");Application.Quit(24);yield break;}
    h.rosto=3;aproxima=1;Vestir();yield return Foto("visualEdicao");
    FecharAtelie(false);
    if(antes!=JsonUtility.ToJson(h)||jogador.position!=partida||tela!=Tela.Pausa){
       Debug.LogError("Cancelamento alterou o personagem");Application.Quit(25);yield break;
    }
    Retocar();h.rosto=1;h.cabelo=4;FecharAtelie(true);
    if(h!=copia||h.classeFixa!=1||h.rosto!=1||h.cabelo!=4||jogador.position!=partida||partesAplicadas!=3){
       Debug.LogError("Edição inválida");Application.Quit(26);yield break;
    }
    Debug.Log("Aparência validada ao cancelar e aplicar");
    Menu(Tela.Mundo);
    provaAndar=true;
    float ate=tempo+.8f;
    while(tempo<ate)yield return null;
    provaAndar=false;
    if(jogador.position.z<3){Debug.LogError("Falha no deslocamento");Application.Quit(3);yield break;}
    Debug.Log("Movimento validado em metros: "+jogador.position.z);
    Menu(Tela.Maestria);yield return Foto("caminhos");Menu(Tela.Mundo);
    jogador.position=inimigos[0].t.position-Vector3.forward*2.7f;
    provaAtacar=true;ate=tempo+.33f;
    while(tempo<ate)yield return null;
    provaAtacar=false;
    while(pendente>=0)yield return null;
    if(inimigos[0].hp>=inimigos[0].max){Debug.LogError("Falha no contato com o lobo");Application.Quit(4);yield break;}
    Debug.Log("Dano validado: "+(inimigos[0].max-inimigos[0].hp));
    var lider=inimigos[0];var aliado=inimigos[1];
    if(lider.memoria.perto==0 || aliado.alerta<=tempo){Debug.LogError("Falha de memória ou uivo");Application.Quit(11);yield break;}
    aliado.t.position=lider.t.position+Vector3.right*.6f;
    lider.proximo=aliado.proximo=tempo;
    yield return null;
    if((lider.impacto>tempo)==(aliado.impacto>tempo)){Debug.LogError("Falha no revezamento");Application.Quit(12);yield break;}
    Debug.Log("Matilha validada");
    yield return Foto("lobo");jogador.position=Vector3.zero;
    for(int i=0;i<6;i++){h.caminho=i*5;Vestir();yield return Foto("familia"+i);}
    for(int i=0;i<4;i++){montado=true;h.montaria=i;Vestir();yield return Foto("montaria"+i);}
    montado=false;Vestir();jogador.position=inimigos[11].casa-Vector3.forward*15;yield return Foto("chefe");
    var dragao=inimigos[11];dragao.hp=dragao.max*.45f;
    float limite=tempo+8;
    while(tempo<limite && (!dragao.furia || dragao.impacto<=tempo || dragao.golpe.linha))yield return null;
    if(!dragao.furia || dragao.impacto<=tempo || dragao.golpe.linha){Debug.LogError("Falha na segunda fase");Application.Quit(13);yield break;}
    Debug.Log("Fúria validada");
    yield return Foto("furia");
    protegido=tempo+30;
    for(int k=0;k<3;k++){
       jogador.position=locais[k]-Vector3.forward*8;
       yield return new WaitForSeconds(.48f);
       yield return Foto("local"+k);
       jogador.position=locais[k]-Vector3.forward*3;
       BuscarLocal(jogador.position);Descobrir();
       if(!h.Visitou(k)){Debug.LogError("Falha na exploração");Application.Quit(14);yield break;}
    }
    Debug.Log("Exploração validada");
    protegido=tempo+120;
    if(Chao(Vector3.forward*92).y<.1f||Altura(new Vector3(20,0,Canal(20)))>-.6f||Altura(new Vector3(90,0,300))<5){
       Debug.LogError("Falha no relevo");Application.Quit(15);yield break;
    }
    for(int sinal=-1;sinal<=1;sinal+=2){
       for(int passo=0;passo<25;passo++){
          var p=Livre(new Vector3(0,0,sinal*(80+passo)));
          if(p.y<-.05f){Application.Quit(19);yield break;}
       }
    }
    jogador.position=Vector3.forward*80;
    yield return new WaitForSeconds(.52f);yield return Foto("ponte");
    jogador.position=new Vector3(40,0,80);
    yield return new WaitForSeconds(.52f);yield return Foto("rio");
    int contatosAntes=contatosPe;
    jogador.position=Chao(new Vector3(40,0,Canal(40)));
    provaAndar=true;direcaoProva=Vector3.right;
    yield return new WaitForSeconds(.56f);
    if(pose!="Walk_Loop"||contatosPe<=contatosAntes||Ponte(jogador.position)){
       Debug.LogError("Falha nos passos no rio");Application.Quit(38);yield break;
    }
    yield return Foto("quadroRio");
    provaAndar=false;direcaoProva=Vector3.forward;
    Debug.Log("Travessia a pé confirmada no rio");
    jogador.position=bocas[0]-Vector3.forward*10;
    yield return new WaitForSeconds(.52f);yield return Foto("entrada");
    for(int i=0;i<4;i++){
       DetectarPortal(bocas[i]);if(entrada!=i){Application.Quit(16);yield break;}
       AbrirGruta(i);
       for(int j=0;j<4;j++){
          Vector3 alvo=fundoGruta+pontosGruta[j];
          Vector3[] etapas={new Vector3(0,-150,jogador.position.z),new Vector3(0,-150,alvo.z),alvo};
          foreach(var etapa in etapas){
             for(int k=0;k<185 && (etapa-jogador.position).magnitude>.1f;k++)
                jogador.position=CaminharGruta(jogador.position,Vector3.ClampMagnitude(etapa-jogador.position,.52f));
          }
          if(i==0&&j==2){
             jogador.position-=Vector3.forward*3;
             yield return new WaitForSeconds(.24f);yield return Foto("galeria");
          }
          Galeria();
          if(interacao!=j){Debug.LogError("Falha no caminho "+i+"/"+j);Application.Quit(17);yield break;}
          AcionarGruta();
       }
       if(gruta>=0||!h.Coletou(i,2)||jogador.position.y < -2){Application.Quit(18);yield break;}
    }
    Debug.Log("Relevo, rios e quatro grutas validados");
    Debug.Log("Prova de Aurora concluída em "+Application.temporaryCachePath);
    Application.Quit();
 }
}
}
