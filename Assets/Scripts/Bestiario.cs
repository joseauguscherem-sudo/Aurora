using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 Tela origemLivro;
 Pose vistaLivro;
 float campoLivro,tempoPagina,giroPagina;
 int pagina,acaoPagina,rodadaPagina;
 bool lentoLivro;
 float elevacaoProva;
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
    AjustarQuadro(exemplar);
    giroPagina=216;tempoPagina=0;rodadaPagina=0;
    fundoEstudio.SetColor("_Tonalidade",TomRival(exemplar));
    ExibirExemplar(0);
 }
 // Todas as poses que o livro pode mostrar. O último campo é falso para a queda, que não define chão nem topo.
 static List<(string clipe,float fase,bool vivo)> PosesDaEspecie(Especie e){
    var lista=new List<(string,float,bool)>();var vistos=new HashSet<string>();
    for(int v=0;v<4;v++){
       var g=GestosDaEspecie.Escolher(e,v%2==0,v/2);
       foreach(var n in new[]{g.descanso,g.passo,g.corrida,g.aviso,g.ataque,g.reacao}){
          if(n==null)continue;
          foreach(float f in new[]{0f,.25f,.5f,.75f,1f})if(vistos.Add(n+"@"+f))lista.Add((n,f,true));
       }
       if(g.queda!=null)foreach(float f in new[]{0f,.25f,.5f,.75f,1f})if(vistos.Add(g.queda+"@"+f))lista.Add((g.queda,f,false));
    }
    return lista;
 }
 // Pontos da malha na pose atual, no máximo cerca de 12 mil por pele para manter a medição barata.
 // BakeMesh(malha,true) devolve o espaço local verdadeiro do renderer; o TransformPoint aplica a escala de 100 do FBX
 // e a do suporte, como na tela. Com false os vértices já vêm em escala de mundo e o TransformPoint os inflaria por 100.
 static IEnumerable<Vector3> PontosDaPose(Inimigo a,Mesh malha){
    foreach(var pele in a.t.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
       pele.BakeMesh(malha,true);var v=malha.vertices;int passo=Mathf.Max(1,v.Length/12000);
       for(int k=0;k<v.Length;k+=passo)yield return pele.transform.TransformPoint(v[k]);
    }
 }
 const int fasesDoPiso=5;
 // Medidas de um clipe em fases uniformes, sem nenhum ajuste: ponto mais baixo e centro horizontal do corpo.
 sealed class PoseMedida{
    public readonly float[] baixo=new float[fasesDoPiso],cx=new float[fasesDoPiso],cz=new float[fasesDoPiso];
 }
 sealed class MedidaLivro{
    public float alto=-999,raio;
    public readonly Dictionary<string,PoseMedida> poses=new Dictionary<string,PoseMedida>();
    public float maiorPiso;
 }
 readonly Dictionary<string,MedidaLivro> medidasLivro=new Dictionary<string,MedidaLivro>();
 MedidaLivro medidaAtual;
 Vector3 baseLivro;
 float reducaoLivro=1;
 // Mede todas as poses da espécie, em metros no espaço do modelo, ignorando 0,5% de vértices soltos nas pontas.
 MedidaLivro MedirLivro(Inimigo a){
    if(medidasLivro.TryGetValue(a.e.modelo,out var salva))return salva;
    var m=new MedidaLivro();
    var malha=new Mesh();var xs=new List<float>();var ys=new List<float>();var zs=new List<float>();
    foreach(var (clipe,fase,vivo) in PosesDaEspecie(a.e)){
       if(!a.corpo.Amostrar(clipe,fase))continue;
       xs.Clear();ys.Clear();zs.Clear();
       foreach(var w in PontosDaPose(a,malha)){
          var p=a.t.InverseTransformPoint(w);xs.Add(p.x);ys.Add(p.y);zs.Add(p.z);
       }
       if(ys.Count==0)continue;
       var ax=xs.ToArray();var ay=ys.ToArray();var az=zs.ToArray();
       System.Array.Sort(ax);System.Array.Sort(ay);System.Array.Sort(az);
       float baixo=Enquadre.Percentil(ay,ay.Length,.005f),alto=Enquadre.Percentil(ay,ay.Length,.995f);
       // Centro horizontal da pose: o clipe pode deslocar a raiz, e isso não é tamanho do corpo.
       float cx=(Enquadre.Percentil(ax,ax.Length,.005f)+Enquadre.Percentil(ax,ax.Length,.995f))/2;
       float cz=(Enquadre.Percentil(az,az.Length,.005f)+Enquadre.Percentil(az,az.Length,.995f))/2;
       if(!m.poses.TryGetValue(clipe,out var pose)){pose=new PoseMedida();m.poses[clipe]=pose;}
       int f=Mathf.Clamp(Mathf.RoundToInt(fase*(fasesDoPiso-1)),0,fasesDoPiso-1);
       pose.baixo[f]=baixo;pose.cx[f]=cx;pose.cz[f]=cz;
       var distancias=new float[ax.Length];
       for(int k=0;k<ax.Length;k++){
          // Distância ao centro da pose; a lista de pontos tem a mesma ordem das listas originais.
          distancias[k]=Mathf.Sqrt((xs[k]-cx)*(xs[k]-cx)+(zs[k]-cz)*(zs[k]-cz));
       }
       System.Array.Sort(distancias);
       float levanta=Mathf.Max(0,-baixo);
       m.maiorPiso=Mathf.Max(m.maiorPiso,levanta);
       m.alto=Mathf.Max(m.alto,alto+levanta);
       m.raio=Mathf.Max(m.raio,Enquadre.Percentil(distancias,distancias.Length,.995f));
    }
    Destroy(malha);a.corpo.Restaurar();
    return medidasLivro[a.e.modelo]=m;
 }
 // Posiciona o corpo para a pose indicada: centrado na plataforma, com a base tocando o chão sem atravessá-lo,
 // em qualquer clipe e fase.
 void AplicarPose(Inimigo a,string clipe,float fase){
    var deslocamento=Vector3.zero;
    if(clipe!=null&&medidaAtual!=null&&medidaAtual.poses.TryGetValue(clipe,out var pose)){
       deslocamento=new Vector3(-Enquadre.Interpolar(pose.cx,fase),Enquadre.Piso(pose.baixo,fase),-Enquadre.Interpolar(pose.cz,fase));
    }
    a.t.GetChild(0).localPosition=baseLivro+deslocamento*reducaoLivro;
 }
 // O Modelo escala e aterra pela pose de bind. Aqui o conjunto das poses reais manda: encolhe se algo sai do quadro
 // e, pose a pose, levanta o que atravessaria a plataforma.
 void AjustarQuadro(Inimigo a){
    var m=medidaAtual=MedirLivro(a);
    float reducao=reducaoLivro=Enquadre.Reduzir(m.alto,m.raio);
    var suporte=a.t.GetChild(0);
    suporte.localPosition*=reducao;
    suporte.localScale*=reducao;
    baseLivro=suporte.localPosition;
    Debug.Log("ENQUADRE ajuste "+a.e.modelo+" redução "+reducao.ToString("0.00")+" (topo "+m.alto.ToString("0.00")+" raio "+m.raio.ToString("0.00")+" maior piso "+m.maiorPiso.ToString("0.00")+")");
 }
 // Confere no quadro real da câmera, sem usar as medidas do ajuste: nenhuma pose, em nenhum giro, sai da área do modelo
 // nem afunda na plataforma. Tolera 1% dos pontos por pose, para pontas soltas que não são o corpo.
 // Distância da câmera por criatura. O modelo não é encolhido: o Gelo ganha mais distância para caber com margem.
 static float RecuoDoLivro(Especie e){return e.modelo=="chefe_dragao_gelo"?6.7f:5.54f;}
 // Área do viewport onde o modelo pode aparecer: x à direita do painel, y acima da caixa de informação. O Gelo exige margem.
 static float[] LimitesDoLivro(Especie e){return e.modelo=="chefe_dragao_gelo"?new[]{.45f,.955f,.32f,.95f}:new[]{.41f,.995f,.29f,.985f};}
 string ConferirQuadroLivro(Inimigo a){
    var malha=new Mesh();var falhas=new HashSet<string>();
    float chao=centroEstudio.y-.03f;var giroOriginal=a.t.localRotation;
    var suporte=a.t.GetChild(0);
    var lim=LimitesDoLivro(a.e);var extremos=new[]{9f,-9f,9f,-9f};
    foreach(var (clipe,fase,vivo) in PosesDaEspecie(a.e)){
       if(!a.corpo.Amostrar(clipe,fase))continue;
       AplicarPose(a,clipe,fase);
       for(int g=0;g<8;g++){
          a.t.localRotation=Quaternion.Euler(0,g*45,0);
          int total=0,fora=0,fundo=0,esq=0,dir=0,sob=0,topo=0;
          foreach(var w in PontosDaPose(a,malha)){
             var vp=cam.WorldToViewportPoint(w);total++;
             extremos[0]=Mathf.Min(extremos[0],vp.x);extremos[1]=Mathf.Max(extremos[1],vp.x);extremos[2]=Mathf.Min(extremos[2],vp.y);extremos[3]=Mathf.Max(extremos[3],vp.y);
             bool e1=vp.x<lim[0],e2=vp.x>lim[1],e3=vp.y<lim[2],e4=vp.y>lim[3];
             if(e1||e2||e3||e4)fora++;
             if(e1)esq++;if(e2)dir++;if(e3)sob++;if(e4)topo++;
             if(w.y<chao)fundo++;
          }
          if(fora>total*.01f)falhas.Add("fora do quadro em "+clipe+" (giro "+g*90+", "+fora+"/"+total+": esq "+esq+" dir "+dir+" baixo "+sob+" cima "+topo+")");
          if(fundo>total*.01f)falhas.Add("abaixo da plataforma em "+clipe+" ("+fundo+"/"+total+")");
       }
    }
    Destroy(malha);a.t.localRotation=giroOriginal;suporte.localPosition=baseLivro;a.corpo.Restaurar();
    if(a.e.Dragao)Debug.Log("ENQUADRE margem "+a.e.modelo+" x "+extremos[0].ToString("0.000")+" a "+extremos[1].ToString("0.000")+" (limite "+lim[0]+" a "+lim[1]+"), y "+extremos[2].ToString("0.000")+" a "+extremos[3].ToString("0.000")+" (limite "+lim[2]+" a "+lim[3]+"), 8 giros");
    return falhas.Count==0?null:string.Join("; ",falhas);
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
    string clipeAtual=a.corpo.atual;
    AplicarPose(a,clipeAtual,clipeAtual!=null&&a.corpo.clipes.TryGetValue(clipeAtual,out var estado)?estado.normalizedTime:0);
 }
 void Folhear(){
    if(Input.GetKeyDown(KeyCode.Escape)){FecharBestiario();return;}
    if(Input.GetKeyDown(KeyCode.RightArrow))VerEspecie(pagina+1);
    if(Input.GetKeyDown(KeyCode.LeftArrow))VerEspecie(pagina-1);
    if(Input.GetMouseButton(1))giroPagina+=Input.GetAxisRaw("Mouse X")*4;
    ExibirExemplar(Time.unscaledDeltaTime*(lentoLivro?.5f:1));
    float recuo=RecuoDoLivro(exemplar.e);
    float lado=Mathf.Min(Screen.width/(float)Screen.height,16f/9f)*.117f;
    cam.fieldOfView=35;
    cam.transform.position=centroEstudio+new Vector3(-recuo*lado,.485f,-recuo);
    cam.transform.rotation=Quaternion.identity;
    if(emProva&&elevacaoProva!=0){
       // Só na prova: câmera em órbita, abaixo do modelo quando a elevação é positiva.
       var centro=centroEstudio+Vector3.up*.9f;float a=elevacaoProva*Mathf.Deg2Rad;
       var posicao=centro+new Vector3(0,-Mathf.Sin(a),-Mathf.Cos(a))*5.2f;
       var giroCamera=Quaternion.LookRotation(centro-posicao);
       // O mesmo deslocamento lateral da câmera normal deixa o modelo na área livre, à direita do painel.
       cam.transform.SetPositionAndRotation(posicao+giroCamera*Vector3.right*(-recuo*lado),giroCamera);
    }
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
