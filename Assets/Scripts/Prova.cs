using UnityEngine;
using System.Collections;
using System.IO;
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
          Debug.Log("SAVE OK: classe fixa e isolamento verificados");
       }
       Application.Quit(0);
    }catch(System.Exception e){Debug.LogError(e);Application.Quit(10);}
 }
 bool filmar;
 int quadroFilme;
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
 IEnumerator Prova(){
    emProva=true;Application.runInBackground=true;
    if(Resources.LoadAll<AnimationClip>("Arte/mov_animacoes2").Length<6){Debug.LogError("Biblioteca incompleta");Application.Quit(21);yield break;}
    yield return Foto("menu");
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
    if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"--filmar")>=0){
       h.rosto=3;h.cabelo=1;Vestir();
       Time.captureFramerate=24;filmar=true;provaAtacar=true;
       inimigos[0].hp=inimigos[0].max=5000;
       for(int i=0;i<96;i++){
          quadroFilme=i;
          if(i==40)provaAtacar=false;
          if(i==52){esquiva=tempo+.28f;impulso=Vector3.right;}
          if(i==62)provaAndar=true;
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
       if(f==0)yield return Foto("corte");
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
