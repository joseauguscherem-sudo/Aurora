using System;
namespace Aurora {
public static class Ritmo {
 // Distância natural de um ciclo completo, medida nos pontos de apoio dos clipes locais.
 public const float NaturalCorrida=8.35f;
 // Velocidade com Shift. Era 9 m/s; 7,5 reduz o deslize do pé apoiado em 25 a 45% (Evidencias/RELATORIO-p2.md). Decisão sujeita ao aceite.
 public const float VelocidadeCorrida=7.5f;
 public static float Velocidade(float metrosSegundo,bool agua,bool corrida){return Velocidade(metrosSegundo,agua,corrida,NaturalCorrida);}
 public static float Velocidade(float metrosSegundo,bool agua,bool corrida,float naturalCorrida){
    float natural=agua?1.12f:corrida?naturalCorrida:5.95f;
    return Math.Min(agua?2.35f:1.55f,Math.Max(.46f,metrosSegundo/natural));
 }
 public static float Direcao(float graus,bool mirar,out bool recuar){
    recuar=mirar&&Math.Abs(graus)>107;
    if(recuar)graus+=graus>0?-180:180;
    return mirar?Math.Min(78,Math.Max(-78,graus)):graus;
 }
 public static float Apoio(float altura){
    return Math.Max(0,Math.Min(1,(.135f-altura)/.09f));
 }
}
}
