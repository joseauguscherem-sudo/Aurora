using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 int gruta=-1,entrada=-1,interacao=-1;
 readonly string[] nomesGruta={"Gruta do Âmbar","Galeria das Marés","Fenda de Brasa","Cripta Lunar"};
 readonly Color[] matizes={Cor("ffb440"),Cor("48ede0"),Cor("ff6552"),Cor("b095ff")};
 readonly Vector3 fundoGruta=new Vector3(0,-150,0);
 readonly Vector3[] pontosGruta=new Vector3[4];
 readonly Transform[] reliquias=new Transform[3];
 readonly HashSet<Vector2Int> salas=new HashSet<Vector2Int>();
 Transform caverna;
 void Portais(Transform raiz){
    for(int i=0;i<4;i++){
       Vector3 n=Norte(i*2);
       bocas[i]=n*153+Vector3.Cross(Vector3.up,n)*43;
       var portal=new GameObject(nomesGruta[i]).transform;portal.SetParent(raiz,false);
       portal.position=bocas[i];portal.forward=n;
       for(int j=-1;j<=1;j+=2){
          for(int k=0;k<3;k++){
             var bloco=Modelo("Rock_Medium_1",portal,4+k);
             bloco.localPosition=new Vector3(j*(4.7f+k),-.45f,k*2);
             bloco.localRotation=Quaternion.Euler(0,j*67+k*41,0);
          }
          var ombro=Modelo("Rock_Medium_1",portal,4.45f);
          ombro.localPosition=new Vector3(j*3.9f,2.45f,1.25f);
          ombro.localRotation=Quaternion.Euler(0,j*48,0);
          var gema=Forma(PrimitiveType.Cube,new Vector3(j*2.9f,0,-2),new Vector3(.92f,3,.92f),matizes[i],portal);
          gema.GetComponent<MeshFilter>().sharedMesh=Cristal();gema.localRotation=Quaternion.Euler(0,0,-18*j);
       }
       var teto=Modelo("Rock_Medium_1",portal,4.7f);
       teto.localPosition=new Vector3(0,4.5f,2);teto.localScale=new Vector3(1.6f,1,1.4f);
       Forma(PrimitiveType.Sphere,new Vector3(0,1.35f,1),new Vector3(9,8,.85f),Cor("100e1d"),portal);
       var sinal=Fita(portal,matizes[i],.28f,33);
       for(int k=0;k<=32;k++){
          float a=k*Mathf.PI/32;sinal.SetPosition(k,new Vector3(2.48f*Mathf.Cos(a),3.9f*Mathf.Sin(a),-.1f));
       }
    }
 }
 void DetectarPortal(Vector3 p){
    entrada=-1;
    float d=78;
    for(int i=0;i<4;i++){
       float r=(p-bocas[i]).magnitude;
       if(r<d){d=r;entrada=i;}
    }
    if(d<5)acao="Entrar • "+nomesGruta[entrada];
 }
 void IndicarGruta(){
    if(entrada<0)return;
    var v=bocas[entrada]-jogador.position;
    float a=Vector3.SignedAngle(jogador.forward,v,Vector3.up);
    string lado=Mathf.Abs(a)<16?"Em frente":Mathf.Abs(a)>153?"Atrás":a<0?"Esquerda":"Direita";
    Caixa(24,281,328,35,fundo);
    Texto(37,285,nomesGruta[entrada]+"   •   "+lado+"   "+Mathf.RoundToInt(v.magnitude)+" m",14,ouro);
 }
 void AbrirGruta(int id){
    foreach(var a in inimigos)if(a.impacto>0)InterromperRival(a,.42f);
    gruta=id;montado=false;Vestir();sessaoVisual++;esquiva=0;pertoDragao=false;
    acao="";interacao=-1;entrada=-1;
    caverna=new GameObject(nomesGruta[id]).transform;caverna.position=fundoGruta;
    salas.Clear();
    int fim=5+id;
    for(int z=0;z<=fim;z++)salas.Add(new Vector2Int(0,z));
    for(int j=0;j<2;j++){
       int lado=j*2-1,z=j==0?1+id%2:fim-2;
       int tam=2+(id+j)%2;
       for(int k=1;k<=tam;k++)salas.Add(new Vector2Int(lado*k,z));
       pontosGruta[j]=new Vector3(10*lado*tam,0,z*10);
    }
    pontosGruta[2]=Vector3.forward*fim*10;pontosGruta[3]=Vector3.back*3;
    var rng=new System.Random(671+id);
    var pedra=Cor("94897a");var tom=matizes[id];
    foreach(var q in salas){
       var b=new Vector3(10*q.x,0,10*q.y);
       Forma(PrimitiveType.Cube,b-Vector3.up*.52f,new Vector3(10.02f,1,10.02f),pedra,caverna);
       Forma(PrimitiveType.Cube,b+Vector3.up*8,new Vector3(10.04f,1.2f,10.04f),pedra,caverna);
       for(int k=0;k<4;k++){
          var lado=new Vector2Int(k==0?1:k==1?-1:0,k==2?1:k==3?-1:0);
          if(salas.Contains(q+lado))continue;
          var n=new Vector3(lado.x,0,lado.y);var l=Vector3.Cross(Vector3.up,n);
          var parede=Forma(PrimitiveType.Cube,b+n*5.35f+Vector3.up*3.6f,new Vector3(10.5f,8,1),pedra,caverna);
          parede.forward=n;
          for(int m=-2;m<=2;m++){
             var p=b+n*4.8f+l*m*2;
             var rocha=Forma(PrimitiveType.Cube,p+Vector3.up*3.5f,new Vector3(2.4f,8,1.4f),pedra,caverna);
             rocha.rotation=Quaternion.LookRotation(n)*Quaternion.Euler(rng.Next(-6,7),rng.Next(-18,19),rng.Next(-7,8));
             var ponta=Forma(PrimitiveType.Cube,p-n*1.1f+Vector3.up*7.6f,new Vector3(1.3f,rng.Next(2,5),1.3f),pedra,caverna);
             ponta.GetComponent<MeshFilter>().sharedMesh=Cristal();ponta.up=Vector3.down;
          }
          var cristal=Forma(PrimitiveType.Cube,b+n*3.45f+l*2,new Vector3(1,2.5f,1),tom,caverna);
          cristal.GetComponent<MeshFilter>().sharedMesh=Cristal();cristal.up=Vector3.up-n*.34f;
       }
       var luz=new GameObject("Luz mineral").AddComponent<Light>();luz.transform.SetParent(caverna,false);
       luz.transform.localPosition=b+Vector3.up*3;luz.range=12;luz.color=Color.Lerp(tom,Color.white,.22f);luz.intensity=8;
    }
    for(int k=0;k<3;k++){
       var p=pontosGruta[k];
       Forma(PrimitiveType.Cylinder,p+Vector3.up*.48f,new Vector3(1.9f,1,1.9f),pedra,caverna);
       var r=reliquias[k]=Forma(PrimitiveType.Cube,p+Vector3.up*1.95f,Vector3.one*(k==2?1.27f:.85f),k==2?ouro:tom,caverna);
       r.rotation=Quaternion.Euler(45,30,45);
       r.gameObject.SetActive(!h.Coletou(id,k));
       var anel=Fita(caverna,k==2?ouro:tom,.35f,49);
       for(int j=0;j<=48;j++)anel.SetPosition(j,p+Vector3.up*1.12f+Quaternion.Euler(0,j*7.5f,0)*Vector3.forward*1.48f);
    }
    var saida=Fita(caverna,Color.white,.44f,33);
    for(int k=0;k<=32;k++){
       float a=k*Mathf.PI/32;
       saida.SetPosition(k,new Vector3(2.1f*Mathf.Cos(a),4*Mathf.Sin(a),-3.25f));
    }
    jogador.position=fundoGruta+Vector3.forward*2;yaw=0;pitch=14;sol.enabled=false;
    cam.transform.position=fundoGruta+new Vector3(0,2.8f,-1);
    Aviso(nomesGruta[id]+" • Procure os dois selos nas laterais");
 }
 void FecharGruta(){
    if(gruta<0)return;
    jogador.position=bocas[gruta]-Norte(gruta*2)*6;
    yaw=180+90*gruta;gruta=-1;sol.enabled=true;acao="";
    Destroy(caverna.gameObject);
    cam.transform.position=jogador.position+Vector3.up*3;
 }
 bool Dentro(Vector3 p){
    var v=p-fundoGruta;
    return salas.Contains(new Vector2Int(Mathf.RoundToInt(v.x/10),Mathf.RoundToInt(v.z/10)));
 }
 bool Cabe(Vector3 p,float raio){
    for(int i=0;i<8;i++)if(!Dentro(p+Norte(i)*raio))return false;
    return true;
 }
 Vector3 CaminharGruta(Vector3 p,Vector3 delta){
    var x=p+Vector3.right*delta.x;if(Cabe(x,1.55f))p=x;
    var z=p+Vector3.forward*delta.z;if(Cabe(z,1.55f))p=z;
    return p;
 }
 void AcionarGruta(){
    if(interacao<0)return;
    if(interacao==3){FecharGruta();return;}
    if(!h.Coletar(gruta,interacao)){Aviso("Encontre os dois selos primeiro");return;}
    reliquias[interacao].gameObject.SetActive(false);Som("nivel");
    Aviso(interacao==2?"Relíquia recuperada • +80 moedas e +4 minérios":"Selo ativado");
    Salvar();
 }
 void Galeria(){
    acao="";interacao=-1;
    for(int k=0;k<4;k++){
       if(k<3){reliquias[k].Rotate(0,60*Time.deltaTime,0,Space.World);if(h.Coletou(gruta,k))continue;}
       if((jogador.position-fundoGruta-pontosGruta[k]).magnitude>3.6f)continue;
       interacao=k;acao=k==3?"Voltar à superfície":k==2?"Recuperar relíquia":"Ativar selo";break;
    }
    if(Input.GetKeyDown(KeyCode.T))AcionarGruta();
 }
 void PainelGruta(){
    Caixa(24,140,328,98,fundo);
    int total=(h.Coletou(gruta,0)?1:0)+(h.Coletou(gruta,1)?1:0);
    Texto(36,147,"Selos   "+total+"/2   •   "+(h.Coletou(gruta,2)?"Relíquia obtida":"Relíquia no fundo"),16,ouro);
    Texto(36,179,total<2?"Explore as galerias laterais":h.Coletou(gruta,2)?"Retorne ao arco branco":"Siga até o altar dourado",14,claro);
    var v=fundoGruta+pontosGruta[3]-jogador.position;
    float a=Vector3.SignedAngle(jogador.forward,v,Vector3.up);
    Texto(36,204,"Saída   •   "+(Mathf.Abs(a)>145?"Atrás":Mathf.Abs(a)<20?"Em frente":a<0?"Esquerda":"Direita")+"   "+Mathf.RoundToInt(v.magnitude)+" m",14,claro);
    if(acao!=""){Caixa(407,562,470,42,fundo);Texto(425,567,"T    "+acao,16,ouro);}
 }
}
}
