using System;
namespace Aurora {
public sealed class Salto {
 public const float Impulso=7.45f, Gravidade=24f, Preparacao=.075f;
 public bool Ativo {get;private set;}
 public float Idade {get;private set;}
 public float Velocidade {get;private set;}
 public float Altura {get;private set;}
 public void Reiniciar(){Ativo=false;Idade=Velocidade=Altura=0;}
 public bool Comecar(float piso){
    if(Ativo)return false;
    Idade=0;Ativo=true;Velocidade=Impulso;Altura=piso;return true;
 }
 public float Avancar(float dt,float piso){
    if(!Ativo)return piso;
    Idade+=Math.Max(0,dt);
    if(Idade<=Preparacao){Altura=piso;return piso;}
    float t=Math.Max(0,Math.Min(dt,Idade-Preparacao));
    Altura+=Velocidade*t-.5f*Gravidade*t*t;
    Velocidade-=Gravidade*t;
    if(Altura<=piso){
       Altura=piso;
       if(Velocidade<=0)Ativo=false;
    }
    return Altura;
 }
}
}
