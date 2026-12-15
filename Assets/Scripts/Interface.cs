using UnityEngine;
using System.IO;
namespace Aurora {
public partial class Jogo {
 int aba;
 Color ouro=Cor("f2cd85"),fundo=Cor("101c26"),claro=Cor("e6e4dc");
 void Caixa(float x,float y,float w,float a,Color c){
    GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,a),Texture2D.whiteTexture);GUI.color=Color.white;
 }
 void Texto(float x,float y,string s,int tam,Color c,float w=600){
    var st=new GUIStyle(GUI.skin.label){fontSize=tam,alignment=TextAnchor.MiddleLeft};
    st.normal.textColor=c;GUI.Label(new Rect(x,y,w,tam+14),s,st);
 }
 bool Botao(float x,float y,float w,string s,bool ativo=false,bool liberado=true){
    var r=new Rect(x,y,w,43);bool sobre=r.Contains(Event.current.mousePosition);
    Caixa(x,y,w,43,ativo?Cor("765634"):sobre&&liberado?Cor("365968"):Cor("203441"));
    if(ativo||sobre&&liberado)Caixa(x,y,3,43,ouro);
    Texto(x+12,y+6,s,16,liberado?ativo?ouro:claro:Cor("8a9ba2"),w-17);
    return liberado&&GUI.Button(r,"",GUIStyle.none);
 }
 void OnGUI(){
    if(filmar)return;
    float fator=Mathf.Min(Screen.width/1280f,Screen.height/720f);
    GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*fator)/2,(Screen.height-720*fator)/2,0),Quaternion.identity,Vector3.one*fator);
    if(tela==Tela.Mundo){Hud(fator);return;}
    if(tela==Tela.Maestria){Maestria();return;}
    Caixa(50,52,495,616,new Color(.04f,.09f,.13f,.96f));Caixa(50,52,495,3,ouro);
    Texto(88,87,"A U R O R A",47,ouro);Texto(91,148,"O A K H A V E N    /    AS OITO FRONTEIRAS",14,claro);
    switch(tela){
     case Tela.Inicio:
        int i=PlayerPrefs.GetInt("ultimo",1);
        if(Botao(90,244,410,"Continuar",true,File.Exists(Arquivo(i))||File.Exists(Arquivo(i)+".bak"))){
           var salvo=Ler(i);if(salvo!=null)Entrar(i,salvo);else Aviso("Não foi possível ler este progresso.");
        }
        if(Botao(90,301,410,"Criar ou carregar personagem"))Menu(Tela.Slots);
        if(Botao(90,358,410,"Configurações")){volta=tela;Menu(Tela.Opcoes);}
        if(Botao(90,415,410,"Sair"))Application.Quit();
        Texto(90,585,"PROTÓTIPO LOCAL    /    0.1",13,ouro);break;
     case Tela.Slots:
        Texto(90,201,"Viajantes",24,ouro);
        for(int n=1;n<=3;n++){
           var a=Ler(n);bool ocupado=File.Exists(Arquivo(n))||File.Exists(Arquivo(n)+".bak");
           if(Botao(90,190+n*78,410,n+"    "+(a==null?ocupado?"Arquivo ilegível • preservado":"Novo personagem":a.nome+"   /   Nv. "+a.Nivel+"   "+a.Classe.nome),false,a!=null||!ocupado)){
             if(a!=null)Entrar(n,a);else{slot=n;h=new Heroi();nome="";Menu(Tela.Criar);}
           }
        }
        if(Botao(90,545,410,"Voltar"))Menu(Tela.Inicio);break;
     case Tela.Criar:
        Texto(90,192,"Nome do viajante",16,ouro);
        nome=GUI.TextField(new Rect(90,231,410,34),nome,18);
        for(int j=0;j<6;j++)if(Botao(90+(j%2)*210,285+j/2*50,200,Caminhos.Familias[j],F==j)){h.caminho=j*5;Vestir();}
        for(int j=0;j<3;j++)if(Botao(707+142*j,603,136,new[]{"Da classe","Viajante","Patrulheiro"}[j],h.modelo==j)){h.modelo=j;Vestir();}
        Caixa(707,655,420,34,fundo);Texto(723,658,"Segure o botão direito e arraste para girar",15,claro);
        Texto(90,443,"Cor do manto",16,claro);
        for(int j=0;j<6;j++){
            Caixa(250+40*j,445,32,26,tons[j]);if(h.cor==j)Caixa(250+40*j,474,32,3,ouro);
            if(GUI.Button(new Rect(250+40*j,445,32,26),"",GUIStyle.none)){h.cor=j;Vestir();}
        }
        if(Botao(90,493,410,"Treinar no pátio   /   "+Caminhos.Familias[F],true,nome.Trim().Length>0)){h.nome=nome.Trim();treino=true;Entrar(slot,h);}
        if(PlayerPrefs.GetInt("patioConcluido",0)==1&&Botao(90,543,410,"Pular treino e confirmar",false,nome.Trim().Length>0)){h.nome=nome.Trim();Menu(Tela.Confirmar);}
        if(Botao(90,595,410,"Voltar")){h=null;slot=0;Menu(Tela.Slots);}break;
     case Tela.Confirmar:
        Texto(90,230,Caminhos.Familias[F]+"    /    "+h.nome,28,ouro);
        Texto(90,304,"A classe fica fixa neste personagem.",19,claro);
        Texto(90,341,"Os caminhos podem ser revistos na maestria.",16,claro);
        if(Botao(90,419,410,"Confirmar e partir para a primeira missão",true))Confirmar();
        if(Botao(90,477,410,"Voltar"))Menu(treino?Tela.Mundo:Tela.Criar);
        break;
     case Tela.Pausa:
        if(Botao(90,230,410,"Retomar"))Menu(Tela.Mundo);
        if(Botao(90,284,410,"Caminhos e montarias"))Menu(Tela.Maestria);
        if(Botao(90,338,410,"Configurações")){volta=tela;Menu(Tela.Opcoes);}
        if(Botao(90,392,410,"Salvar e voltar ao início")){Salvar();Menu(Tela.Inicio);slot=0;h=null;}
        break;
     case Tela.Opcoes:
        Texto(90,230,"Sensibilidade",18,claro);sens=GUI.HorizontalSlider(new Rect(90,275,410,25),sens,.4f,6);
        Texto(90,315,"Volume",18,claro);AudioListener.volume=GUI.HorizontalSlider(new Rect(90,364,410,25),AudioListener.volume,0,1);
        for(int j=0;j<3;j++)if(Botao(90+138*j,420,133,new[]{"Leve","Médio","Alto"}[j],qualidade==j))qualidade=j;
        if(Botao(90,528,410,"Aplicar e voltar",true)){PlayerPrefs.SetFloat("sens",sens);PlayerPrefs.SetInt("qualidade",qualidade);PlayerPrefs.SetFloat("som",AudioListener.volume);PlayerPrefs.Save();Ajustar();Menu(volta);}break;
    }
    if(Time.unscaledTime<avisoAte)Texto(90,622,aviso,13,ouro);
 }
 void Maestria(){
    Caixa(45,45,1190,630,fundo);
    Texto(85,68,"Caminhos de "+h.nome,30,ouro);
    Texto(85,118,"Classe permanente. Mude de caminho fora de combate sem perder maestria.",16,claro);
    aba=F;Texto(85,175,Caminhos.Familias[F]+"    /    Maestria "+h.Maestria(F),23,tons[F]);
    for(int j=0;j<5;j++){
       int id=aba*5+j;var c=Caminhos.Lista[id];bool ok=h.Liberado(id);
       if(Botao(85,244+j*58,335,c.nome,h.caminho==id,ok&&tempo>=combate)){
          if(h.Escolher(id)){Vestir();Salvar();}
       }
       Texto(445,250+j*58,c.suprema,17,tons[aba]);
       Texto(810,250+j*58,ok?tempo<combate?"Em combate":"Disponível":"Maestria "+c.Requisito+(c.dificuldade==4?" + vencer um chefe":""),15,claro);
    }
    for(int j=0;j<4;j++)if(Botao(85+225*j,560,216,nomesMontaria[j],h.montaria==j,tempo>=combate)){h.montaria=j;Vestir();Salvar();}
    if(Botao(995,560,190,"Voltar"))Menu(Tela.Mundo);
    Texto(85,618,"G   Montar ou descer     /     Alt   Esquivar     /     Shift   Correr     /     Mouse   Atacar e ajustar câmera",15,ouro);
 }
 void Hud(float escala){
    if(gruta>=0)PainelGruta();else if(treino)PainelPatio();else MostrarJornada();
    Caixa(24,24,328,103,fundo);Texto(39,29,h.nome+"    /    Nv. "+h.Nivel+"   •   "+h.moedas+" moedas",16,ouro);
    Texto(39,58,(treino?Caminhos.Familias[F]:h.Classe.nome)+"   /   Maestria "+h.Maestria(F),15,claro);
    Caixa(40,94,294*vida/MaxVida,9,Cor("cf5350"));Caixa(40,109,294*energia/100,4,tons[F]);
    int reg=Mathf.RoundToInt(Mathf.Atan2(jogador.position.x,jogador.position.z)*Mathf.Rad2Deg/45);
    if(!treino){Caixa(948,21,315,103,fundo);Texto(966,27,gruta>=0?nomesGruta[gruta]:jogador.position.magnitude<35?"Oakhaven":regioes[(reg+8)%8],21,ouro);
    Texto(966,62,"Tab   Caminhos    /    Esc   Pausa",15,claro);
    Texto(966,90,gruta>=0?"T   Interagir":"G   "+nomesMontaria[h.montaria],15,claro);}
    foreach(var a in inimigos){
       if(a.hp<=0||(a.t.position-jogador.position).sqrMagnitude>1225)continue;
       var p=cam.WorldToScreenPoint(a.t.position+Vector3.up*(a.e.altura+.4f));if(p.z<=0)continue;
       float x=640+(p.x-Screen.width/2)/escala-95,y=360-(p.y-Screen.height/2)/escala;
       if(x<357 && y<318 && y>0)y=320;
       if(x+205>946 && y<126 && y>0)y=130;
       Caixa(x,y,205,31,fundo);Texto(x+5,y,a.nivel+"  "+(a.memoria.vitorias>0?a.memoria.titulo:a.e.nome),14,a.chefe?ouro:claro);
       Caixa(x,y+28,205*a.hp/a.max,4,Cor("e35744"));
       if(a.furia || a.impacto>tempo){
          Caixa(x,y+33,205,22,fundo);
          string acao=a.impacto>tempo?(a.golpe.linha?"Saia da linha":"Saia do círculo"):"Fúria";
          Texto(x+5,y+32,(a.furia && a.impacto>tempo?"Fúria • ":"")+acao,13,ouro);
          if(a.impacto>tempo)Caixa(x,y+54,205*Mathf.Clamp01(1-(a.impacto-tempo)/a.golpe.atraso),3,ouro);
       }
    }
    for(int j=0;j<5;j++){
       Caixa(447+j*78,626,72,54,fundo);
       Texto(466+j*78,638,!treino&&j>h.Maestria(F)?"M"+j:espera[j]>tempo?Mathf.CeilToInt(espera[j]-tempo).ToString():new[]{"M1","Q","E","F","R"}[j],18,tons[F]);
    }
    if(Time.unscaledTime<avisoAte){Caixa(363,115,552,40,fundo);Texto(380,120,aviso,16,ouro);}
    Caixa(447,680,384,35,fundo);Texto(459,682,montado?"Desça da montaria para atacar":"R   "+h.Classe.suprema,14,claro);
    Caixa(16,652,318,41,fundo);Texto(24,657,"Vida "+Mathf.CeilToInt(vida)+" / "+(int)MaxVida+"    •    Barreira "+Mathf.CeilToInt(escudo),15,claro);
 }
}
}
