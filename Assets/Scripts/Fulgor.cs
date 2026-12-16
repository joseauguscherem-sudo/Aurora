using UnityEngine;
using System.Collections;
namespace Aurora {
public partial class Jogo {
 Material brilho;
 LineRenderer Fita(Transform pai,Color cor,float largura,int pontos){
    if(!brilho)brilho=new Material(Resources.Load<Shader>("Fulgor"));
    var r=new GameObject("Fagulha").AddComponent<LineRenderer>();
    r.transform.SetParent(pai,false);r.useWorldSpace=false;r.sharedMaterial=brilho;
    r.startColor=cor;r.endColor=Color.Lerp(cor,Color.white,.35f);
    r.positionCount=pontos;r.widthMultiplier=largura;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    return r;
 }
 IEnumerator Cortar(Vector3 p,Quaternion rot,Color cor,int etapa,float contatoReal){
    var t=new GameObject("Lâmina de luz").transform;t.position=p+Vector3.up*1.2f;
    t.rotation=rot*Quaternion.Euler(0,0,etapa==0?19:etapa==1?-28:52);
    var r=Fita(t,cor,1,31);var fio=Fita(t,Color.white,.12f,31);
    for(float s=0;s<.41f;s+=Time.deltaTime){
       float a=s/.41f;float fim=Mathf.Min(1,a*1.7f),inicio=Mathf.Pow(a,2);
       for(int i=0;i<31;i++){
          float x=Mathf.Lerp(inicio,fim,i/30f);
          Vector3 v=Quaternion.Euler(0,(etapa==1?-1:1)*Mathf.Lerp(-78,78,x),0)*Vector3.forward;
          float raio=contatoReal>0?Mathf.Clamp(contatoReal,1,4)+a*.15f:(etapa==2?3.5f:2.75f)+a*.6f;
          r.SetPosition(i,v*raio);fio.SetPosition(i,v*(raio+.12f));
       }
       r.widthMultiplier=.95f*Mathf.Sin(a*Mathf.PI);yield return null;
    }
    Destroy(t.gameObject);
 }
 void Explodir(Vector3 p,Color cor,float escala,int classe){
    if(provaSemEfeitos)return;
    StartCoroutine(Impacto(p,cor,escala,classe));
 }
 IEnumerator Impacto(Vector3 p,Color cor,float escala,int classe){
    var t=new GameObject("Impacto").transform;t.position=p;
    var luz=t.gameObject.AddComponent<Light>();luz.range=5+escala*2;luz.color=cor;
    int n=9+qualidade*4+(escala>2?11:0);
    var riscos=new LineRenderer[n];var rumos=new Vector3[n];
    for(int i=0;i<n;i++){
       Vector3 v=Random.onUnitSphere;v.y=Mathf.Abs(v.y)*1.15f;
       rumos[i]=v*Random.Range(2f,6f)*escala;
       riscos[i]=Fita(t,i%4==0?Color.white:cor,.08f*escala,2);
    }
    var anel=Fita(t,cor,.42f*escala,61);
    var fragmentos=new Transform[escala>1?8:0];
    for(int i=0;i<fragmentos.Length;i++)
       fragmentos[i]=Forma(PrimitiveType.Cube,Vector3.zero,Vector3.one*Random.Range(.06f,.18f)*escala,Cor("684839"),t);
    for(float s=0;s<.8f;s+=Time.deltaTime){
       float u=s/.8f;luz.intensity=6*Mathf.Exp(-s*9);
       for(int i=0;i<n;i++){
          Vector3 v=rumos[i]*s+Vector3.down*(6*s*s);
          riscos[i].SetPosition(0,v);riscos[i].SetPosition(1,v-rumos[i]*(.14f*(1-u)));
          riscos[i].widthMultiplier=.13f*escala*(1-u);
          if(i<fragmentos.Length){
             var f=fragmentos[i];f.localPosition=v+Vector3.down*(s*s*6);
             f.Rotate(235*Time.deltaTime,121*Time.deltaTime,0);
             if(f.position.y<0)f.gameObject.SetActive(false);
          }
       }
       for(int i=0;i<=60;i++){
          float a=i*Mathf.PI/30;
          float d=(1-Mathf.Pow(1-u,3))*2.2f*escala;
          var v=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*d;
          if(classe==2||classe==5)v.y=Mathf.Sin(a*6+u*7)*.3f*escala;
          if(classe==1||classe==3)v=Quaternion.Euler(60,0,0)*v;
          anel.SetPosition(i,v);
       }
       anel.widthMultiplier=.65f*escala*(1-u)*(1-u);yield return null;
    }Destroy(t.gameObject);
 }
}
}
