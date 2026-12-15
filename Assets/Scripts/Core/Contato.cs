using System;
namespace Aurora {
public static class Contato {
 public const float MeiaLargura=4.45f, MeioFundo=4.05f;
 // Interseção de um segmento com o retângulo no sistema de coordenadas da casa.
 static bool Faixa(float p,float delta,float limite,ref float inicio,ref float fim){
    if(Math.Abs(delta)<.00001f)return Math.Abs(p)<limite;
    float a=(-limite-p)/delta,b=(limite-p)/delta;
    inicio=Math.Max(inicio,Math.Min(a,b));fim=Math.Min(fim,Math.Max(a,b));
    return inicio<fim;
 }
 public static bool CruzaCasa(float x,float z,float alvoX,float alvoZ){
    float inicio=0,fim=1;
    return Faixa(x,alvoX-x,MeiaLargura-.02f,ref inicio,ref fim)
        && Faixa(z,alvoZ-z,MeioFundo-.02f,ref inicio,ref fim);
 }
 public static bool NaMira(float distancia,float alcance,float cosseno,bool corpoACorpo){
    if(distancia>alcance||distancia<0)return false;
    return distancia<.12f||cosseno>=(corpoACorpo?.41f:.73f);
 }
 public static float Prioridade(float distancia,float alinhamento,bool mirando){
    return distancia+(1-Math.Max(0,Math.Min(1,alinhamento)))*(mirando?92:14);
 }
 public static float Viagem(float distancia,bool arqueiro){
    return Math.Max(.065f,Math.Min(.43f,distancia/(arqueiro?75:61)));
 }
}
}
