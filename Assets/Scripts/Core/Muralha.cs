using System;
namespace Aurora {
// Muralha de gelo da fúria do Dragão de Gelo. Uma linha perpendicular ao eixo dragão-herói, com um bloco central
// e dois corredores. Coordenadas laterais u (ao longo da muralha) e v (ao longo do eixo, a partir do centro).
public sealed class Muralha {
 public const float Espessura=1.4f,Altura=4f,ColideAcima=.2f;
 public const float LarguraCorredor=4f,MeioBloco=2.2f,ProfundidadeCorredor=4.5f,MeioHeroi=.45f;
 public float cx,cz,ax,az,px,pz,meioComprimento;
 public float[] de,ate,altura;
 public bool[] viva;
 // Corredor que vai receber o gelo, 0 ou 1. O outro é a rota segura. Não muda depois de marcado.
 public int perigo;
 public int Pecas {get{return de.Length;}}
 public float CentroDoCorredor(int i){float meio=MeioBloco+LarguraCorredor/2;return i==0?-meio:meio;}
 // Monta a muralha entre o dragão (pousado em dragaoX, dragaoZ) e o herói. Devolve nulo se não houver espaço.
 // livre(x,z) diz se o ponto está dentro do mapa e fora de casas, fonte, água e desníveis.
 public static Muralha Montar(float dragaoX,float dragaoZ,float heroiX,float heroiZ,float meioComprimento,Func<float,float,bool> livre){
    float dx=heroiX-dragaoX,dz=heroiZ-dragaoZ,dist=(float)Math.Sqrt(dx*dx+dz*dz);
    if(dist<9)return null;
    float ex=dx/dist,ez=dz/dist;
    // O centro fica perto do meio do caminho, a pelo menos 4,5 m de cada lado.
    float recuo=Math.Max(4.5f,Math.Min(dist-4.5f,dist*.5f));
    for(float ajuste=0;ajuste<=2.01f;ajuste+=1){
       for(float meio=meioComprimento;meio>=MeioBloco+LarguraCorredor+.01f;meio-=1.5f){
          var m=Criar(dragaoX+ex*(recuo-ajuste),dragaoZ+ez*(recuo-ajuste),ex,ez,meio);
          if(m.Cabe(livre))return m;
       }
    }
    return null;
 }
 static Muralha Criar(float cx,float cz,float ex,float ez,float meio){
    var m=new Muralha();
    m.cx=cx;m.cz=cz;m.ax=ex;m.az=ez;m.px=-ez;m.pz=ex;m.meioComprimento=meio;
    float g=LarguraCorredor,b=MeioBloco;
    // Esquerda, corredor, bloco central, corredor, direita. As pontas só existem se couberem.
    var de=new System.Collections.Generic.List<float>();var ate=new System.Collections.Generic.List<float>();
    if(meio>b+g+.5f){de.Add(-meio);ate.Add(-(b+g));}
    de.Add(-b);ate.Add(b);
    if(meio>b+g+.5f){de.Add(b+g);ate.Add(meio);}
    m.de=de.ToArray();m.ate=ate.ToArray();
    m.altura=new float[m.de.Length];m.viva=new bool[m.de.Length];
    for(int i=0;i<m.viva.Length;i++)m.viva[i]=true;
    return m;
 }
 public void Ponto(float u,float v,out float x,out float z){x=cx+px*u+ax*v;z=cz+pz*u+az*v;}
 // Verifica o chão de cada peça, de cada corredor e da aproximação.
 bool Cabe(Func<float,float,bool> livre){
    float x,z;
    for(int i=0;i<de.Length;i++){
       foreach(float f in new float[]{0,.5f,1}){
          Ponto(de[i]+(ate[i]-de[i])*f,0,out x,out z);
          if(!livre(x,z))return false;
       }
    }
    for(int c=0;c<2;c++){
       float uc=CentroDoCorredor(c);
       foreach(float v in new float[]{-ProfundidadeCorredor,0,ProfundidadeCorredor}){Ponto(uc,v,out x,out z);if(!livre(x,z))return false;}
    }
    Ponto(0,-5,out x,out z);if(!livre(x,z))return false;
    Ponto(0,5,out x,out z);return livre(x,z);
 }
 public void Local(float x,float z,out float u,out float v){float dx=x-cx,dz=z-cz;u=dx*px+dz*pz;v=dx*ax+dz*az;}
 public bool Colide(int i){return viva[i]&&altura[i]>ColideAcima;}
 // Distância do ponto ao bloco i, em metros. Zero dentro do bloco.
 public float Distancia(float x,float z,int i){
    float u,v;Local(x,z,out u,out v);
    float du=Math.Max(Math.Max(de[i]-u,0),u-ate[i]),dv=Math.Max(Math.Abs(v)-Espessura/2,0);
    return (float)Math.Sqrt(du*du+dv*dv);
 }
 // As peças que ficariam em cima do herói, ou perto demais, deixam de existir. A muralha encolhe, nunca empurra.
 public void OmitirPerto(float x,float z,float margem){
    for(int i=0;i<de.Length;i++)if(Distancia(x,z,i)<margem)viva[i]=false;
 }
 // Segmento cruza alguma peça com colisão. Vale para tiro, sopro e linha de visão.
 public bool Cruza(float x0,float z0,float x1,float z1){
    float u0,v0,u1,v1;Local(x0,z0,out u0,out v0);Local(x1,z1,out u1,out v1);
    for(int i=0;i<de.Length;i++){
       if(!Colide(i))continue;
       float inicio=0,fim=1;
       if(Faixa(u0,u1-u0,de[i],ate[i],ref inicio,ref fim)&&Faixa(v0,v1-v0,-Espessura/2,Espessura/2,ref inicio,ref fim))return true;
    }
    return false;
 }
 static bool Faixa(float p,float delta,float minimo,float maximo,ref float inicio,ref float fim){
    if(Math.Abs(delta)<.00001f)return p>minimo&&p<maximo;
    float a=(minimo-p)/delta,b=(maximo-p)/delta;
    inicio=Math.Max(inicio,Math.Min(a,b));fim=Math.Min(fim,Math.Max(a,b));
    return inicio<fim;
 }
 // Tira o ponto de dentro das peças com colisão, pelo lado mais próximo.
 public void Empurrar(ref float x,ref float z,float raio){
    for(int i=0;i<de.Length;i++){
       if(!Colide(i))continue;
       float u,v;Local(x,z,out u,out v);
       float menorU=de[i]-raio,maiorU=ate[i]+raio,lim=Espessura/2+raio;
       if(u<=menorU||u>=maiorU||Math.Abs(v)>=lim)continue;
       float aU=Math.Min(u-menorU,maiorU-u),aV=lim-Math.Abs(v);
       if(aV<=aU)v=v>=0?lim:-lim;
       else u=u-menorU<maiorU-u?menorU:maiorU;
       x=cx+px*u+ax*v;z=cz+pz*u+az*v;
    }
 }
 // Faixa do corredor i: de um lado ao outro da muralha, para o aviso e para o dano. meiaLargura cobre a passagem inteira.
 public void Corredor(int i,out float x0,out float z0,out float x1,out float z1,out float meiaLargura){
    float uc=CentroDoCorredor(i);
    Ponto(uc,-ProfundidadeCorredor,out x0,out z0);Ponto(uc,ProfundidadeCorredor,out x1,out z1);
    meiaLargura=LarguraCorredor/2+.15f;
 }
}
}
