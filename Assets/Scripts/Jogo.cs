using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System;
namespace Aurora {
public partial class Jogo : MonoBehaviour {
 enum Tela { Inicio, Slots, Criar, Mundo, Maestria, Pausa, Opcoes, Confirmar, Bestiario }
 Tela tela,volta;
 Heroi h;
 int slot;
 string nome="Ari", aviso="";
 float avisoAte,tempo,yaw,pitch=19,esquiva,protegido,lento,combate,energia=100,vida,escudo;
 float[] espera=new float[5];
 bool montado;
 Vector3 impulso;
 Transform jogador, corpo, sela;
 Camera cam;
 Light sol;
 float sens=2, distancia=6.7f;
 int qualidade=1;
 float MaxVida {get{return 120+12*h.Nivel;}}
 int F {get{return h.caminho/5;}}
 Color[] tons={Cor("ffb957"),Cor("8fe374"),Cor("69ceff"),Cor("d18cff"),Cor("ffe9ac"),Cor("43e8cd")};
 static Color Cor(string hex){int n=Convert.ToInt32(hex,16);return new Color32((byte)(n>>16),(byte)(n>>8),(byte)n,255);}
 AudioSource audioJogo;
 void Som(string nome,float ganho=.55f){
    var clip=Resources.Load<AudioClip>("Sons/"+nome);if(clip)audioJogo.PlayOneShot(clip,ganho);
 }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Abrir(){if(!FindAnyObjectByType<Jogo>())new GameObject("Aurora").AddComponent<Jogo>();}
 void Start(){
    cam=Camera.main;
    if(!cam){cam=new GameObject("Olhar").AddComponent<Camera>();cam.tag="MainCamera";cam.gameObject.AddComponent<AudioListener>();}
    cam.farClipPlane=1100;cam.nearClipPlane=.15f;cam.fieldOfView=59;
    cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Cor("9bc6db");
    sol=FindAnyObjectByType<Light>();
    if(!sol)sol=new GameObject("Sol").AddComponent<Light>();
    sol.type=LightType.Directional;sol.shadows=LightShadows.Soft;
    sol.transform.rotation=Quaternion.Euler(43,138,0);sol.color=Cor("ffe1b5");
    RenderSettings.ambientLight=Cor("98a5bd");RenderSettings.fog=true;
    RenderSettings.fogMode=FogMode.Linear;RenderSettings.fogColor=cam.backgroundColor;
    sens=PlayerPrefs.GetFloat("sens",2);qualidade=PlayerPrefs.GetInt("qualidade",1);Ajustar();
    jogador=new GameObject("Viajante").transform;
    audioJogo=gameObject.AddComponent<AudioSource>();
    if(Array.IndexOf(Environment.GetCommandLineArgs(),"--save-a")>=0||Array.IndexOf(Environment.GetCommandLineArgs(),"--save-b")>=0){TestarSlots();return;}
    Mundo(); Menu(Tela.Inicio);
    if(Array.IndexOf(Environment.GetCommandLineArgs(),"--prova-aurora")>=0)StartCoroutine(Prova());
    if(Array.IndexOf(Environment.GetCommandLineArgs(),"--prova-combate")>=0)StartCoroutine(ProvaCombate());
    if(Array.IndexOf(Environment.GetCommandLineArgs(),"--prova-heroi")>=0)StartCoroutine(ProvaHeroi());
    if(Array.IndexOf(Environment.GetCommandLineArgs(),"--gelo-video")>=0)StartCoroutine(ProvaGeloVideo());
    if(Array.IndexOf(Environment.GetCommandLineArgs(),"--esquiva-video")>=0)StartCoroutine(ProvaEsquivaVideo());
    if(Array.IndexOf(Environment.GetCommandLineArgs(),"--corrida-prova")>=0)StartCoroutine(ProvaCorrida());
    if(Array.IndexOf(Environment.GetCommandLineArgs(),"--camera-video")>=0)StartCoroutine(ProvaCameraVideo());
    if(Array.IndexOf(Environment.GetCommandLineArgs(),"--prova-folga")>=0)StartCoroutine(ProvaFolga());
 }
 void Ajustar(){
    RenderSettings.fogStartDistance=60+qualidade*55;RenderSettings.fogEndDistance=190+qualidade*100;
    var pipeline = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
    if (pipeline != null) {
        pipeline.shadowDistance = 34 + qualidade * 30;
        pipeline.msaaSampleCount = Mathf.Max(1, qualidade * 2);
    }
    AudioListener.volume=PlayerPrefs.GetFloat("som",.65f);
 }
 void Menu(Tela t){
    if(t==Tela.Inicio)FecharGruta();
    tela=t; Cursor.visible=t!=Tela.Mundo;Cursor.lockState=Cursor.visible?CursorLockMode.None:CursorLockMode.Locked;
    jogador.gameObject.SetActive(t!=Tela.Inicio&&t!=Tela.Slots&&t!=Tela.Bestiario);
    if(t==Tela.Criar){montado=false;AbrirEstudio();Vestir();}
    else if(estudio&&estudio.gameObject.activeSelf&&t!=Tela.Confirmar&&t!=Tela.Bestiario){
       estudio.gameObject.SetActive(false);cam.fieldOfView=59;
       if(t==Tela.Mundo){cam.transform.position=jogador.position+new Vector3(0,4,-8);cam.transform.rotation=Quaternion.Euler(19,0,0);}
    }
 }
 string Arquivo(int i){return Path.Combine(pastaProva??Application.persistentDataPath,"viajante-"+i+".json");}
 Heroi Ler(int i){
    foreach(string sufixo in new[]{"",".bak"}){
        try{
          string p=Arquivo(i)+sufixo;if(!File.Exists(p))continue;
          var a=JsonUtility.FromJson<Heroi>(File.ReadAllText(p));
          if(a!=null && !string.IsNullOrWhiteSpace(a.nome) && a.experiencia!=null && a.experiencia.Length==6 && a.caminho>=0 && a.caminho<30 && a.rivais!=null)return a;
        }catch(Exception e){Debug.LogWarning(e.Message);}
    }return null;
 }
 void Salvar(){
    if(h==null||slot<1||(emProva&&pastaProva==null)||treino||h.classeFixa==0||!h.Fixar())return;
    try{
     var p=Arquivo(slot);File.WriteAllText(p+".tmp",JsonUtility.ToJson(h,true));
     if(File.Exists(p))File.Replace(p+".tmp",p,p+".bak");else File.Move(p+".tmp",p);
     if(!emProva){PlayerPrefs.SetInt("ultimo",slot);PlayerPrefs.Save();}
    }catch(Exception e){Debug.LogError(e);Aviso("Falha ao salvar. Confira o espaço em disco.");}
 }
 void OnApplicationQuit(){if(tela!=Tela.Criar)Salvar();}
 void Entrar(int i,Heroi heroi){
    if(!treino&&!heroi.Fixar()){Aviso("Classe inválida. Progresso preservado.");return;} slot=i;h=heroi;montado=false;tempo=0;vida=MaxVida;escudo=0;energia=100;combate=lento=protegido=esquiva=0;
    FecharGruta();LimparMuralha();Array.Clear(espera,0,5);yaw=0;pitch=19;
    salto.Reiniciar();pousoAte=0;alvoEmMira=null;ultimoDano=0;
    jogador.position=Vector3.zero;sessaoVisual++;ultimoCorte=-2;contra=defesa=ataqueAte=divinoAte=0;combo=0;aba=F;
    Vestir();if(treino){MontarPatio();Menu(Tela.Mundo);return;}Povoar();Menu(Tela.Mundo);Salvar();Aviso("Encontre Brenna junto à fonte   •   Tab abre os caminhos");
 }
 void Vestir(){
    if(corpo)Destroy(corpo.gameObject);
    if(sela)Destroy(sela.gameObject);
    h.ValidarVisual();
    string[] trajes={"andarilho","patrulheiro","viajante","patrulheiro","viajante","viajante"};
    armaMao=null;
    corpo=Modelo(h.modelo==0?trajes[F]:h.modelo==1?"viajante":"patrulheiro",jogador,1.9f);
    PrepararGestos();Aparencia();
    foreach(var osso in corpo.GetComponentsInChildren<Transform>()){
       if(osso.name=="hand_r"&&F!=1 || osso.name=="hand_l"&&(F==1||F==3)){
          var item=Modelo(new[]{"espada_aprendiz","arco_cacador","cajado_aprendiz","adaga_aprendiz","guardiao","necromante"}[F],null,new[]{1.15f,1.42f,1.85f,.55f,1.7f,1.9f}[F]);

          item.position=osso.position-osso.up*.2f;item.rotation=osso.rotation;item.SetParent(osso,true);
          if(F==1){arco=item;encaixe=arco.localPosition;giroArco=arco.localRotation;}
          else armaMao=item;
       }
    }
    if(montado){
       sela=Modelo(montarias[h.montaria],jogador,2.1f);
       corpo.localPosition+=Vector3.up*1.15f;
    }
    Trajar();Tecer();
 }
 void Aviso(string s){aviso=s;avisoAte=Time.unscaledTime+4;}
 void Update(){
    if(ceu)Ambiente();
    AnimarFonte();
    if(tela==Tela.Criar){Retrato();return;}
    if(tela==Tela.Bestiario){Folhear();return;}
    if(tela==Tela.Inicio||tela==Tela.Slots){
        cam.transform.position=new Vector3(14+Mathf.Sin(Time.time*.09f)*3,5,-15);
        cam.transform.LookAt(new Vector3(1,2,11));return;
    }
    if(tela==Tela.Confirmar){if(Input.GetKeyDown(KeyCode.Escape))Menu(treino?Tela.Mundo:Tela.Criar);return;}
    if(tela!=Tela.Mundo){
        if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.Tab))Menu(tela==Tela.Opcoes?volta:Tela.Mundo);
        return;
    }
    if(treino){
       if(Input.GetKeyDown(KeyCode.Escape)){SairPatio();Menu(Tela.Criar);return;}
       if(Input.GetKeyDown(KeyCode.Tab)){TrocarTreino();return;}
       if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)){Menu(Tela.Confirmar);return;}
    }
    if(Input.GetKeyDown(KeyCode.Escape)){Salvar();Menu(Tela.Pausa);return;}
    if(Input.GetKeyDown(KeyCode.Tab)){aba=F;Menu(Tela.Maestria);return;}
    float dt=Mathf.Min(.075f,Time.deltaTime);tempo+=dt;
    yaw+=Input.GetAxisRaw("Mouse X")*sens;pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*sens,-8,62);
    distancia=Mathf.Clamp(distancia-Input.mouseScrollDelta.y,4,21);
    if(emProva){yaw=0;pitch=19;}
    var rot=Quaternion.Euler(0,yaw,0);
    Vector3 dir=rot*Vector3.ClampMagnitude(new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")),1);
    if(emProva)dir=provaAndar?direcaoProva:Vector3.zero;
    if(!salto.Ativo&&gruta<0&&!treino&&Input.GetKeyDown(KeyCode.G)&&tempo>=combate&&pendente<0){montado=!montado;Vestir();}
    if(Input.GetKeyDown(KeyCode.Space))TentarSaltar();
    if(!salto.Ativo&&Input.GetKeyDown(KeyCode.LeftAlt)&&energia>=25&&tempo>=esquiva&&pendente<0&&!montado){
        pousoAte=0;
        Som("dash");impulso=dir==Vector3.zero?rot*Vector3.forward:dir;esquiva=tempo+.28f;protegido=Mathf.Max(protegido,tempo+.26f);energia-=25;
    }
    bool correr=(Input.GetKey(KeyCode.LeftShift)||provaCorrer)&&energia>1&&dir.sqrMagnitude>0;
    energia=Mathf.Clamp(energia+dt*(correr?-9:16),0,100);
    Vector3 origemPasso=jogador.position;
    var passo=tempo<esquiva?impulso*15:dir*(montado?17:correr?velocidadeCorrida:5.8f)*(lento>tempo?.5f:1);
    if(gruta>=0)jogador.position=CaminharGruta(jogador.position,passo*dt);
    else {
       if(Margem(jogador.position)<5 && !Ponte(jogador.position))passo*=.58f;
       Vector3 novo=jogador.position+passo*dt;novo.y=0;
       jogador.position=Livre(Vector3.ClampMagnitude(novo,448));
    }
    if(treino)jogador.position=Vector3.ClampMagnitude(jogador.position,13);
    AtualizarSalto(dt);
    jogador.rotation=rot;
    var deslocado=Vector3.ProjectOnPlane(jogador.position-origemPasso,Vector3.up);
    float velocidade=dir.sqrMagnitude<.001f?0:Mathf.Min(passo.magnitude,deslocado.magnitude/Mathf.Max(dt,.0001f));
    Locomocao(deslocado.normalized,velocidade,correr,dt);
    if(montado)Animar(sela,dir.sqrMagnitude>0?"Gallop":"Idle");
    if(tempo>combate)vida=Mathf.Min(MaxVida,vida+dt*6);
    if(gruta>=0)Galeria();
    else if(!treino)Jornada(dt);
    if(gruta>=0){
       var olhar=Quaternion.Euler(Mathf.Clamp(pitch,0,38),yaw,0);
       Vector3 alvo=jogador.position+Vector3.up*1.68f;
       float zoom=.35f;
       while(zoom<Mathf.Min(5,distancia)&&Cabe(alvo-olhar*Vector3.forward*(zoom+.2f),1.45f))zoom+=.2f;
       cam.transform.position=alvo-olhar*Vector3.forward*zoom;cam.transform.rotation=olhar;
       return;
    }
    Especial(dt);
    AtualizarBatalha(dt);
    var foco=jogador.position+Vector3.up*(pertoDragao?3.8f:montado?2.05f:1.4f);
    if(salto.Ativo)foco.y-=Mathf.Max(0,jogador.position.y-Chao(jogador.position).y)*.54f;
    var mira=Quaternion.Euler(pitch,yaw,0);
    if(provaCamera!=null){provaCamera();return;}
    if(provaCameraAtiva){cam.transform.SetPositionAndRotation(provaCamPos,provaCamRot);return;}
    if(filmar&&provaDistancia){
       cam.transform.position=jogador.position+new Vector3(5.5f,2.78f,1.8f);
       cam.transform.LookAt(jogador.position+new Vector3(0,.98f,4.2f));return;
    }
    if(filmar){
       float curva=Mathf.SmoothStep(0,1,Mathf.InverseLerp(32,86,quadroFilme));
       var vistaProva=Quaternion.Euler(0,67+curva*94,0)*Vector3.forward*3.28f;
       cam.transform.position=jogador.position+vistaProva+Vector3.up*Mathf.Lerp(1.33f,1.66f,curva);
       float alturaFilme=1.02f-.47f*Mathf.Exp(-Mathf.Pow((quadroFilme-56f)/4.4f,2));
       cam.transform.LookAt(jogador.position+Vector3.up*alturaFilme);
       return;
    }
    cam.transform.position=Vector3.Lerp(cam.transform.position,foco-mira*Vector3.forward*(distancia+(pertoDragao?9:montado?1.8f:0)),1-Mathf.Exp(-14*dt));
    var vista=cam.transform.position;
    vista.y=Mathf.Max(vista.y,Altura(vista)+.7f);
    cam.transform.position=LimitarCamera(foco,vista);cam.transform.rotation=mira;
 }
}
}
