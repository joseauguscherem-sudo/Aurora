using UnityEngine;
namespace Aurora {
public partial class Jogo {
 Inimigo alvoEmMira;
 struct Numero {
    public Vector3 ponto;
    public int sessao,valor;
    public float inicio;
    public bool final;
 }
 readonly Numero[] numeros=new Numero[20];
 int marcaNumero,ultimoDano;
 GUIStyle estiloDano;
 void RegistrarImpacto(Inimigo a,float dano){
    ultimoDano=Mathf.Max(1,Mathf.RoundToInt(dano));
    numeros[marcaNumero]=new Numero{
       ponto=a.t.position+Vector3.up*Mathf.Clamp(a.e.altura*.62f,.78f,3.5f),
       sessao=sessaoVisual,inicio=tempo,valor=ultimoDano,final=dano>=a.hp
    };
    marcaNumero=(marcaNumero+1)%numeros.Length;
 }
 void MostrarImpactos(float escala){
    if(gruta>=0||Event.current.type!=EventType.Repaint)return;
    if(estiloDano==null)estiloDano=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
    foreach(var registro in numeros){
       float t=(tempo-registro.inicio)/.81f;
       if(registro.sessao!=sessaoVisual||t<0||t>=1||registro.valor==0)continue;
       var p=cam.WorldToScreenPoint(registro.ponto);if(p.z<=0)continue;
       float x=640+(p.x-Screen.width*.5f)/escala+38;
       float y=360-(p.y-Screen.height*.5f)/escala-44*t;
       if(y<135||y>592||x<20||x>1250)continue;
       float alfa=Mathf.Clamp01((1-t)*3.5f);
       var tom=registro.final?ouro:claro;tom.a=alfa;
       estiloDano.fontSize=Mathf.RoundToInt((registro.final?27:22)+9*Mathf.Exp(-12*t));
       string valor=registro.valor.ToString();
       estiloDano.normal.textColor=new Color(.04f,.045f,.05f,alfa);
       GUI.Label(new Rect(x-48,y-22,100,46),valor,estiloDano);
       estiloDano.normal.textColor=tom;
       GUI.Label(new Rect(x-50,y-24,100,46),valor,estiloDano);
    }
 }
}
}
