namespace Aurora {
public enum Acao { Patrulhar, Voltar, Perseguir, Flanquear, Recuar, Avisar, Fugir }
public struct Decisao {
 public Acao acao;
 public float raio, atraso, alcance;
 public bool linha;
 public Decisao(Instinto tipo, Rival memoria, float distancia, float casa, float vida, bool alerta, bool pronto, int turno){
    float min=0;
    alcance=2.7f; raio=2.5f; atraso=.78f; linha=false;
    bool grupo=false;
    switch(tipo){
     case Instinto.Matilha: grupo=turno%2==1; alcance=turno%3==2?6:3; break;
     case Instinto.Investida: alcance=10; linha=true; raio=1.7f; atraso=1.2f;break;
     case Instinto.Emboscada: alcance=7; raio=2; atraso=.65f;break;
     case Instinto.Guarda: grupo=true; atraso=1.05f;break;
     case Instinto.Distancia: min=6; alcance=17;raio=2.7f;break;
     case Instinto.Voo: alcance=9;linha=true;raio=1.6f;break;
     case Instinto.Colosso: alcance=5;raio=5;atraso=1.5f;break;
     case Instinto.Fogo: alcance=18;raio=4;linha=true;atraso=1.6f;break;
     case Instinto.Gelo: alcance=20;raio=6;atraso=1.65f;break;
     case Instinto.Raio: alcance=24;raio=2.3f;linha=true;atraso=.95f;break;
     case Instinto.Acido: alcance=17;raio=4;atraso=1.3f;min=6;break;
     case Instinto.Vulcao: alcance=25;raio=8;atraso=1.85f;linha=turno%2==1;break;
    }
    if(tipo>=Instinto.Fogo && vida<=.5f){
       // Alterna sopro e área sem mudar o aviso de um golpe já iniciado.
       if(turno%2==0){linha=false;raio=tipo==Instinto.Vulcao?8:5;atraso=1.65f;}
       else {linha=true;raio=2.2f;atraso=1.2f;}
    }
    if(memoria.EsperaDistancia)grupo=true;
    if(memoria.perto>memoria.longe && !pronto && min<4) min=4;
    if(casa>52 || distancia>48)acao=Acao.Voltar;
    else if(!alerta && distancia>(tipo==Instinto.Emboscada?9:21)+memoria.vitorias*2)acao=Acao.Patrulhar;
    else if(distancia<min && casa<36)acao=Acao.Recuar;
    else if(distancia<=alcance && pronto)acao=Acao.Avisar;
    else if(vida<.22f && tipo==Instinto.Matilha && !pronto)acao=Acao.Fugir;
    else if(grupo && distancia>alcance)acao=Acao.Flanquear;
    else acao=Acao.Perseguir;
 }
}
}
