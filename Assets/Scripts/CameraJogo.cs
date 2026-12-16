using UnityEngine;
namespace Aurora {
// Câmera do jogo. Mesma regra de antes (atrás do herói, com a distância da roda do mouse), mais o enquadramento de Core/Enquadramento.cs:
// perto na exploração, mais aberta e mais alta no combate, sobre o ombro ao mirar. No dragão, montado e nas grutas segue como antes.
public partial class Jogo {
 float tensaoCamera,ombroCamera;
 bool cameraDinamica=true;
 // V alterna entre a câmera nova e a antiga (6,7 m fixa, mira com 39 graus), para comparar jogando. A escolha fica guardada.
 void AlternarCamera(){
    cameraDinamica=!cameraDinamica;tensaoCamera=ombroCamera=0;
    if(!emProva){PlayerPrefs.SetInt("camera",cameraDinamica?1:0);PlayerPrefs.Save();}
    Aviso(cameraDinamica?"Câmera nova  •  V volta para a antiga":"Câmera antiga  •  V volta para a nova");
 }
 float CampoDaCamera(bool miraComArco){return cameraDinamica?Enquadramento.Campo(miraComArco):miraComArco?39:59;}
 // Há ameaça perto: golpe avisado, inimigo alertado a menos de 16 m ou combate recente.
 bool AmeacaPerto(){
    if(tempo<combate)return true;
    foreach(var a in inimigos){
       if(a==null||a.t==null||a.hp<=0)continue;
       float d=Vector3.ProjectOnPlane(a.t.position-jogador.position,Vector3.up).magnitude;
       if(a.impacto>0&&d<26)return true;
       if(a.alerta>tempo&&d<16)return true;
    }
    return false;
 }
 void EnquadrarCamera(Vector3 foco,float dt){
    bool mirando=F==1&&MouseDireito&&!montado;
    bool aberto=cameraDinamica&&!pertoDragao&&!montado&&gruta<0;
    tensaoCamera=aberto?Enquadramento.Tensao(tensaoCamera,AmeacaPerto(),dt):0;
    ombroCamera=aberto?Mathf.MoveTowards(ombroCamera,Enquadramento.Ombro(mirando),dt*2.5f):0;
    float pitchEfetivo=Mathf.Min(70,pitch+(aberto?Enquadramento.PitchExtra(tensaoCamera,mirando):0));
    var mira=Quaternion.Euler(pitchEfetivo,yaw,0);
    float metros=(aberto?Enquadramento.Distancia(distancia,tensaoCamera,mirando):distancia)+(pertoDragao?9:montado?1.8f:0);
    // A colisão parte do peito do herói, sempre acima do chão. O enquadramento baixo é feito só na rotação da lente.
    var alvo=aberto?foco+Quaternion.Euler(0,yaw,0)*Vector3.right*ombroCamera:foco;
    cam.transform.position=Vector3.Lerp(cam.transform.position,alvo-mira*Vector3.forward*metros,1-Mathf.Exp(-14*dt));
    var vista=cam.transform.position;
    vista.y=Mathf.Max(vista.y,Altura(vista)+.7f);
    cam.transform.position=LimitarCamera(alvo,vista);
    float inclina=aberto?Enquadramento.Inclinacao(Enquadramento.FocoAbaixo(tensaoCamera,mirando),pitchEfetivo,metros,Vector3.Distance(cam.transform.position,alvo)):0;
    cam.transform.rotation=Quaternion.Euler(Mathf.Min(80,pitchEfetivo+inclina),yaw,0);
 }
}
}
