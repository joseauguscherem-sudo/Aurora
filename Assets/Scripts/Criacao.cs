using UnityEngine;
namespace Aurora {
public partial class Jogo {
 Heroi originalAtelie;
 Pose voltaDoHeroi,voltaDaCamera;
 bool PodeRetocar => !salto.Ativo&&!treino&&!montado&&gruta<0&&tempo>=combate&&pendente<0&&tempo>=esquiva&&tempo>=ataqueAte;
 void Retocar(){
    if(tela!=Tela.Pausa||!PodeRetocar)return;
    voltaDoHeroi=new Pose(jogador.position,jogador.rotation);
    voltaDaCamera=new Pose(cam.transform.position,cam.transform.rotation);
    originalAtelie=h;
    h=new Heroi{caminho=h.caminho,nome=h.nome};
    h.CopiarVisual(originalAtelie);
    Menu(Tela.Criar);editar=detalhe=true;
 }
 void FecharAtelie(bool aplicar){
    if(originalAtelie==null)return;
    if(aplicar)originalAtelie.CopiarVisual(h);
    h=originalAtelie;originalAtelie=null;
    jogador.SetPositionAndRotation(voltaDoHeroi.position,voltaDoHeroi.rotation);
    cam.transform.SetPositionAndRotation(voltaDaCamera.position,voltaDaCamera.rotation);
    Menu(Tela.Pausa);Vestir();
    if(aplicar)Salvar();
 }
 Transform estudio;
 Material fundoEstudio;
 bool detalhe,editar;
 float aproxima;
 readonly Vector3 centroEstudio=new Vector3(0,110,0);
 void AbrirEstudio(){
    if(!estudio){
       estudio=new GameObject("Ateliê de Oakhaven").transform;
       estudio.position=centroEstudio;
       var painel=Forma(PrimitiveType.Quad,new Vector3(0,1.08f,3),new Vector3(17.1f,9.675f,1),Color.white,estudio);
       fundoEstudio=new Material(Resources.Load<Shader>("Atelie"));
       var desenho=painel.GetComponent<Renderer>();desenho.sharedMaterial=fundoEstudio;
       desenho.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
       Forma(PrimitiveType.Cylinder,Vector3.down*.092f,new Vector3(2.45f,.08f,2.45f),Cor("172838"),estudio);
       Forma(PrimitiveType.Cylinder,Vector3.down*.176f,new Vector3(2.48f,.018f,2.48f),Cor("ab8453"),estudio);
       for(int j=0;j<2;j++){
          var luz=new GameObject("Luz de retrato").AddComponent<Light>();
          luz.transform.SetParent(estudio,false);
          luz.transform.localPosition=j==0?new Vector3(-1.3f,2.5f,-1.4f):new Vector3(1.15f,2,1.36f);
          luz.color=j==0?Cor("fff0db"):Cor("98cbff");luz.range=5;luz.intensity=j==0?2.5f:5;
       }
    }
    estudio.gameObject.SetActive(true);detalhe=editar=false;aproxima=anguloPrevia=0;
    if(tela==Tela.Criar){jogador.position=centroEstudio;jogador.rotation=Quaternion.Euler(0,198,0);}
 }
 void Retrato(){
    if(originalAtelie!=null&&Input.GetKeyDown(KeyCode.Escape)){FecharAtelie(false);return;}
    if(Input.GetMouseButton(1))anguloPrevia+=Input.GetAxisRaw("Mouse X")*4;
    if(Input.mouseScrollDelta.y!=0)detalhe=Input.mouseScrollDelta.y>0;
    aproxima=Mathf.MoveTowards(aproxima,detalhe?1:0,Time.unscaledDeltaTime*4);
    float t=Mathf.SmoothStep(0,1,aproxima);
    cam.fieldOfView=35;
    float recuo=Mathf.Lerp(4.55f,1.58f,t);
    float altura=Mathf.Lerp(1.02f,1.64f,t);
    float deslocamento=Mathf.Min(Screen.width/(float)Screen.height,16f/9f)*.117f;
    cam.transform.position=centroEstudio+new Vector3(-recuo*deslocamento,altura,-recuo);
    cam.transform.rotation=Quaternion.identity;
    jogador.rotation=Quaternion.Euler(0,198+anguloPrevia,0);
    if(filmar){
       cam.transform.position=centroEstudio+new Vector3(0,F==2?.27f:1.03f,-4.65f);
       cam.transform.LookAt(centroEstudio+Vector3.up*1.04f);
    }
    fundoEstudio.SetColor("_Tonalidade",tons[F]);
    var fundoPainel=estudio.GetChild(0);
    fundoPainel.localPosition=new Vector3(3*deslocamento,altura,3);
    fundoPainel.localScale=new Vector3(3.8f,2.15f,1)*((recuo+3)*.295f);
 }
 void PaletaVisual(float y,string titulo,Color[] cores,ref int indice,bool capa=false){
    Texto(78,y+2,titulo,15,claro);
    for(int i=0;i<cores.Length;i++){
       var r=new Rect(231+i*47,y,38,36);
       Caixa(r.x,r.y,r.width,r.height,i==indice?ouro:Cor("324253"));
       Caixa(r.x+3,r.y+3,32,30,cores[i]);
       if(GUI.Button(r,"",GUIStyle.none)){
          indice=i;
          detalhe=!capa;
          anguloPrevia=capa?160:0;
          if(capa)AtualizarCorManto();else Tingir();
       }
    }
 }
 void CriarHeroi(){
    Caixa(0,0,532,720,Cor("0a121c"));Caixa(530,0,2,720,Cor("7d6543"));
    Texto(76,33,"A U R O R A     /     O A K H A V E N",14,ouro);
    if(originalAtelie!=null){
       Texto(74,66,"Aparência",33,claro);
       Texto(78,123,h.nome,22,claro);
       Texto(78,180,Caminhos.Familias[F]+"   /   Nível "+originalAtelie.Nivel,17,ouro);
    }else{
       Texto(74,66,"Novo herói",33,claro);
       Texto(78,126,"Nome",15,claro);
       GUI.SetNextControlName("Nome");
       var st=new GUIStyle(GUI.skin.textField){fontSize=18,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(13,13,2,2)};
       nome=GUI.TextField(new Rect(157,119,321,42),nome,18,st);
       if(Botao(77,184,196,"Classe",!editar)){editar=false;anguloPrevia=0;detalhe=false;}
       if(Botao(282,184,196,"Aparência",editar)){editar=true;anguloPrevia=0;detalhe=true;}
    }
    if(!editar){
       for(int j=0;j<6;j++)if(Botao(77+(j%2)*205,252+j/2*51,196,Caminhos.Familias[j],F==j)){
          h.caminho=j*5;Vestir();detalhe=false;
       }
       Texto(77,418,"NO PÁTIO",13,ouro);
       var dica=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};
       dica.normal.textColor=claro;
       GUI.Label(new Rect(75,450,400,58),dicas[F],dica);
    }else{
       for(int j=0;j<4;j++)if(Botao(77+j*102,246,95,rostos[j],h.rosto==j)){
          h.rosto=j;anguloPrevia=0;detalhe=true;Vestir();
       }
       bool capuz=h.rosto==0&&(h.modelo==2||h.modelo==0&&(F==1||F==3));
       if(capuz)Texto(78,305,"O capuz do Patrulheiro cobre o cabelo.",15,claro);
       else PaletaVisual(303,"Cabelo",cabelos,ref h.cabelo);
       PaletaVisual(351,"Tom de pele",peles,ref h.tez);
       PaletaVisual(399,"Manto",tons,ref h.cor,true);
       for(int j=0;j<3;j++)if(Botao(77+136*j,458,129,new[]{"Da classe","Viajante","Patrulheiro"}[j],h.modelo==j)){
          h.modelo=j;anguloPrevia=0;Vestir();detalhe=false;
       }
    }
    Caixa(77,524,401,1,Cor("374251"));
    if(originalAtelie!=null){
       if(Botao(77,545,401,"Aplicar e salvar",true)){FecharAtelie(true);return;}
       if(Botao(77,595,401,"Cancelar")){FecharAtelie(false);return;}
       Texto(78,646,"A classe e a maestria serão mantidas.",14,claro);
    }else{
       bool pode=nome.Trim().Length>0;
       if(Botao(77,545,401,"Treinar no pátio   /   "+Caminhos.Familias[F],true,pode)){
          h.nome=nome.Trim();treino=true;Entrar(slot,h);return;
       }
       if(PlayerPrefs.GetInt("patioConcluido",0)==1){
          if(Botao(77,595,401,"Pular treino e confirmar",false,pode)){h.nome=nome.Trim();Menu(Tela.Confirmar);return;}
       }else Texto(78,596,"Teste as classes antes de confirmar.",14,claro);
       if(Botao(77,646,401,"Voltar")){h=null;slot=0;Menu(Tela.Slots);return;}
    }
    if(Botao(1072,38,162,detalhe?"Corpo inteiro":"Ver rosto"))detalhe=!detalhe;
    Caixa(664,650,478,37,fundo);Texto(682,654,"Botão direito    Girar          Roda do mouse    Zoom",15,claro);
 }
}
}
