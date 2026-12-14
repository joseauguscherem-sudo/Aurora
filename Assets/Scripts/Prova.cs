using UnityEngine;
using System.Collections;
using System.IO;
namespace Aurora {
public partial class Jogo {
 bool emProva;
 IEnumerator Foto(string nome){
    for(int i=0;i<32;i++)yield return null;
    yield return new WaitForEndOfFrame();
    var img=ScreenCapture.CaptureScreenshotAsTexture();
    File.WriteAllBytes(Path.Combine(Application.temporaryCachePath,"Aurora-"+nome+".png"),img.EncodeToPNG());
    Destroy(img);
 }
 IEnumerator Prova(){
    emProva=true;
    yield return Foto("menu");
    var viajante=new Heroi{nome="Teste",chefes=1};
    viajante.Memoria(1).Venceu(true);
    var copia=JsonUtility.FromJson<Heroi>(JsonUtility.ToJson(viajante));
    if(copia.Memoria(1).vitorias!=1){Debug.LogError("Falha na memória JSON");Application.Quit(2);yield break;}
    Entrar(0,copia);
    yield return Foto("vila");
    Menu(Tela.Maestria);yield return Foto("caminhos");Menu(Tela.Mundo);
    jogador.position=Vector3.forward*40;yield return Foto("lobo");
    for(int i=0;i<6;i++){h.caminho=i*5;Vestir();yield return Foto("familia"+i);}
    for(int i=0;i<4;i++){montado=true;h.montaria=i;Vestir();yield return Foto("montaria"+i);}
    montado=false;Vestir();jogador.position=inimigos[11].casa-Vector3.forward*15;yield return Foto("chefe");
    Debug.Log("Prova de Aurora concluída em "+Application.temporaryCachePath);
    Application.Quit();
 }
}
}
