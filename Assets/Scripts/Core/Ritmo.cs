using System;
namespace Aurora {
public static class Ritmo {
 // Distância natural de um ciclo completo, medida nos pontos de apoio dos clipes locais.
 public static float Velocidade(float metrosSegundo,bool agua,bool corrida){
    float natural=agua?1.12f:corrida?8.35f:5.95f;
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
