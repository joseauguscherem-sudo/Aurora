using UnityEngine;
using System.Collections;
namespace Aurora {
public partial class Jogo {
 int sessaoVisual;
 readonly string[] ecos = {"acerto","arco_soltar","carga","dash","nivel","uivo"};
 // Coordenadas locais. A área de dano é calculada uma única vez em Poderes.
 IEnumerator Suprema(Vector3 centro, float raio, Color cor, int familia, bool divina){
    int sessao=sessaoVisual;
    var raiz=new GameObject("Suprema "+Caminhos.Familias[familia]).transform;
    raiz.position=centro+Vector3.up*.14f;
    float largura=divina?2.2f:1f;
    int n=6+qualidade*2;
    var feixes=new LineRenderer[n];
    for(int i=0;i<n;i++){
       var linha=feixes[i]=Fita(raiz,cor,1,33);
       linha.widthCurve=new AnimationCurve(new Keyframe(0,0),new Keyframe(.35f,1),new Keyframe(1,.05f));
    }
    var borda=Fita(raiz,cor,.45f,97);
    for(int i=0;i<=96;i++)borda.SetPosition(i,Quaternion.Euler(0,i*3.75f,0)*Vector3.forward*raio);
    float duracao=divina?2.6f:1.65f;
    bool eco=false;
    for(float s=0;s<duracao && sessao==sessaoVisual && tela!=Tela.Inicio;s+=Time.deltaTime){
       float u=s/duracao;
       float onda=1-Mathf.Pow(1-u,4);
       if(!eco && s>.14f){Som(ecos[familia],.43f);eco=true;}
       borda.widthMultiplier=largura*.64f*(1-u);
       for(int i=0;i<n;i++){
          float fase=i*2*Mathf.PI/n;
          float a=fase+(familia==1?0:u*1.3f);
          Vector3 normal=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
          Vector3 lado=Vector3.Cross(Vector3.up,normal);
          var linha=feixes[i];
          linha.widthMultiplier=largura*(familia==1?.48f:.86f)*Mathf.Sin(Mathf.PI*Mathf.Sqrt(u));
          for(int j=0;j<=32;j++){
             float t=j/32f;
             Vector3 v;
             switch(familia){
                case 0: // Lâminas que rasgam o chão em leque
                   v=normal*(.65f+t*raio*onda)+Vector3.up*(.15f+Mathf.Sin(t*Mathf.PI)*3*(1-u));
                   v+=lado*(t*t*2);break;
                case 1: // Salvas escalonadas com trajetórias paralelas
                   float queda=Mathf.Repeat(u*2.7f+i*.37f,1);
                   v=normal*raio*(.18f+.065f*i)+new Vector3(-.28f,1,.15f)*Mathf.Max(0,1-queda-t*.32f)*raio*1.6f;break;
                case 2: // Arcos de uma esfera em expansão
                   float arco=Mathf.PI*t;
                   v=(normal*Mathf.Cos(arco)+Vector3.up*Mathf.Sin(arco))*raio*onda*(.58f+.3f*Mathf.Sin(fase+5*u));break;
                case 3: // Cortes cruzados, em pares
                   v=normal*raio*(t-.5f)*1.35f+lado*(1-u)*Mathf.Sin(t*Mathf.PI)*2;
                   v.y=.1f+4*(i%2==0?t:1-t);break;
                case 4: // Abóbada de luz
                   v=normal*Mathf.Cos(t*1.57f)*raio*.55f+Vector3.up*Mathf.Sin(t*1.57f)*onda*raio*.65f;break;
                default: // Espirais que emergem do portal
                   float angulo=t*4+u*4;
                   v=(normal*Mathf.Cos(angulo)+lado*Mathf.Sin(angulo))*(.12f+t*.4f)*raio;
                   v.y=t*onda*raio*.84f;break;
             }
             linha.SetPosition(j,v);
          }
       }
       yield return null;
    }
    Destroy(raiz.gameObject);
 }
}
}
