using UnityEngine;
namespace Aurora {
public partial class Jogo {
 readonly Vector3 fonte=new Vector3(5,0,9);
 const float limiteFonte=2.45f;
 Transform gemaFonte;
 Vector3 ContornarFonte(Vector3 p){
    Vector3 d=Vector3.ProjectOnPlane(p-fonte,Vector3.up);
    if(d.sqrMagnitude>=limiteFonte*limiteFonte)return p;
    return fonte+(d.sqrMagnitude<.0001f?Vector3.back:d.normalized)*limiteFonte;
 }
 void ConstruirFonte(){
    var baseFonte=new GameObject("Fonte dos quatro ventos").transform;
    baseFonte.position=fonte;
    Color pedra=Cor("94897a"),bronze=Cor("b38b50"),escuro=Cor("485262");
    Transform Disco(float raio,float y,float altura,Color cor){
       return Forma(PrimitiveType.Cylinder,Vector3.up*y,new Vector3(raio*2,altura*.5f,raio*2),cor,baseFonte);
    }
    Disco(2.12f,.1f,.2f,pedra);Disco(2.01f,.34f,.36f,escuro);
    Disco(2.024f,.33f,.038f,bronze);
    var agua=Disco(1.94f,.525f,.035f,Color.white);
    agua.GetComponent<MeshRenderer>().sharedMaterial=new Material(Resources.Load<Shader>("Nascente"));
    for(int i=0;i<24;i++){
       var ang=Quaternion.Euler(0,15*i,0);
       var t=Forma(PrimitiveType.Cube,ang*Vector3.forward*1.963f+Vector3.up*.551f,new Vector3(.503f,.185f,.315f),pedra,baseFonte);
       t.localRotation=ang;
    }
    Disco(.57f,.59f,.22f,pedra);Disco(.43f,.73f,.105f,bronze);Disco(.285f,1.12f,.73f,pedra);
    Disco(.36f,1.37f,.1f,bronze);Disco(.51f,1.462f,.12f,escuro);
    Disco(.69f,1.55f,.115f,pedra);Disco(.724f,1.613f,.044f,bronze);
    Disco(.684f,1.64f,.045f,Cor("428c9b"));Disco(.21f,1.74f,.21f,escuro);
    Disco(.24f,1.86f,.055f,bronze);
    gemaFonte=new GameObject("Coração da fonte").transform;
    gemaFonte.SetParent(baseFonte,false);gemaFonte.localPosition=Vector3.up*2.28f;
    for(int j=-1;j<=1;j+=2){
       var gema=Forma(PrimitiveType.Cube,Vector3.zero,new Vector3(.43f,.367f,.43f),Cor("31c4c4"),gemaFonte);
       gema.GetComponent<MeshFilter>().sharedMesh=Cristal();
       gema.localRotation=Quaternion.Euler(j>0?0:180,0,0);
    }
    for(int j=0;j<4;j++){
       Vector3 rumo=Quaternion.Euler(0,45+j*90,0)*Vector3.forward;
       var tubo=Forma(PrimitiveType.Cylinder,rumo*.662f+Vector3.up*1.59f,new Vector3(.164f,.134f,.164f),bronze,baseFonte);
       tubo.up=rumo;
       var jato=Fita(baseFonte,Cor("459eaf"),.094f,20);
       jato.sharedMaterial=Mat(Cor("72c8dc"));jato.numCapVertices=3;
       var reflexo=Fita(baseFonte,new Color(.57f,.88f,.96f,.5f),.033f,20);
       for(int k=0;k<20;k++){
          float u=k/19f;
          var v=rumo*(.79f+u*.596f)+Vector3.up*(1.59f+.16f*u-1.24f*u*u);
          jato.SetPosition(k,v);reflexo.SetPosition(k,v+Vector3.Cross(rumo,Vector3.up)*.037f);
       }
    }
 }
 void AnimarFonte(){
    if(!gemaFonte||gruta>=0)return;
    var t=Time.time;
    gemaFonte.localPosition=Vector3.up*(2.29f+.068f*Mathf.Sin(t*2.35f));
    gemaFonte.localRotation=Quaternion.Euler(0,t*35,0);
 }
}
}
