using System;
namespace Aurora {
// Enquadramento da câmera de ação, sem Unity: perto na exploração, mais aberta e mais alta no combate, sobre o ombro ao mirar.
// A distância que o jogador escolhe com a roda do mouse continua sendo a base; estes fatores só a modulam.
// Os valores saíram de um modelo da geometria da câmera (Evidencias/RELATORIO-camera.md): o que mais pesa é o foco mais baixo,
// que sobe o herói na tela e deixa chão em volta dele para os avisos, em vez de escondê-los atrás da barra de habilidades.
public static class Enquadramento {
 public const float FatorExplorando=.85f,FatorCombate=1.1f,FatorMira=.9f;
 public const float PitchExtraCombate=3,PitchExtraMira=2;
 public const float FocoAbaixoExplorando=.8f,FocoAbaixoCombate=1.2f,FocoAbaixoMira=1f;
 public const float OmbroMira=.45f,CampoNormal=59,CampoMira=56;
 public static float Suave(float t){t=Math.Max(0,Math.Min(1,t));return t*t*(3-2*t);}
 // Sobe em 0,6 s quando há ameaça e desce em 1,6 s quando ela passa: a câmera não pula.
 public static float Tensao(float atual,bool ameaca,float dt){
    float alvo=ameaca?1:0;
    float passo=dt/(ameaca?.6f:1.6f);
    return atual<alvo?Math.Min(alvo,atual+passo):Math.Max(alvo,atual-passo);
 }
 public static float Distancia(float baseMetros,float tensao,bool mirando){
    if(mirando)return baseMetros*FatorMira;
    return baseMetros*(FatorExplorando+(FatorCombate-FatorExplorando)*Suave(tensao));
 }
 public static float PitchExtra(float tensao,bool mirando){return mirando?PitchExtraMira:PitchExtraCombate*Suave(tensao);}
 // O foco desce: o herói sobe na tela e sobra chão em volta dele, onde ficam os avisos.
 public static float FocoAbaixo(float tensao,bool mirando){
    if(mirando)return FocoAbaixoMira;
    return FocoAbaixoExplorando+(FocoAbaixoCombate-FocoAbaixoExplorando)*Suave(tensao);
 }
 public static float Ombro(bool mirando){return mirando?OmbroMira:0;}
 public static float Campo(bool mirandoComArco){return mirandoComArco?CampoMira:CampoNormal;}
 // Quantos graus a lente inclina para baixo para o herói subir na tela como se o foco descesse "abaixo" metros.
 // O ponto de partida da colisão continua no peito: um foco abaixo do chão fazia a proteção contra o terreno colar a câmera no herói.
 // Se a colisão aproximou a câmera, a inclinação encolhe junto para ela não passar a olhar para os pés.
 public static float Inclinacao(float abaixo,float pitchGraus,float metros,float metrosReais){
    if(metros<=0)return 0;
    double graus=Math.Atan(abaixo*Math.Cos(pitchGraus*Math.PI/180)/metros)*180/Math.PI;
    return (float)graus*Math.Max(0,Math.Min(1,metrosReais/metros));
 }
}
}
