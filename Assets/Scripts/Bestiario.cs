using UnityEngine;
namespace Aurora {
public partial class Jogo {
 Tela origemLivro;
 Pose vistaLivro;
 float campoLivro,tempoPagina,giroPagina;
 int pagina,acaoPagina,rodadaPagina;
 bool lentoLivro;
 Inimigo exemplar;
 const int porPagina=6;
 readonly string[] gestosLivro={"Repouso","Movimento","Ataque","Queda"};
 readonly string[] perigos={"Matilha","Investida","Emboscada","Guarda","Distância","Rasante","Colosso","Fogo","Gelo","Raio","Ácido","Vulcão"};
 readonly string[] dicasLivro={
    "A matilha alterna os ataques. Escape do primeiro círculo e procure o próximo lobo.",
    "Saia de lado. Um tiro preciso do Arqueiro durante o aviso interrompe a corrida.",
    "A criatura salta para o local marcado. Mude de direção antes do pouso.",
    "Mantenha o inimigo à sua frente. O Guerreiro pode bloquear e revidar com Q.",
    "Ao se aproximar, force o recuo. Saia do círculo antes que a magia chegue.",
    "O rasante percorre a faixa marcada. Corra para um dos lados.",
    "O golpe atinge a área ao redor da criatura. Afaste-se e volte após o impacto.",
    "Saia da faixa de fogo. Com metade da vida, o dragão alterna faixa e círculo.",
    "O gelo reduz sua velocidade. Guarde a esquiva para sair da área marcada.",
    "O raio deixa pouco tempo de reação. Comece a se mover assim que vir a faixa.",
    "O ácido esgota sua energia. Saia do círculo e aproxime-se enquanto ele recua.",
    "Ignarok alterna sopro e erupção. Observe o formato do aviso antes de esquivar."
 };
 void AbrirBestiario(){
    origemLivro=tela;vistaLivro=new Pose(cam.transform.position,cam.transform.rotation);
    campoLivro=cam.fieldOfView;
    Menu(Tela.Bestiario);AbrirEstudio();
    lentoLivro=false;acaoPagina=0;VerEspecie(pagina);
 }
 void FecharBestiario(){
    if(exemplar!=null&&exemplar.t)Destroy(exemplar.t.gameObject);
    exemplar=null;Menu(origemLivro);cam.fieldOfView=campoLivro;
    cam.transform.SetPositionAndRotation(vistaLivro.position,vistaLivro.rotation);
 }
 void VerEspecie(int indice){
    if(exemplar!=null&&exemplar.t)Destroy(exemplar.t.gameObject);
    pagina=(indice+Especie.Lista.Length)%Especie.Lista.Length;
    var e=Especie.Lista[pagina];
    float altura=e.Dragao?1.43f:e.modelo=="corvo"?1.04f:e.altura<1.8f?1.25f:1.76f;
    var t=Modelo(e.modelo,estudio,altura);
    t.localPosition=Vector3.zero;
    exemplar=new Inimigo{t=t,e=e,memoria=new Rival()};
    PrepararRival(exemplar);
    giroPagina=216;tempoPagina=0;rodadaPagina=0;
    fundoEstudio.SetColor("_Tonalidade",TomRival(exemplar));
    ExibirExemplar(0);
 }
 void ExibirExemplar(float dt){
    var a=exemplar;
    var g=a.corpo.perfil;
    tempoPagina+=dt;
    a.t.localRotation=Quaternion.Euler(0,giroPagina,0);
    if(acaoPagina<2)a.corpo.Andar(acaoPagina==0?0:4.1f,dt);
    else if(acaoPagina==3)a.corpo.Mostrar(g.queda,Mathf.Min(1,tempoPagina/1.45f));
    else {
       var dec=new Decisao(a.e.ia,a.memoria,2,2,1,true,true,rodadaPagina);
       float duracao=dec.atraso+.96f;
       if(tempoPagina>=duracao){
          tempoPagina=0;rodadaPagina++;
          dec=new Decisao(a.e.ia,a.memoria,2,2,1,true,true,rodadaPagina);
       }
       if(tempoPagina==0||a.golpe.atraso<=0){
          g=a.corpo.perfil=GestosDaEspecie.Escolher(a.e,dec.linha,rodadaPagina);
          a.golpe=dec;
       }
       float aviso=g.aviso==null?0:dec.atraso*(Investida.PercorreLinha(a.e.ia)?1:.58f);
       if(tempoPagina<aviso)a.corpo.Mostrar(g.aviso,tempoPagina/aviso);
       else{
          float pico=dec.atraso+(Investida.PercorreLinha(a.e.ia)?.31f:0);
          float fase=tempoPagina<pico?g.ponto*Mathf.InverseLerp(aviso,pico,tempoPagina):
             Mathf.Lerp(g.ponto,1,Mathf.InverseLerp(pico,pico+.46f,tempoPagina));
          a.corpo.Mostrar(g.ataque,fase);
       }
    }
 }
 void Folhear(){
    if(Input.GetKeyDown(KeyCode.Escape)){FecharBestiario();return;}
    if(Input.GetKeyDown(KeyCode.RightArrow))VerEspecie(pagina+1);
    if(Input.GetKeyDown(KeyCode.LeftArrow))VerEspecie(pagina-1);
    if(Input.GetMouseButton(1))giroPagina+=Input.GetAxisRaw("Mouse X")*4;
    ExibirExemplar(Time.unscaledDeltaTime*(lentoLivro?.5f:1));
    float recuo=5.54f;
    float lado=Mathf.Min(Screen.width/(float)Screen.height,16f/9f)*.117f;
    cam.fieldOfView=35;
    cam.transform.position=centroEstudio+new Vector3(-recuo*lado,.485f,-recuo);
    cam.transform.rotation=Quaternion.identity;
    estudio.GetChild(0).localPosition=new Vector3(lado*3,1.04f,3);
    estudio.GetChild(0).localScale=new Vector3(10,6,1);
 }
 void PainelBestiario(){
    var e=exemplar.e;
    int inicio=pagina/porPagina*porPagina;
    Caixa(0,0,520,720,Cor("0a121c"));Caixa(518,0,2,720,Cor("896c42"));
    Texto(53,32,"A U R O R A     /     O A K H A V E N",14,ouro);
    Texto(50,71,"Bestiário",36,claro);
    Texto(53,136,"CRIATURAS     "+(inicio+1).ToString("00")+" – "+(inicio+porPagina)+"    /    "+Especie.Lista.Length,14,ouro);
    for(int j=0;j<porPagina;j++){
       int k=inicio+j;
       if(Botao(53,181+j*55,414,(k+1).ToString("00")+"      "+Especie.Lista[k].nome,k==pagina)){
          VerEspecie(k);return;
       }
    }
    if(Botao(53,519,201,"Página anterior")){VerEspecie(inicio-porPagina);return;}
    if(Botao(266,519,201,"Próxima página")){VerEspecie(inicio+porPagina);return;}
    Texto(53,573,"Use as setas para trocar de criatura.",15,claro);
    if(Botao(53,635,414,"Voltar")){FecharBestiario();return;}
    Caixa(520,515,760,205,fundo);Caixa(520,515,760,2,ouro);
    Texto(559,527,e.nome,23,claro);
    Texto(1025,530,perigos[(int)e.ia],17,ouro);
    var dica=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};
    dica.normal.textColor=claro;
    GUI.Label(new Rect(559,573,676,54),dicasLivro[(int)e.ia],dica);
    for(int j=0;j<4;j++)if(Botao(559+j*135,637,127,gestosLivro[j],acaoPagina==j)){
       acaoPagina=j;tempoPagina=0;rodadaPagina=0;ExibirExemplar(0);
    }
    if(Botao(1099,637,143,lentoLivro?"Voltar a 1×":"Câmera lenta",lentoLivro))lentoLivro=!lentoLivro;
    Texto(561,28,"Segure o botão direito e arraste para girar.",15,claro);
 }
}
}
