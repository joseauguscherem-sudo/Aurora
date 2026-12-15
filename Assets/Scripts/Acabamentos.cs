using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 // Um material por combinação do catálogo, compartilhado inclusive entre os dois braços.
 readonly Dictionary<(string,Color,int),Material> acabamentos=new Dictionary<(string,Color,int),Material>();
 Material Acabamento(string parte,Color baseCor){
    bool manto=parte=="Manto", tunica=parte=="Sobreveste", torso=parte=="Colete";
    bool cinto=parte=="Cinto largo", placa=parte=="Placa"||parte=="Segunda placa"||parte=="Braçal";
    bool aco=placa||torso&&F==0;
    bool chapeu=parte=="Chapéu";
    if(!manto&&!tunica&&!torso&&!placa&&!cinto&&!chapeu)return Mat(baseCor);
    var chave=(parte,baseCor,cinto?-1:F);
    if(acabamentos.TryGetValue(chave,out var mat))return mat;
    int w=manto?192:256,alto=cinto?32:manto?256:128;
    var pixels=new Color32[w*alto];
    var ouroVelho=Cor("c99d5b");
    var linha=F==4||F==0||cinto?ouroVelho:Color.Lerp(tons[F],ouroVelho,.41f);
    var fio=Color.Lerp(linha,Color.white,.4f);
    var ruido=new System.Random(19);
    for(int y=0;y<alto;y++)for(int x=0;x<w;x++){
       float u=(x+.5f)/w,v=(y+.5f)/alto;
       float meio=Mathf.Abs(u-.5f),frente=.5f-meio;
       float granulo=(float)ruido.NextDouble()-.5f;
       float claro=1+granulo*(aco?.055f:.102f);
       float metal=0;
       if(manto){
          float margem=Mathf.Min(frente,(1-v)*1.35f);
          claro*=.78f+.17f*Mathf.Cos(u*31+v*1.85f)+.13f*v;
          if(margem<.028f||margem<.073f&&margem>.061f)metal=.76f;
          if(margem>.032f&&margem<.059f)claro*=.5f;
          float losango=Mathf.Abs(Mathf.Repeat(u*10,1)-.5f)+Mathf.Abs(v-.908f)*13;
          if(Mathf.Abs(losango-.29f)<.058f)metal=.94f;
       }else if(cinto){
          float d=Mathf.Min(v,1-v);
          claro*=.76f+.34f*Mathf.Sin(v*3.14f);
          if(d<.075f)claro*=.51f;
          if(Mathf.Abs(d-.136f)<.024f&&x%6<4)metal=.72f;
          float r=Mathf.Abs(Mathf.Repeat(u*12,1)-.5f);
          if(r*r+(v-.5f)*(v-.5f)<.013f)metal=1;
       }else if(aco){
          float g=Mathf.Abs(Mathf.Repeat(u*(torso?10:6)+.5f,1)-.5f);
          claro*=.75f+.4f*v+.17f* Mathf.Cos((u*6+v*.42f)*6.283f);
          float corte=torso?v-.32f*frente:v-.25f*g;
          if(corte<.55f){
             float junta=Mathf.Repeat(.55f-corte,.143f);
             claro*=junta<.018f?.39f:junta<.036f?1.36f:.88f;
          }
          if(Mathf.Abs(corte-.55f)<.013f||g<.022f&&corte>.55f)metal=.74f;
          if(Mathf.Abs(corte-.61f)<.019f&&g<.06f)metal=1;
       }else if(torso||tunica){
          float larguraFaixa=tunica?.047f:.064f;
          float t=frente/larguraFaixa;
          float costura=torso?v-.8f*frente:v;
          float onda=Mathf.Abs(Mathf.Repeat(u*18,1)-.5f);
          claro*=.9f+.115f*Mathf.Cos(u*87.965f)*(tunica?1:.4f);
          if(t<1)claro*=.57f;
          if(Mathf.Abs(t-1)<.05f||Mathf.Abs(t-.78f)<.04f)metal=.89f;
          if(t<.69f){
             float diam=t+Mathf.Abs(Mathf.Repeat(v*4,1)-.5f)*1.55f;
             if(Mathf.Abs(diam-.43f)<.069f)metal=.93f;
          }
          if(tunica){
             if(v<.18f)claro*=.72f;
             if(Mathf.Abs(v-.185f)<.012f||Mathf.Abs(v-.074f)<.008f)metal=.87f;
             if(Mathf.Abs(v-.16f+onda*.15f)<.012f)metal=.86f;
          }else{
             float cruz=Mathf.Min(Mathf.Repeat(u*15+v*5,1),Mathf.Repeat(u*15-v*5,1));
             if(cruz<.065f&&t>1)claro*=.67f;
             if(costura>.69f)claro*=.6f;
             if(Mathf.Abs(costura-.69f)<.019f||Mathf.Abs(costura-.625f)<.009f)metal=.94f;
          }
       }else if(chapeu){
          claro*=.87f+v*.3f;
          if(v>.115f&&v<.22f)claro*=.42f;
          if(Mathf.Abs(v-.12f)<.012f||Mathf.Abs(v-.22f)<.009f)metal=.96f;
       }
       var tinta=Color.Lerp(baseCor*claro,Color.Lerp(linha,fio,v*.67f+granulo*.35f),metal);
       tinta.a=1;pixels[y*w+x]=tinta;
    }
    if(manto)Brasao(pixels,w,alto,fio);
    var trama=new Texture2D(w,alto,TextureFormat.RGBA32,true){name=parte,wrapModeU=TextureWrapMode.Repeat,wrapModeV=TextureWrapMode.Clamp,anisoLevel=4};
    trama.SetPixels32(pixels);trama.Apply(true,true);
    mat=new Material(Resources.Load<Material>("AuroraLit")){name=parte,mainTexture=trama,color=Color.white};
    mat.SetFloat("_Smoothness",aco?.48f:cinto?.27f:.15f);
    mat.SetFloat("_Metallic",aco?.4f:0);
    acabamentos.Add(chave,mat);return mat;
 }
 // Coordenadas do brasão em centésimos da largura, centro superior do dorso.
 void Brasao(Color32[] pixels,int w,int alto,Color fio){
    void Traco(float raio,params float[] p){
       for(int j=2;j<p.Length;j+=2){
          Vector2 a=new Vector2(p[j-2],p[j-1]),b=new Vector2(p[j],p[j+1]);
          a=a*w*.01f+new Vector2(w*.5f,alto*.42f);b=b*w*.01f+new Vector2(w*.5f,alto*.42f);
          var dir=b-a;
          for(int y=(int)(Mathf.Min(a.y,b.y)-raio-1);y<=Mathf.Max(a.y,b.y)+raio+1;y++)
          for(int x=(int)(Mathf.Min(a.x,b.x)-raio-1);x<=Mathf.Max(a.x,b.x)+raio+1;x++){
             var q=new Vector2(x,y)-a;
             float d=(q-dir*Mathf.Clamp01(Vector2.Dot(q,dir)/dir.sqrMagnitude)).magnitude;
             if(d<raio+.5f)pixels[y*w+x]=Color.Lerp(pixels[y*w+x],fio,raio+.5f-d);
          }
       }
    }
    Traco(1,0,-32,25,0,0,32,-25,0,0,-32);
    Traco(1,0,38,3,42,0,46,-3,42,0,38);
    switch(F){
       case 0:Traco(2,-13,-9,0,-16,13,-9,10,6,0,17,-10,6,-13,-9);Traco(2,0,-11,0,11);Traco(2,-7,-5,7,-5);break;
       case 1:Traco(2,0,18,0,-16);Traco(2,-10,-3,0,-16,10,-3);Traco(2,-13,0,0,12,13,0);break;
       case 2:Traco(2,0,-19,4,-4,15,0,4,4,0,19,-4,4,-15,0,-4,-4,0,-19);break;
       case 3:Traco(2,-10,-10,0,14,10,-10,0,-5,-10,-10);Traco(2,-13,1,0,19,13,1);break;
       case 4:Traco(2,0,-19,0,19);Traco(2,-14,0,14,0);Traco(2,0,-11,10,0,0,11,-10,0,0,-11);break;
       case 5:Traco(2,-16,0,0,-11,16,0,0,11,-16,0);Traco(2,0,-7,4,0,0,7,-4,0,0,-7);break;
    }
 }
}
}
