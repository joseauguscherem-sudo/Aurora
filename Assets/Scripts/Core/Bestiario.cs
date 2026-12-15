using System;
namespace Aurora {
// Os nomes são os sufixos dos clipes dos FBX, compartilhados por algumas espécies.
public sealed class GestosDaEspecie {
 public readonly string descanso,passo,corrida,aviso,ataque,reacao,queda;
 public readonly float ponto;
 public GestosDaEspecie(string descanso,string passo,string corrida,string aviso,string ataque,float ponto,string reacao,string queda){
    this.descanso=descanso;this.passo=passo;this.corrida=corrida;this.aviso=aviso;
    this.ataque=ataque;this.ponto=ponto;this.reacao=reacao;this.queda=queda;
 }
 public static GestosDaEspecie Escolher(Especie especie,bool linha,int turno){
    const string dor="Idle_HitReact_Left";
    switch(especie.modelo){
       case "lobo_meshy":case "lobo_alfa":
          return new GestosDaEspecie("Idle","Walk","Gallop","Idle_2_HeadLow","Attack",.47f,dor,"Death");
       case "javali_meshy":
          return new GestosDaEspecie("Idle","Walk","Gallop","Aviso_Arado","Ataque_Tranco",.50f,dor,"Death");
       case "cervo":
          return new GestosDaEspecie("Idle","Walk","Gallop","Aviso_Foice","Ataque_Foice",.48f,dor,"Death");
       case "urso":
          bool patas=turno%2==0;
          return new GestosDaEspecie("Idle","Walk","Gallop",patas?"Aviso_Patas":"Aviso_Abraco",
             patas?"Ataque_Patas":"Ataque_Abraco",.64f,dor,"Death");
       case "corvo":
          return new GestosDaEspecie("Voo","Voo","Voo_Rapido","Aviso_Rasante","Rasante",.5f,null,"Death");
       case "roedor":case "salamandra":
          return new GestosDaEspecie("Idle","Walk","Gallop","Arranque","Dentes",.5f,dor,"Death");
       case "sapo_bestiario":
          return new GestosDaEspecie("Frog_Idle","Frog_Jump","Frog_Jump","Frog_Jump","Frog_Attack",.46f,null,"Frog_Death");
       case "arvore_meshy":
          return new GestosDaEspecie("Idle","Run","Run",null,turno%2==0?"Attack3":"Attack_1",.62f,null,"Death1");
    }
    if(especie.Dragao)return new GestosDaEspecie("Dragon_Flying","Dragon_Flying","Dragon_Flying",null,
       linha?"Dragon_Attack":"Dragon_Attack2",linha?.51f:.72f,"Dragon_Hit","Dragon_Death");
    bool magia=especie.ia==Instinto.Distancia;
    return new GestosDaEspecie("Idle_Loop","Jog_Fwd_Loop","Jog_Fwd_Loop",null,
         magia?"Spell_Simple_Shoot":"Sword_Attack",magia?.58f:.54f,"Hit_Chest","Death01");
 }
}
// Área de perigo de um golpe: faixa (retângulo de meia largura raio ao longo de origem a alvo) ou círculo em torno do alvo.
public static class Perigo {
 public static float Distancia(float px,float pz,float ox,float oz,float ax,float az,bool linha){
    if(!linha){float x=px-ax,z=pz-az;return (float)Math.Sqrt(x*x+z*z);}
    float dx=ax-ox,dz=az-oz,d=dx*dx+dz*dz;
    float t=d<.00001f?0:Math.Max(0,Math.Min(1,((px-ox)*dx+(pz-oz)*dz)/d));
    float a=px-(ox+t*dx),b=pz-(oz+t*dz);
    return (float)Math.Sqrt(a*a+b*b);
 }
 public static bool Contem(float px,float pz,float ox,float oz,float ax,float az,float raio,bool linha){
    return Distancia(px,pz,ox,oz,ax,az,linha)<=raio+.001f;
 }
}
public static class Investida {
 public static bool PercorreLinha(Instinto tipo){return tipo==Instinto.Investida||tipo==Instinto.Voo;}
 public static float Duracao(float metros){return Math.Min(.72f,Math.Max(.26f,metros/18));}
 public static float Fracao(float tempo,float duracao){
    float t=Math.Max(0,Math.Min(1,tempo/duracao));
    return t*(.74f+.26f*t);
 }
 // O avanço só acerta quando o trecho percorrido neste quadro passa pelo herói, e acerta no máximo uma vez por golpe.
 public static bool Passou(float xAntes,float zAntes,float xDepois,float zDepois,float heroiX,float heroiZ,float raio,bool jaAcertou){
    if(jaAcertou)return false;
    return Alcancou(heroiX-xAntes,heroiZ-zAntes,xDepois-xAntes,zDepois-zAntes,raio);
 }
 // Uma passagem machuca fora da proteção da esquiva e sem parede entre a criatura e o herói.
 public static bool Machuca(float tempo,float protegidoAte,bool caminhoAberto){return tempo>=protegidoAte&&caminhoAberto;}
 // Distância ao trecho realmente percorrido entre dois quadros.
 public static bool Alcancou(float x,float z,float dx,float dz,float raio){
    float d=dx*dx+dz*dz;
    float t=d<.00001f?0:Math.Max(0,Math.Min(1,(x*dx+z*dz)/d));
    float a=x-t*dx,b=z-t*dz;
    return a*a+b*b<=raio*raio;
 }
}
}
