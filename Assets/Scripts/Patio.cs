using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 bool treino,bloqueia;
 int fase,combo;
 float contra,defesa,ultimoCorte;
 readonly string[] dicas={
 "Segure o botão direito para defender. Bloqueie no instante do golpe e use Q.",
 "Mire com o botão direito. Acerte o javali durante o aviso para interromper.",
 "Q congela o avanço. Seus feitiços queimam os inimigos.",
 "Q atravessa o alvo em um passo de sombra. Ataques rápidos de perto.",
 "Q reforça a barreira. Use E para recuperar vida.",
 "Q chama um aliado temporário para atacar o alvo."};
 readonly string[] desafios={"Derrube o alvo imóvel","Vença o lobo","Interrompa ou evite a investida","Derrote a dupla","Treino concluído"};
 void SairPatio(){
    LimparVasos();treino=false;foreach(var a in inimigos){if(a.marca)Destroy(a.marca.gameObject);Destroy(a.t.gameObject);}
    inimigos=new List<Inimigo>();destino.gameObject.SetActive(true);avisoAte=0;
 }
 void MontarPatio(){
    SairPatio();treino=true;MontarVasos();fase=0;destino.gameObject.SetActive(false);GerarDesafio();
 }
 void GerarDesafio(){
    jogador.position=Vector3.back*5;yaw=0;pitch=16;vida=MaxVida;espera=new float[5];contra=defesa=combo=0;
    if(fase>=4)return;
    for(int i=0;i<(fase==3?2:1);i++){
       var e=Especie.Lista[fase==0?2:fase==2?1:i==0?0:2];
       Vector3 p=new Vector3(fase==3?(i==0?-2:2):0,0,fase==0?-2:3);
       var a=new Inimigo{e=e,nivel=1,hp=65,max=65,memoria=new Rival{id=i},casa=p,t=Modelo(e.modelo,null,e.altura),proximo=tempo+1};
       a.t.position=p;a.t.forward=Vector3.back;Animar(a.t,"Idle");inimigos.Add(a);
    }
 }
 void Etapa(){
    foreach(var a in inimigos)if(a.hp>0)return;
    fase++;Som("nivel");
    var anterior=inimigos;inimigos=new List<Inimigo>();
    foreach(var b in anterior)Destroy(b.t.gameObject);
    GerarDesafio();
 }
 void TrocarTreino(){h.Escolher((F+1)%6*5);Entrar(slot,h);}
 void Confirmar(){
    if(!h.Fixar())return;
    if(!emProva)PlayerPrefs.SetInt("patioConcluido",1);
    SairPatio();Entrar(slot,h);
 }
 void Especial(float dt){
    bloqueia=!salto.Ativo&&F==0&&Input.GetMouseButton(1)&&energia>2&&!montado;
    if(bloqueia&&Input.GetMouseButtonDown(1))defesa=tempo+.32f;
    cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,F==1&&Input.GetMouseButton(1)?39:59,dt*10);
 }
 bool Defender(Inimigo a){
    if(!bloqueia||Vector3.Dot(jogador.forward,(a.origem-jogador.position).normalized)<0)return false;
    bool perfeito=tempo<=defesa;energia=Mathf.Max(0,energia-(perfeito?4:24));contra=tempo+(perfeito?2:1);
    espera[1]=0;Som("garra");Explodir(jogador.position+jogador.forward+Vector3.up,tons[0],1.4f,0);
    Aviso(perfeito?"Defesa perfeita!  Q  •  Contra-ataque":"Bloqueio  •  Q para revidar");return true;
 }
 readonly List<Transform> vasos=new List<Transform>();
 void LimparVasos(){foreach(var t in vasos)if(t)Destroy(t.gameObject);vasos.Clear();}
 void MontarVasos(){
    for(int i=0;i<8;i++){
       var p=new Vector3(i<4?-5:5,0,(i%4)*3-4);
       var t=new GameObject("Vaso de treino").transform;t.position=p;
       Forma(PrimitiveType.Sphere,Vector3.up*.42f,new Vector3(.75f,.96f,.75f),Cor("b76235"),t);
       Forma(PrimitiveType.Cylinder,Vector3.up*.82f,new Vector3(.49f,.07f,.49f),Cor("7c3a27"),t);
       Forma(PrimitiveType.Cylinder,Vector3.up*.9f,new Vector3(.37f,.01f,.37f),Cor("39231b"),t);
       vasos.Add(t);
    }
 }
 void QuebrarVasos(Vector3 p,float raio){
    foreach(var v in vasos)if(v&&v.gameObject.activeSelf&&Vector3.Distance(v.position,p)<raio){
        v.gameObject.SetActive(false);
        Explodir(v.position+Vector3.up*.35f,Cor("fd9651"),1.1f,0);
    }
 }
 void PainelPatio(){
    Caixa(24,140,330,105,fundo);
    Texto(38,150,"PÁTIO    /    "+Caminhos.Familias[F],17,tons[F]);
    Texto(38,183,desafios[fase],16,claro);
    Texto(38,211,"Tab   Testar outra classe",15,ouro);
    Caixa(369,24,860,86,fundo);
    Texto(392,31,dicas[F],16,claro,715);
    Texto(392,66,"Enter   Confirmar classe      /      Esc   Voltar à criação      /      Clique   Atacar      /      Espaço   Pular",15,ouro,800);
 }
}
}
