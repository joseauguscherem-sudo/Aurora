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
          slot=1;h=new Heroi{nome="Primeiro",moedas=314};h.Fixar();h.Explorar(23);Salvar();
          File.Copy(Arquivo(1),Path.Combine(pastaProva,"referencia"),true);
       }else{
          var a=Ler(1);
          if(a==null||a.moedas!=314||!a.Visitou(23)||a.Explorar(23)||a.classeFixa!=1||a.Escolher(5))throw new System.Exception("Classe mudou");
          slot=2;h=new Heroi{nome="Segundo",caminho=5};h.Fixar();Salvar();
          if(Ler(2).Descobertos!=0||Ler(2).classeFixa!=2||File.ReadAllText(Arquivo(1))!=File.ReadAllText(Path.Combine(pastaProva,"referencia")))throw new System.Exception("Save mudou");
          Debug.Log("SAVE OK: classe fixa e isolamento verificados");
       }
       Application.Quit(0);
    }catch(System.Exception e){Debug.LogError(e);Application.Quit(10);}
 }
 bool provaAndar,provaAtacar,provaSuprema;
 IEnumerator Foto(string nome){
    for(int i=0;i<(nome=="corte"||nome.StartsWith("suprema")?1:24);i++)yield return null;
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
    yield return Foto("menu");
    var viajante=new Heroi{nome="Teste",chefes=1};
    viajante.Memoria(1).Venceu(true);
    var copia=JsonUtility.FromJson<Heroi>(JsonUtility.ToJson(viajante));
    if(copia.Memoria(1).vitorias!=1){Debug.LogError("Falha na memória JSON");Application.Quit(2);yield break;}
    h=copia;Menu(Tela.Criar);yield return Foto("criacao");
    treino=true;Entrar(0,copia);yield return Foto("patio");
    for(int f=0;f<6;f++){
       if(F!=f){Application.Quit(6);yield break;}
       provaAtacar=true;float fim=tempo+.13f;while(tempo<fim)yield return null;provaAtacar=false;
       if(inimigos[0].hp>=65||h.xp>0){Debug.LogError("Treino inválido "+f);Application.Quit(7);yield break;}
       Debug.Log("Treino validado "+Caminhos.Familias[F]);
       if(f==0)yield return Foto("corte");
       while(tempo<ataqueAte)yield return null;
       provaSuprema=true;yield return null;provaSuprema=false;
       if(fase==0 && inimigos[0].hp>0){Debug.LogError("Suprema falhou "+f);Application.Quit(8);yield break;}
       yield return new WaitForSeconds(.39f);
       yield return Foto("suprema"+f);
       yield return new WaitForSeconds(1.38f);
       if(GameObject.Find("Suprema "+Caminhos.Familias[f])){Application.Quit(9);yield break;}
       Debug.Log("Suprema validada "+Caminhos.Familias[f]);
       TrocarTreino();
    }
    Confirmar();
    yield return Foto("vila");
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
    Debug.Log("Prova de Aurora concluída em "+Application.temporaryCachePath);
    Application.Quit();
 }
}
}
