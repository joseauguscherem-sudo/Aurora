using UnityEngine;
using System.Collections;
namespace Aurora {
public partial class Jogo {
 Color TomRival(Inimigo a){
    switch(a.e.ia){
       case Instinto.Fogo:return Cor("ff5921");
       case Instinto.Gelo:return Cor("59cfff");
       case Instinto.Raio:return Cor("b48bff");
       case Instinto.Acido:return Cor("93ef37");
       case Instinto.Vulcao:return Cor("ff2935");
       case Instinto.Distancia:return Cor("65cce4");
       default:return Cor("ff7e40");
    }
 }
 IEnumerator ConjurarRival(Inimigo a,Transform avisoAtual){
    var cor=TomRival(a);bool grande=a.e.Dragao,linha=a.golpe.linha;
    var raio=grande?.76f:.23f;
    var centro=new GameObject("Concentração elemental").transform;
    centro.SetParent(avisoAtual,false);
    var nucleo=Fita(centro,cor,raio,23);
    var linhas=new LineRenderer[grande?6:3];
    for(int i=0;i<linhas.Length;i++)linhas[i]=Fita(centro,cor,raio*.28f,23);
    var luz=new GameObject("Luz da conjuração").AddComponent<Light>();
    luz.transform.SetParent(centro,false);luz.range=grande?8:3;luz.color=cor;
    var alvo=a.alvo+Vector3.up*(linha?.72f:.22f);
    int sessao=sessaoVisual;
    while(avisoAtual&&a.marca==avisoAtual&&a.t&&sessao==sessaoVisual&&a.hp>0){
       float fase=Mathf.Clamp01(1-(a.impacto-tempo)/a.golpe.atraso);
       var origem=a.corpo.boca?a.corpo.boca.position:a.t.position+Vector3.up*(a.e.altura*.63f);
       var eixo=(alvo-origem).normalized;
       var lado=Vector3.Cross(eixo,Vector3.up).normalized;
       if(lado.sqrMagnitude<.01f)lado=Vector3.right;
       var cima=Vector3.Cross(lado,eixo).normalized;
       float avanco=Mathf.SmoothStep(0,1,Mathf.InverseLerp(linha?.69f:.48f,.99f,fase));
       luz.transform.position=Vector3.Lerp(origem,alvo,avanco);
       luz.intensity=(grande?4.8f:1.5f)*fase*fase;
       float largura=raio*(.28f+.72f*fase);
       nucleo.widthMultiplier=largura*(linha?1.35f:.85f);
       for(int j=0;j<23;j++){
          float u=j/22f;
          float s=linha?u*avanco:Mathf.Max(0,avanco-(1-u)*.25f);
          var p=Vector3.Lerp(origem,alvo,s)+eixo*((u-.5f)*largura);
          if(!linha)p+=Vector3.up*(4*s*(1-s)*(grande?4.3f:1.5f));
          else if(avanco>0)p.y=Mathf.Max(p.y,Chao(p).y+.42f);
          nucleo.SetPosition(j,p);
          for(int i=0;i<linhas.Length;i++){
             float ang=i*2*Mathf.PI/linhas.Length+u*5.4f-tempo*9;
             if(a.e.ia==Instinto.Raio)ang+=Mathf.Sin(j*97+i*4+Mathf.Floor(tempo*16))*1.62f;
             float espalhar=linha?Mathf.Lerp(largura,Mathf.Min(1.64f,a.golpe.raio*.47f),s):largura;
             var radial=lado*Mathf.Cos(ang)+cima*Mathf.Sin(ang);
             linhas[i].SetPosition(j,p+radial*espalhar*(.3f+.66f*Mathf.Sin(u*Mathf.PI)));
          }
       }
       yield return null;
    }
    if(centro)Destroy(centro.gameObject);
 }
}
}
