using System;
using System.Collections.Generic;
namespace Aurora {
public enum Instinto { Matilha, Investida, Emboscada, Guarda, Distancia, Voo, Colosso, Fogo, Gelo, Raio, Acido, Vulcao }
public class Especie {
 public string nome, modelo;
 public Instinto ia;
 public float altura;
 public bool Dragao {get{return ia>=Instinto.Fogo;}}
 public Especie(string n,string m,Instinto i,float a){nome=n;modelo=m;ia=i;altura=a;}
 public static readonly Especie[] Lista={
 new Especie("Lobo da Trilha","lobo_meshy",Instinto.Matilha,1.25f),
 new Especie("Javali de Ardósia","javali_meshy",Instinto.Investida,1.2f),
 new Especie("Salteador","meshy_bandido_espada",Instinto.Guarda,1.85f),
 new Especie("Alfa da Mata","lobo_alfa",Instinto.Matilha,1.7f),
 new Especie("Urso da Casca","urso",Instinto.Colosso,2.1f),
 new Especie("Corvo Agoureiro","corvo",Instinto.Voo,.95f),
 new Especie("Sapo das Brumas","sapo_bestiario",Instinto.Emboscada,1.55f),
 new Especie("Espírito da Água","espirito_agua",Instinto.Distancia,2),
 new Especie("Raiz Errante","arvore_meshy",Instinto.Colosso,4),
 new Especie("Rato das Ruínas","roedor",Instinto.Emboscada,.8f),
 new Especie("Sentinela do Vale","cervo",Instinto.Investida,2.4f),
 new Especie("Ogro Esmagador","meshy_ogro_esmagador",Instinto.Colosso,3.8f),
 new Especie("Salamandra de Brasa","salamandra",Instinto.Emboscada,1),
 new Especie("Lenhador Oco","lenhador",Instinto.Guarda,2.25f),
 new Especie("Vigia da Estrada","meshy_bandido_arco",Instinto.Distancia,1.85f),
 new Especie("Lobisomem","lobisomem",Instinto.Matilha,2.85f),
 new Especie("Ancestral de Fogo","chefe_dragao_fogo",Instinto.Fogo,7),
 new Especie("Ancestral do Gelo","chefe_dragao_gelo",Instinto.Gelo,7),
 new Especie("Ancestral do Raio","chefe_dragao_raio",Instinto.Raio,7),
 new Especie("Ancestral do Veneno","chefe_dragao_veneno",Instinto.Acido,7),
 new Especie("Ignarok","chefe_ignarok",Instinto.Vulcao,9),
 new Especie("Batedor da Lua","elfo_assassino",Instinto.Emboscada,1.9f),
 new Especie("Arauto do Inverno","elfo_arcanista",Instinto.Distancia,1.95f),
 new Especie("Sacerdote da Cinza","cultista",Instinto.Guarda,2)};
}
[Serializable] public class Rival {
 public int id, vitorias, perto, longe, derrotas;
 public string titulo="";
 // Janela limitada para permitir que o jogador mude de estilo na revanche.
 public void Observar(float distancia){
    bool curta=distancia<=6;
    perto=Math.Max(0,Math.Min(6,perto)+(curta?1:-1));
    longe=Math.Max(0,Math.Min(6,longe)+(curta?-1:1));
    perto=Math.Min(6,perto);longe=Math.Min(6,longe);
 }
 public bool EsperaDistancia {get{return longe>perto;}}
 public void Venceu(bool corpo){
    vitorias++; if(corpo)perto=Math.Min(6,perto+1);else longe=Math.Min(6,longe+1);
    titulo=new[]{"Cinza","Vésper","Dente de Lua","Ferrugem","Noctis","Rastro"}[id%6]+(vitorias>=3?" • Flagelo":" • Rival");
 }
 public float Bonus {get{return 1+.1f*Math.Min(5,vitorias);}}
}
[Serializable] public class Heroi {
 public string nome;
 public int rosto,cabelo,tez;
 public void CopiarVisual(Heroi origem){
    rosto=origem.rosto;cabelo=origem.cabelo;tez=origem.tez;modelo=origem.modelo;cor=origem.cor;
    ValidarVisual();
 }
 public void ValidarVisual(){
    if(rosto<0||rosto>=4)rosto=0;
    if(cabelo<0||cabelo>=6)cabelo=0;
    if(tez<0||tez>=4)tez=0;
    if(modelo<0||modelo>=3)modelo=0;
    if(cor<0||cor>=6)cor=0;
 }
 public int classeFixa; // 0 antes da confirmação, 1..6 depois
 public bool Fixar(){
    if(caminho<0||caminho>=Caminhos.Lista.Length)return false;
    if(classeFixa==0)classeFixa=1+caminho/5;
    return classeFixa==1+caminho/5;
 }
 public bool Escolher(int id){
    if(id<0||id>=Caminhos.Lista.Length||!Liberado(id))return false;
    caminho=id;return true;
 }
 public int caminho, moedas, xp, montaria, cor, modelo, abates, chefes;
 public bool terreno;
 public int missao,progresso,pocoes=3,forja,minerio;
 public int descobertas,tesouros;
 public bool Coletou(int id,int etapa){
    return id>=0&&id<4&&etapa>=0&&etapa<3&&(tesouros&(1<<(id*3+etapa)))!=0;
 }
 public bool Coletar(int id,int etapa){
    if(id<0||id>=4||etapa<0||etapa>=3||Coletou(id,etapa))return false;
    if(etapa==2){
       if(!Coletou(id,0)||!Coletou(id,1))return false;
       moedas+=80;minerio+=4;
    }
    tesouros|=1<<(id*3+etapa);return true;
 }
 public bool Visitou(int id){return id>=0 && id<24 && (descobertas & (1<<id))!=0;}
 public int Descobertos {get{int total=0;for(int i=0;i<24;i++)if(Visitou(i))total++;return total;}}
 public bool Explorar(int id){
    if(id<0||id>=24||Visitou(id))return false;
    descobertas|=1<<id;
    if(id%3==0)pocoes+=2;else if(id%3==1)moedas+=45;else minerio+=3;
    return true;
 }
 public bool descanso;
 public void RegistrarCaca(int id,bool chefe){
    if(missao==1 && id<3)progresso=Math.Min(3,progresso+1);
    if(missao==3 && id==3)progresso=1;
    if(missao==5 && chefe)progresso=1;
 }
 public bool Entregar(){
    if(missao!=1&&missao!=3&&missao!=5)return false;
    if(progresso<(missao==1?3:1))return false;
    moedas+=60*missao;pocoes+=2;progresso=0;missao++;return true;
 }
 public bool Comprar(){
    if(terreno||moedas<400||Nivel<4)return false;
    terreno=true;moedas-=400;return true;
 }
 public bool Forjar(){
    if(minerio<3||moedas<60||forja>=10)return false;
    minerio-=3;moedas-=60;forja++;return true;
 }
 public int[] experiencia=new int[6];
 public List<Rival> rivais=new List<Rival>();
 public Caminho Classe {get{return Caminhos.Lista[caminho];}}
 public int Nivel {get{return 1+(int)Math.Sqrt(xp/90.0);}}
 public int Maestria(int f){return Math.Min(80,1+(int)Math.Sqrt(experiencia[f]/36.0));}
 public Rival Memoria(int id){
    foreach(var r in rivais)if(r.id==id)return r;
    var novo=new Rival{id=id};rivais.Add(novo);return novo;
 }
 public bool Liberado(int i){
    var c=Caminhos.Lista[i];
    return (classeFixa==0||classeFixa==1+c.familia)&&Maestria(c.familia)>=c.Requisito && (c.dificuldade<4||chefes>0);
 }
 public void Vitoria(int id,int nivel,bool chefe){
    var r=Memoria(id);int ganho=(35+7*nivel)*(chefe?6:1);
    if(r.vitorias>0){ganho*=2;r.vitorias=0;r.titulo="";}
    r.derrotas++;
    xp+=ganho; experiencia[Classe.familia]+=ganho; moedas+=chefe?140:14+nivel;
    abates++; if(chefe)chefes++;minerio+=chefe?3:1;RegistrarCaca(id,chefe);
 }
}
}
