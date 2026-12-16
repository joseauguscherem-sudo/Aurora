using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
// Estado da fúria do Dragão de Gelo, "Catedral de Geada". Uma passagem por luta.
public sealed class Catedral {
 public int fase;                                   // 0 voo, 1 finca, 2 sobe, 3 marca, 4 recupera
 public float inicio,duracaoVoo,yaw,pitch,rolagem,impactoEm;
 public Vector3 origem,controle,pouso;
 public Muralha muro;
 public bool caiu;
}
public partial class Jogo {
 public const float TempoFinca=1.7f,TempoSobe=1.1f,TempoMarca=2.2f,TempoRecupera=3.8f,InicioBaixa=1.8f,TempoBaixa=1.2f;
 Muralha muralhaAtiva;
 Transform raizGelo;
 readonly List<Transform> blocosGelo=new List<Transform>();
 readonly List<Transform> espinhosGelo=new List<Transform>();
 readonly List<Transform> lascasGelo=new List<Transform>();
 int catedraisIniciadas,furiasDisparadas;
 Vector3 PivoDoDragao{get{return Vector3.up*2.8f;}}
 // Destrói tudo: peças, linhas, poeira e gelo caído. A colisão some no mesmo quadro porque vive na mesma referência.
 void LimparMuralha(){
    muralhaAtiva=null;
    if(raizGelo)Destroy(raizGelo.gameObject);
    raizGelo=null;blocosGelo.Clear();espinhosGelo.Clear();lascasGelo.Clear();
 }
 bool PontoLivreGelo(float x,float z,float alturaBase,float tolerancia=1.3f){
    var p=new Vector3(x,0,z);
    if(gruta>=0||p.magnitude>430)return false;
    var l=Livre(p);
    if((new Vector3(l.x,0,l.z)-p).sqrMagnitude>.04f)return false;
    if(Margem(p)<6||Ponte(p))return false;
    return Mathf.Abs(Altura(p)-alturaBase)<tolerancia;
 }
 void IniciarCatedral(Inimigo a){
    a.catedralFeita=true;
    if(treino||gruta>=0)return;
    var heroi=jogador.position;
    var dir=Vector3.ProjectOnPlane(a.t.position-heroi,Vector3.up);
    if(dir.sqrMagnitude<1)dir=-jogador.forward;
    dir.Normalize();
    Muralha m=null;Vector3 pouso=Vector3.zero;
    foreach(float distancia in new[]{14f,12.5f,11f}){
       pouso=Chao(heroi+dir*distancia);float baseY=pouso.y;
       m=Muralha.Montar(pouso.x,pouso.z,heroi.x,heroi.z,11,(x,z)=>PontoLivreGelo(x,z,baseY));
       if(m!=null)break;
    }
    if(m==null){Debug.LogWarning("Catedral de Geada sem espaço: a fúria segue o padrão");return;}
    var origem=a.t.position;
    var meio=(origem+pouso)/2;var lado=Vector3.Cross(Vector3.up,pouso-origem).normalized;
    float comprimento=Vector3.Distance(origem,pouso);
    // O controle afasta a curva do caminho reto: curva larga, não linha reta.
    var controle=meio+lado*Mathf.Min(10,comprimento*.4f)*(a.memoria.id%2==0?1:-1);
    float yaw0=a.t.eulerAngles.y;
    a.cat=new Catedral{fase=0,inicio=tempo,origem=origem,controle=controle,pouso=pouso,duracaoVoo=Mathf.Clamp((comprimento+8)/8f,1.6f,3.8f),yaw=yaw0};
    catedraisIniciadas++;
    Som("rosnado");SomGerado("raspar",.55f);
    Aviso("Fúria • Catedral de Geada");
 }
 static Vector3 Curva(Vector3 a,Vector3 c,Vector3 b,float t){return (1-t)*(1-t)*a+2*(1-t)*t*c+t*t*b;}
 static Vector3 Tangente(Vector3 a,Vector3 c,Vector3 b,float t){return 2*(1-t)*(c-a)+2*t*(b-c);}
 void PosarDragao(Inimigo a,Vector3 chao,float altura,float yaw,float pitch,float rolagem){
    var rot=Quaternion.Euler(pitch,yaw,rolagem);
    a.t.rotation=rot;
    a.t.position=chao+Vector3.up*altura+PivoDoDragao-rot*PivoDoDragao;
 }
 // Um quadro da sequência. Devolve verdadeiro se o herói morreu e a luta foi reiniciada.
 bool AtualizarCatedral(Inimigo a,float dt){
    var c=a.cat;float t=tempo-c.inicio;
    var heroi=jogador.position;
    float paraHeroi=Mathf.Atan2(heroi.x-a.t.position.x,heroi.z-a.t.position.z)*Mathf.Rad2Deg;
    switch(c.fase){
    case 0:{
       float u=Mathf.Clamp01(t/c.duracaoVoo),e=Mathf.SmoothStep(0,1,u);
       var p=Curva(c.origem,c.controle,c.pouso,e);
       var tg=Tangente(c.origem,c.controle,c.pouso,Mathf.Max(.02f,e));tg.y=0;
       // A cabeça aponta primeiro e gira devagar; o tronco inclina para dentro da curva.
       float alvoYaw=tg.sqrMagnitude>.0001f?Mathf.Atan2(tg.x,tg.z)*Mathf.Rad2Deg:c.yaw;
       float antes=c.yaw;c.yaw=Mathf.MoveTowardsAngle(c.yaw,alvoYaw,dt*75);
       float giro=Mathf.DeltaAngle(antes,c.yaw)/Mathf.Max(dt,.0001f);
       c.rolagem=Mathf.Lerp(c.rolagem,Mathf.Clamp(-giro*.2f,-18,18),dt*3);
       float subida=Mathf.SmoothStep(0,1,u/.15f),descida=1-Mathf.SmoothStep(0,1,(u-.6f)/.4f);
       float altura=2.2f*subida*descida;
       // Voo baixo e pesado: nariz um pouco para baixo; no fim as asas freiam e o nariz sobe.
       float freio=Mathf.SmoothStep(0,1,(u-.7f)/.3f);
       c.pitch=Mathf.MoveTowards(c.pitch,Mathf.Lerp(5,-24,freio),dt*60);
       PosarDragao(a,Chao(p),altura,c.yaw,c.pitch,c.rolagem);
       a.corpo.Andar(8,dt);
       if(u>=1){
          Explodir(c.pouso+Vector3.up*.4f,Cor("cfeaff"),1.5f,2);Som("explosao",.5f);SomGerado("gelo_cai",.7f);
          c.fase=1;c.inicio=tempo;
          c.muro=Muralha.Montar(c.pouso.x,c.pouso.z,heroi.x,heroi.z,11,(x,z)=>PontoLivreGelo(x,z,c.pouso.y));
          if(c.muro==null){a.cat=null;a.t.position=Chao(c.pouso);a.t.rotation=Quaternion.Euler(0,c.yaw,0);return false;}
          DesenharPegadaDaMuralha(c.muro);SomGerado("rachar",.6f);
       }
       break;}
    case 1:{
       c.yaw=Mathf.MoveTowardsAngle(c.yaw,paraHeroi,dt*80);
       // Ergue o peito e finca as garras; a geada já mostra no chão onde a muralha vai subir.
       float ergue=Mathf.SmoothStep(0,1,t/.9f);
       c.pitch=Mathf.MoveTowards(c.pitch,-12*ergue,dt*40);
       c.rolagem=Mathf.Lerp(c.rolagem,0,dt*6);
       PosarDragao(a,c.pouso,0,c.yaw,c.pitch,c.rolagem);
       a.corpo.Mostrar("Dragon_Attack2",.22f+.2f*ergue);
       if(t>=TempoFinca){
          c.fase=2;c.inicio=tempo;
          // A muralha encolhe, nunca empurra: peça que ficaria em cima do herói não nasce.
          c.muro.OmitirPerto(heroi.x,heroi.z,.95f);
          CriarBlocosDeGelo(c.muro);muralhaAtiva=c.muro;
          Som("explosao",.35f);SomGerado("muralha",.7f);
       }
       break;}
    case 2:{
       c.yaw=Mathf.MoveTowardsAngle(c.yaw,paraHeroi,dt*60);
       PosarDragao(a,c.pouso,0,c.yaw,c.pitch,0);
       a.corpo.Mostrar("Dragon_Attack2",.42f);
       float s=Mathf.SmoothStep(0,1,t/TempoSobe);
       for(int i=0;i<c.muro.Pecas;i++)c.muro.altura[i]=s;
       AplicarAlturaDoGelo(s);
       if(t>=TempoSobe){c.fase=3;c.inicio=tempo;IniciarMarcaDoCorredor(a,c);}
       break;}
    case 3:{
       c.yaw=Mathf.MoveTowardsAngle(c.yaw,paraHeroi,dt*40);
       PosarDragao(a,c.pouso,0,c.yaw,c.pitch,0);
       AnimarLascas();
       if(ExecutarAtaque(a))return true;
       if(a.impacto<=0){
          // O gelo caiu: o golpe real foi resolvido por ExecutarAtaque, com a mesma regra de todos os outros.
          c.fase=4;c.inicio=tempo;c.caiu=true;
          CriarEspinhosDeGelo(c.muro);
          Som("explosao",.7f);SomGerado("gelo_cai",.9f);
       }
       break;}
    case 4:{
       c.yaw=Mathf.MoveTowardsAngle(c.yaw,paraHeroi,dt*25);
       float afunda=-.28f*Mathf.SmoothStep(0,1,t/.3f)*(1-Mathf.SmoothStep(0,1,(t-2.6f)/1.2f));
       float tremor=2.2f*Mathf.Sin(t*15)*Mathf.Clamp01(1-t/TempoRecupera);
       c.pitch=Mathf.MoveTowards(c.pitch,5*Mathf.Clamp01(1-t/2f),dt*25);
       PosarDragao(a,c.pouso,afunda,c.yaw,c.pitch,tremor);
       // Arranca as garras do chão devagar: a pose de impacto esticada ao longo de toda a recuperação.
       a.corpo.Mostrar("Dragon_Hit",Mathf.Clamp01(t/TempoRecupera));
       float baixa=1-Mathf.SmoothStep(0,1,(t-InicioBaixa)/TempoBaixa);
       if(t>InicioBaixa){
          for(int i=0;i<c.muro.Pecas;i++)c.muro.altura[i]=baixa;
          AplicarAlturaDoGelo(baixa);
       }
       if(t>=TempoRecupera){
          LimparMuralha();
          a.cat=null;a.proximo=tempo+1.5f;a.alerta=tempo+7;a.fimRetorno=0;
          a.corpo.atual=null;a.corpo.Mostrar(a.corpo.perfil.descanso,0);
          a.t.position=Chao(c.pouso);a.t.rotation=Quaternion.Euler(0,c.yaw,0);
       }
       break;}
    }
    return false;
 }
 sealed class OssosDragao{public Transform[] sup=new Transform[4],inf=new Transform[4];public Transform asaD,asaE;}
 readonly Dictionary<Inimigo,OssosDragao> ossosDoDragao=new Dictionary<Inimigo,OssosDragao>();
 OssosDragao OssosDe(Inimigo a){
    OssosDragao o;
    if(ossosDoDragao.TryGetValue(a,out o)&&o.sup[0])return o;
    o=new OssosDragao();
    var nomes=new[]{"pata_fd_","pata_fe_","pata_td_","pata_te_"};
    foreach(var osso in a.t.GetComponentsInChildren<Transform>(true)){
       for(int i=0;i<4;i++){if(osso.name==nomes[i]+"1")o.sup[i]=osso;if(osso.name==nomes[i]+"2")o.inf[i]=osso;}
       if(osso.name=="asa_d_1")o.asaD=osso;if(osso.name=="asa_e_1")o.asaE=osso;
    }
    ossosDoDragao[a]=o;return o;
 }
 // Gira o osso em torno do eixo, no sentido em que a ponta estimada sobe, e devolve o sinal escolhido.
 static void Recolher(Transform osso,Transform referencia,Vector3 eixo,float graus){
    if(!osso||!referencia||Mathf.Abs(graus)<.01f)return;
    var pivo=osso.position;
    var ponta=referencia.position+(referencia.position-pivo)*.0f;
    // Ponta estimada: o osso seguinte se existir, senão o prolongamento do segmento.
    Vector3 PontaEstimada(){return osso.childCount>0?osso.GetChild(0).position:pivo+(pivo-osso.parent.position);}
    float antes=PontaEstimada().y;
    osso.RotateAround(pivo,eixo,6);float depois=PontaEstimada().y;osso.RotateAround(pivo,eixo,-6);
    float sinal=depois>antes?1:-1;
    osso.RotateAround(pivo,eixo,sinal*graus);
 }
 // Voo baixo: patas recolhidas sob o peito e junto ao corpo, e um movimento próprio em cada asa. Estende as patas para pousar.
 void PosturaDoDragao(){
    foreach(var a in inimigos){
       if(a.cat==null||a.cat.fase!=0||!a.t)continue;
       var o=OssosDe(a);
       float u=Mathf.Clamp01((tempo-a.cat.inicio)/a.cat.duracaoVoo);
       float recolhe=Mathf.SmoothStep(0,1,u/.15f)*(1-Mathf.SmoothStep(0,1,(u-.68f)/.24f));
       var lateral=a.t.right;
       for(int i=0;i<4;i++){
          bool dianteira=i<2;
          Recolher(o.sup[i],o.inf[i],lateral,(dianteira?58:42)*recolhe);
          Recolher(o.inf[i],o.inf[i],lateral,(dianteira?85:70)*recolhe);
       }
       // Cada asa com seu próprio balanço, fora de fase com a outra.
       var frente=a.t.forward;
       if(o.asaD)o.asaD.RotateAround(o.asaD.position,frente,7*Mathf.Sin(tempo*3.1f)*recolhe);
       if(o.asaE)o.asaE.RotateAround(o.asaE.position,frente,7*Mathf.Sin(tempo*3.1f+1.7f)*recolhe);
    }
 } Transform Raiz(){
    if(!raizGelo)raizGelo=new GameObject("Catedral de Geada").transform;
    return raizGelo;
 }
 LineRenderer LinhaDeChao(Color cor,float largura,params Vector3[] pontos){
    var r=Fita(Raiz(),cor,largura,pontos.Length);
    r.useWorldSpace=true;
    for(int i=0;i<pontos.Length;i++)r.SetPosition(i,Chao(pontos[i])+Vector3.up*.1f);
    return r;
 }
 // Contorno de cada bloco no chão, antes de qualquer colisão.
 void DesenharPegadaDaMuralha(Muralha m){
    var cor=Cor("a8ecff");
    for(int i=0;i<m.Pecas;i++){
       float x0,z0,x1,z1,x2,z2,x3,z3;
       float e=Muralha.Espessura/2;
       m.Ponto(m.de[i],-e,out x0,out z0);m.Ponto(m.ate[i],-e,out x1,out z1);
       m.Ponto(m.ate[i],e,out x2,out z2);m.Ponto(m.de[i],e,out x3,out z3);
       // Mancha de geada preenchida: a leitura à distância não depende só do contorno.
       float mx,mz;m.Ponto((m.de[i]+m.ate[i])/2,0,out mx,out mz);
       var mancha=Forma(PrimitiveType.Cube,Chao(new Vector3(mx,0,mz))+Vector3.up*.05f,new Vector3(m.ate[i]-m.de[i]+.6f,.06f,Muralha.Espessura+1.4f),Cor("d9f4ff"),Raiz());
       mancha.rotation=Quaternion.LookRotation(new Vector3(m.ax,0,m.az));mancha.name="Geada no chão "+i;
       LinhaDeChao(cor,.4f,new Vector3(x0,0,z0),new Vector3(x1,0,z1),new Vector3(x2,0,z2),new Vector3(x3,0,z3),new Vector3(x0,0,z0));
       // Rachaduras que saem do contorno: o aviso não depende só da cor.
       for(int k=0;k<3;k++){
          float u=Mathf.Lerp(m.de[i],m.ate[i],(k+1)/4f);float x,z,fx,fz;
          m.Ponto(u,e,out x,out z);m.Ponto(u+.5f*(k-1),e+1.4f+k*.35f,out fx,out fz);
          LinhaDeChao(cor,.14f,new Vector3(x,0,z),new Vector3(fx,0,fz));
       }
    }
 }
 void CriarBlocosDeGelo(Muralha m){
    var raiz=Raiz();
    for(int i=0;i<m.Pecas;i++){
       if(!m.viva[i])continue;
       float cx,cz;m.Ponto((m.de[i]+m.ate[i])/2,0,out cx,out cz);
       var bloco=new GameObject("Bloco de gelo "+i).transform;bloco.SetParent(raiz,false);
       bloco.position=Chao(new Vector3(cx,0,cz))-Vector3.up*.3f;
       bloco.rotation=Quaternion.LookRotation(new Vector3(m.ax,0,m.az));
       float comprimento=m.ate[i]-m.de[i];
       Forma(PrimitiveType.Cube,Vector3.up*Muralha.Altura/2,new Vector3(comprimento,Muralha.Altura,Muralha.Espessura),Cor("6fc4ee"),bloco);
       // Pontas e dentes na crista, para parecer geada e não uma caixa.
       int pontas=Mathf.Max(2,Mathf.RoundToInt(comprimento/1.6f));
       for(int k=0;k<pontas;k++){
          float f=(k+.5f)/pontas-.5f;
          var ponta=Forma(PrimitiveType.Cube,new Vector3(f*comprimento,Muralha.Altura+.5f+(k%2)*.4f,0),new Vector3(.7f,1.8f+(k%3)*.5f,.7f),Cor("a6defa"),bloco);
          ponta.localRotation=Quaternion.Euler(0,k*37,4+k%3*3);
       }
       bloco.localScale=new Vector3(1,.001f,1);
       blocosGelo.Add(bloco);
    }
 }
 void AplicarAlturaDoGelo(float f){
    foreach(var b in blocosGelo)if(b)b.localScale=new Vector3(1,Mathf.Max(.001f,f),1);
    foreach(var e in espinhosGelo)if(e)e.localScale=new Vector3(1,Mathf.Max(.001f,f),1);
 }
 void IniciarMarcaDoCorredor(Inimigo a,Catedral c){
    var heroi=jogador.position;
    float u,v;c.muro.Local(heroi.x,heroi.z,out u,out v);
    // O gelo vai para o corredor do lado em que o herói está agora. Depois de marcado, não muda.
    c.muro.perigo=u>=0?1:0;
    float x0,z0,x1,z1,raio;c.muro.Corredor(c.muro.perigo,out x0,out z0,out x1,out z1,out raio);
    var dec=new Decisao(Instinto.Gelo,a.memoria,8,0,1,true,true,0);
    dec.linha=true;dec.raio=raio;dec.atraso=TempoMarca;
    a.golpe=dec;
    a.corpo.perfil=GestosDaEspecie.Escolher(a.e,true,0);
    a.origem=Chao(new Vector3(x0,0,z0));a.alvo=Chao(new Vector3(x1,0,z1));
    a.jaAcertou=false;a.impacto=tempo+TempoMarca;
    a.marca=Avisar(a.origem,a.alvo,raio,true);
    // Rachaduras e poeira dentro do corredor marcado.
    for(int k=0;k<3;k++){
       var pontos=new Vector3[7];
       for(int j=0;j<7;j++){
          float lat=(k-1)*1.15f+Mathf.Sin(k*7+j*3.1f)*.45f,prof=Mathf.Lerp(-Muralha.ProfundidadeCorredor+.4f,Muralha.ProfundidadeCorredor-.4f,j/6f);
          float px,pz;c.muro.Ponto(c.muro.CentroDoCorredor(c.muro.perigo)+lat,prof,out px,out pz);
          pontos[j]=new Vector3(px,0,pz);
       }
       LinhaDeChao(Cor("e6f7ff"),.13f,pontos);
    }
    lascasGelo.Clear();
    for(int k=0;k<16;k++){
       var lasca=Forma(PrimitiveType.Cube,Vector3.zero,Vector3.one*(.14f+(k%4)*.05f),Cor("d2ecfa"),Raiz());
       lasca.name="Lasca "+k;lascasGelo.Add(lasca);
    }
    AnimarLascas();
    SomGerado("rachar",.7f);
 }
 // Poeira e lascas caem em ciclos sobre o corredor marcado.
 void AnimarLascas(){
    if(lascasGelo.Count==0||muralhaAtiva==null)return;
    var m=muralhaAtiva;
    for(int k=0;k<lascasGelo.Count;k++){
       var l=lascasGelo[k];if(!l)continue;
       float ciclo=Mathf.Repeat(tempo*(2.2f+(k%3)*.5f)+k*.37f,1);
       float lat=Mathf.Sin(k*12.9898f)*Muralha.LarguraCorredor/2*.9f,prof=Mathf.Sin(k*78.233f)*Muralha.ProfundidadeCorredor*.9f;
       float x,z;m.Ponto(m.CentroDoCorredor(m.perigo)+lat,prof,out x,out z);
       l.position=Chao(new Vector3(x,0,z))+Vector3.up*Mathf.Lerp(7,.1f,ciclo*ciclo);
       l.rotation=Quaternion.Euler(ciclo*200+k*30,ciclo*140,k*20);
    }
 }
 void CriarEspinhosDeGelo(Muralha m){
    var raiz=Raiz();
    for(int k=0;k<7;k++){
       float lat=Mathf.Sin(k*9.17f)*Muralha.LarguraCorredor/2*.8f,prof=Mathf.Lerp(-3.4f,3.4f,k/6f);
       float x,z;m.Ponto(m.CentroDoCorredor(m.perigo)+lat,prof,out x,out z);
       var espinho=new GameObject("Gelo caído "+k).transform;espinho.SetParent(raiz,false);
       espinho.position=Chao(new Vector3(x,0,z))-Vector3.up*.2f;
       var corpo=Forma(PrimitiveType.Cube,Vector3.up*(1.2f+(k%3)*.5f),new Vector3(.6f,2.4f+(k%3)*1f,.6f),Cor("cdeeff"),espinho);
       corpo.localRotation=Quaternion.Euler((k%2==0?1:-1)*(8+k%3*5),k*50,(k%2==0?-1:1)*(6+k%4*4));
       espinhosGelo.Add(espinho);
    }
    foreach(var l in lascasGelo)if(l)Destroy(l.gameObject);
    lascasGelo.Clear();
 }
 // Sons de gelo e peso gerados por código: ruído filtrado com envelope. Não há asset de áudio novo.
 readonly Dictionary<string,AudioClip> sonsGerados=new Dictionary<string,AudioClip>();
 AudioClip SomDoGelo(string nome){
    AudioClip clip;
    if(sonsGerados.TryGetValue(nome,out clip))return clip;
    const int taxa=22050;
    float duracao=nome=="raspar"?1.8f:nome=="muralha"?1.4f:nome=="rachar"?.7f:1f;
    int n=(int)(taxa*duracao);var d=new float[n];var rng=new System.Random(nome.Length*7919);
    float passa=0,pulso=0;
    for(int i=0;i<n;i++){
       float t=i/(float)n,s=i/(float)taxa;float ruido=(float)(rng.NextDouble()*2-1);
       if(nome=="raspar"){passa+=(ruido-passa)*.035f;d[i]=passa*3.4f*Mathf.Sin(Mathf.PI*t)*(.7f+.3f*Mathf.Sin(s*52));}
       else if(nome=="muralha"){passa+=(ruido-passa)*.02f;d[i]=(passa*3.2f+Mathf.Sin(2*Mathf.PI*(34+t*20)*s)*.5f)*Mathf.Min(1,t*5)*(1-t*.6f)*.8f;}
       else if(nome=="rachar"){if(rng.NextDouble()<.0022)pulso=1;pulso*=.9925f;d[i]=ruido*pulso*.9f;}
       else{d[i]=(Mathf.Sin(2*Mathf.PI*52*s)*Mathf.Exp(-s*6)+ruido*Mathf.Exp(-s*10)*.55f)*.9f;}
    }
    clip=AudioClip.Create("gelo-"+nome,n,1,taxa,false);clip.SetData(d,0);
    sonsGerados[nome]=clip;return clip;
 }
 void SomGerado(string nome,float ganho=.6f){if(audioJogo)audioJogo.PlayOneShot(SomDoGelo(nome),ganho);}
}
}
