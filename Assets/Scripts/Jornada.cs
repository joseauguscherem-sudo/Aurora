using UnityEngine;
namespace Aurora {
public partial class Jogo {
 readonly Vector3 brenna=new Vector3(2,0,9),sitio=new Vector3(-5,0,-36),ferreiro=new Vector3(-6,0,4);
 string acao="";
 Transform destino;
 void Vila(){
    var lider=Modelo("elfo_arcanista",null,1.82f);lider.position=brenna;lider.forward=Vector3.back;Animar(lider,"Idle");
    var artesao=Modelo("meshy_capitao",null,1.92f);artesao.position=ferreiro;artesao.forward=Vector3.right;Animar(artesao,"Idle");
    var fonte=new Vector3(5,0,9);
    Forma(PrimitiveType.Cylinder,fonte,new Vector3(4,.62f,4),Cor("908985"));
    Forma(PrimitiveType.Cylinder,fonte+Vector3.up*.63f,new Vector3(3.6f,.02f,3.6f),Cor("4eabbc"));
    Forma(PrimitiveType.Cylinder,fonte+Vector3.up,new Vector3(.52f,1.1f,.52f),Cor("b6ab93"));
    Forma(PrimitiveType.Cube,ferreiro+Vector3.forward+Vector3.up*.5f,new Vector3(1.6f,1,1),Cor("403838"));
    Forma(PrimitiveType.Cylinder,sitio-Vector3.right*2,new Vector3(2,.34f,2),Cor("574241"));
    Forma(PrimitiveType.Sphere,sitio-Vector3.right*2+Vector3.up*.5f,Vector3.one*.85f,Cor("ff9933"));
    destino=Forma(PrimitiveType.Cube,brenna+Vector3.up*2.6f,Vector3.one*.32f,ouro);
 }
 Vector3 Objetivo(){
    if(h.missao==1&&h.progresso<3){
       foreach(var b in inimigos)if(b.memoria.id<3&&b.hp>0)return b.t.position;
       return Norte(0)*47;
    }
    if(h.missao==3&&h.progresso==0)return inimigos[3].t.position;
    if(h.missao==5&&h.progresso==0)return inimigos[5].t.position;
    if(h.missao>=6)return h.terreno?inimigos[11].t.position:sitio;
    return brenna;
 }
 string ObjetivoTexto(){
    if(h.missao==1&&h.progresso<3)return "Lobos na trilha    "+h.progresso+"/3";
    if(h.missao==3&&h.progresso==0)return "Derrote o Alfa da Mata";
    if(h.missao==5&&h.progresso==0)return "Derrube um líder regional";
    if(h.missao>=6)return h.terreno?"Enfrente o Ancestral do Fogo":"Conquiste o Sítio dos Campos";
    return "Fale com Brenna na fonte";
 }
 void Jornada(float dt){
    var p=jogador.position;
    destino.position=Objetivo()+Vector3.up*(2.7f+.15f*Mathf.Sin(tempo*2));
    destino.Rotate(25*dt,80*dt,0);
    bool falar=(p-brenna).magnitude<4,comprar=(p-sitio).magnitude<4,melhorar=(p-ferreiro).magnitude<4;
    acao=falar?"Brenna   /   Conversar":comprar?h.terreno?"Fogueira   /   Descansar":"Sítio dos Campos   /   Nível 4 e 400 moedas":melhorar?"Ferreiro   /   3 minérios e 60 moedas":"";
    BuscarLocal(p);DetectarPortal(p);
    if(Input.GetKeyDown(KeyCode.Alpha1)&&h.pocoes>0&&vida<MaxVida){
       h.pocoes--;vida=Mathf.Min(MaxVida,vida+MaxVida*.45f);Salvar();
    }
    if(!Input.GetKeyDown(KeyCode.T)||acao=="")return;
    if(tempo<combate){Aviso("Termine o combate primeiro.");return;}
    if(entrada>=0&&(p-bocas[entrada]).magnitude<5){AbrirGruta(entrada);return;}
    if(distanciaLocal<4){Descobrir();return;}
    if(falar){
       if(h.missao>=6)Aviso("A trilha está livre. O norte ainda teme o dragão.");
       else if(h.missao%2==0){
          h.missao++;Aviso(new[]{"","Afaste os três lobos da estrada do norte.","","O alfa ficou para trás. Procure as pegadas.","","Vença um líder e volte à fonte."}[h.missao]);
       }else Aviso(h.Entregar()?"Contrato cumprido! Use T para continuar.":ObjetivoTexto());
    }else if(comprar){
       if(h.terreno){vida=MaxVida;h.descanso=true;Aviso("Você voltará à fogueira se cair.");}
       else Aviso(h.Comprar()?"Terreno adquirido! Descanse para ativar.":"Requer nível 4 e 400 moedas.");
    }else Aviso(h.Forjar()?"Forja +"+h.forja+"   •   +3 de ataque":h.forja==10?"Aprimoramento máximo.":"Faltam moedas ou minério.");
    Salvar();
 }
 void MostrarJornada(){
    MostrarLocal();IndicarGruta();
    Vector3 v=Objetivo()-jogador.position;
    float ang=Vector3.SignedAngle(jogador.forward,v,Vector3.up);
    string rumo=Mathf.Abs(ang)<14?"Em frente":Mathf.Abs(ang)>155?"Atrás":ang<0?"Esquerda":"Direita";
    Caixa(24,140,328,97,fundo);
    Texto(38,146,ObjetivoTexto(),17,ouro);Texto(38,177,rumo+"   /   "+Mathf.RoundToInt(v.magnitude)+" m",14,claro);
    Texto(38,203,"1   Poção ×"+h.pocoes+"    •    Minério "+h.minerio+"    •    Forja +"+h.forja,14,claro);
    if(acao!=""){Caixa(407,562,470,42,fundo);Texto(425,567,"T    "+acao,16,ouro);}
 }
}
}
