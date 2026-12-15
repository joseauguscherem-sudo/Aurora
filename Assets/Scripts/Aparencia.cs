using UnityEngine;
using System.Collections.Generic;
namespace Aurora {
public partial class Jogo {
 readonly string[] rostos={"Humano","Elfo","Elfa","Orc"};
 readonly Color[] cabelos={Cor("603b29"),Cor("211b23"),Cor("b74725"),Cor("e2b467"),Cor("dfdcea"),Cor("334f72")};
 readonly Color[] peles={Color.white,Cor("e6bb96"),Cor("b38061"),Cor("855744")};
 const int totalPartes=3;
 int partesAplicadas;

 // A malha nova usa os ossos do herói. Um segundo esqueleto não recebe os gestos deste corpo.
 void Aparencia(){
    int estilo=h.rosto;
    partesAplicadas=0;
    var antigo=gesto.GetComponentsInChildren<SkinnedMeshRenderer>();
    if(estilo!=0){
       var ossos=new Dictionary<string,Transform>();
       foreach(var osso in gesto.GetComponentsInChildren<Transform>())ossos[osso.name]=osso;
       var partes=new List<Renderer>();
       var prefab=Resources.Load<GameObject>("Arte/rostos");
       foreach(var src in prefab.GetComponentsInChildren<SkinnedMeshRenderer>()){
          if(!src.name.StartsWith("Rosto"+estilo+"_"))continue;
          var ossosNovos=src.bones;
          for(int j=0;j<ossosNovos.Length;j++)ossosNovos[j]=ossos[ossosNovos[j].name];
          var r=Instantiate(src,gesto.transform,false);
          r.bones=ossosNovos;r.rootBone=ossos[src.rootBone.name];r.updateWhenOffscreen=true;
          r.name=src.name;partes.Add(r);
       }
       partesAplicadas=partes.Count;
       Colorir("rostos",partes.ToArray());
    }
    foreach(var r in antigo){
       bool face=r.name=="SuperHero_Male"||r.name.StartsWith("Eyebrows")||r.name=="Eyes"||r.name.StartsWith("Hair_");
       if(estilo!=0&&(face||r.name.EndsWith("_Head_Hood")))r.enabled=false;
       if(r.name.EndsWith("_Acc_Pauldron")||r.name.EndsWith("_Arms_Bracer")||r.name.EndsWith("_Body_Belts"))r.enabled=false;
    }
    Tingir();
 }
 void Tingir(){
    var bloco=new MaterialPropertyBlock();
    foreach(var r in gesto.GetComponentsInChildren<SkinnedMeshRenderer>()){
       if(!r.enabled)continue;
       string id=r.name;
       bool cabelo=id.StartsWith("Hair_")||id.StartsWith("Eyebrows")||id.EndsWith("_Cabelo");
       bool pele=id=="SuperHero_Male"||id.EndsWith("_Pele");
       bool ranger=id.StartsWith("Male_Ranger");
       if(!cabelo&&!pele&&!ranger&&!id.EndsWith("_Arms"))continue;
       var mats=r.sharedMaterials;
       for(int j=0;j<mats.Length;j++){
          if(!cabelo&&!pele&&!ranger&&j==0)continue;
          Color tinta=cabelo?cabelos[h.cabelo]:ranger?(F==3?Cor("9377dc"):Color.white):peles[h.tez];
          if(!cabelo&&h.rosto==3&&!pele&&!ranger)tinta*=Cor("79b273");
          bloco.Clear();
          // O atlas de fantasia traz a cor original embutida em cada ilha UV.
          if(id.EndsWith("_Cabelo"))bloco.SetTexture("_BaseMap",Texture2D.whiteTexture);
          bloco.SetColor("_BaseColor",tinta);
          r.SetPropertyBlock(bloco,j);
       }
    }
 }
}
}
