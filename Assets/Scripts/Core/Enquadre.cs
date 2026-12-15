using System;
namespace Aurora {
// Regras de enquadramento do bestiário, em metros no espaço do modelo já escalado.
// O clipe de cada criatura muda a altura do corpo de pose para pose, então o chão é medido por pose.
public static class Enquadre {
 public const float AlturaMaxima=2.0f;
 public const float RaioMaximo=1.5f;
 // Quanto subir uma pose para que o ponto mais baixo toque a plataforma. Nunca desce a criatura.
 // baixos guarda o ponto mais baixo em fases uniformes do clipe (0 a 1), como medido sem elevação.
 public static float Piso(float[] baixos,float fase){return Math.Max(0,-Interpolar(baixos,fase));}
 // Valor de uma medida guardada em fases uniformes do clipe (0 a 1). Sem medida vale zero.
 public static float Interpolar(float[] valores,float fase){
    if(valores==null||valores.Length==0)return 0;
    if(valores.Length==1)return valores[0];
    float x=Math.Max(0,Math.Min(1,fase))*(valores.Length-1);
    int i=Math.Min((int)Math.Floor(x),valores.Length-2);
    float t=x-i;
    return valores[i]*(1-t)+valores[i+1]*t;
 }
 // Fator de redução para que altura (já com o piso de cada pose) e raio caibam no quadro.
 public static float Reduzir(float alto,float raio){
    float reducao=1;
    if(alto>AlturaMaxima)reducao=Math.Min(reducao,AlturaMaxima/alto);
    if(raio>RaioMaximo)reducao=Math.Min(reducao,RaioMaximo/raio);
    return reducao;
 }
 // Valor no percentil p (0 a 1) de uma lista já ordenada. Ignora poucos vértices soltos que não são o corpo.
 public static float Percentil(float[] ordenado,int quantos,float p){
    if(quantos<=0)return 0;
    int i=(int)Math.Floor(p*(quantos-1)+.5f);
    return ordenado[Math.Max(0,Math.Min(quantos-1,i))];
 }
}
}
