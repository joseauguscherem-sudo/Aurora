using Aurora;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
class Verificar {
 static int total;
 static void Checar(bool ok,string s){if(!ok)throw new Exception(s);total++;}
 // Jogador-teste da investida: mesma composição do jogo (aviso parado, avanço com aceleração, varredura por quadro).
 // Devolve o instante do primeiro dano (-1 se não houve) e quantos danos ocorreram.
 static float SimularInvestida(float atraso,float raio,float ox,float oz,float ax,float az,Func<float,float[]> heroi,float protegidoAte,Func<float,float,float,float,bool> aberto,out int danos){
    float duracao=Investida.Duracao((float)Math.Sqrt((ax-ox)*(ax-ox)+(az-oz)*(az-oz)));
    float x=ox,z=oz,dt=1f/60,primeiro=-1;bool jaAcertou=false;danos=0;
    for(float t=0;t<atraso+duracao+.5f;t+=dt){
       if(t<atraso)continue;
       float u=Investida.Fracao(t-atraso,duracao);
       float nx=ox+(ax-ox)*u,nz=oz+(az-oz)*u;
       var h=heroi(t);
       if(Investida.Passou(x,z,nx,nz,h[0],h[1],raio,jaAcertou)){
          jaAcertou=true;
          if(Investida.Machuca(t,protegidoAte,aberto(ox,oz,h[0],h[1]))){danos++;if(primeiro<0)primeiro=t;}
       }
       x=nx;z=nz;
       if(u>=1)break;
    }
    return primeiro;
 }
 static float[] Em(float x,float z){return new float[]{x,z};}
 static void Main(){
   var a=new Heroi{nome="Ana"};var b=new Heroi{nome="Beto"};
   bool recuo;
   Checar(Ritmo.Direcao(180,true,out recuo)==0&&recuo,"recuar de frente");
   Checar(Ritmo.Direcao(-135,true,out recuo)==45&&recuo,"recuar em diagonal");
   Checar(Ritmo.Direcao(-90,false,out recuo)==-90&&!recuo,"virar para o lado");
   Checar(Ritmo.Direcao(180,false,out recuo)==180&&!recuo,"virar de costas");
   Checar(Ritmo.Apoio(0)==1&&Ritmo.Apoio(.17f)==0,"apoio do pé");
   Checar(Ritmo.Velocidade(5.8f,false,false)>Ritmo.Velocidade(2.9f,false,false),"desacelerar");
   Checar(Ritmo.Velocidade(9,true,false)<=2.35f&&Ritmo.Velocidade(9,false,true)>1,"limite de passada");
   Checar(Ritmo.VelocidadeCorrida>5.8f&&Ritmo.VelocidadeCorrida<=9,"corrida mais rápida que o trote e não mais que os 9 m/s antigos");
   Checar(Ritmo.Velocidade(Ritmo.VelocidadeCorrida,false,true)>.8f&&Ritmo.Velocidade(Ritmo.VelocidadeCorrida,false,true)<1.2f,"o clipe de corrida roda perto da velocidade natural na corrida padrão");
   Checar(Ritmo.Velocidade(7.5f,false,true,7f)>Ritmo.Velocidade(7.5f,false,true,8.35f),"velocidade natural menor roda o clipe mais rápido");
   Checar(Enquadramento.Tensao(0,true,.3f)>0&&Enquadramento.Tensao(0,true,.3f)<1&&Enquadramento.Tensao(0,true,.7f)==1,"a tensão da câmera sobe sem pular");
   Checar(Enquadramento.Tensao(1,false,.3f)>0&&Enquadramento.Tensao(1,false,.3f)<1&&Enquadramento.Tensao(1,false,1.7f)==0,"a tensão da câmera desce mais devagar do que sobe");
   Checar(Math.Abs(Enquadramento.Distancia(6.7f,0,false)-5.695f)<.01f&&Math.Abs(Enquadramento.Distancia(6.7f,1,false)-7.37f)<.01f,"câmera a 5,7 m na exploração e 7,4 m no combate");
   Checar(Enquadramento.Distancia(6.7f,1,true)<Enquadramento.Distancia(6.7f,1,false)&&Enquadramento.Ombro(true)>0&&Enquadramento.Ombro(false)==0,"ao mirar a câmera fica mais perto que no combate e passa para o ombro");
   Checar(Enquadramento.FocoAbaixo(0,false)>0&&Enquadramento.FocoAbaixo(1,false)>Enquadramento.FocoAbaixo(0,false)&&Enquadramento.FocoAbaixo(.5f,false)<Enquadramento.FocoAbaixo(1,false),"o foco desce mais no combate, aos poucos");
   Checar(Enquadramento.Campo(true)<Enquadramento.Campo(false)&&Enquadramento.Campo(true)>=50,"a mira estreita pouco o campo de visão (antes 39 graus)");
   Checar(Enquadramento.Inclinacao(1.5f,22,7.4f,7.4f)>8&&Enquadramento.Inclinacao(1.5f,22,7.4f,7.4f)<14,"a lente inclina cerca de 11 graus no combate");
   Checar(Enquadramento.Inclinacao(1.5f,22,7.4f,.6f)<1.5f&&Enquadramento.Inclinacao(0,22,7.4f,7.4f)==0,"câmera encostada pela colisão quase não inclina");
   Checar(Contato.CruzaCasa(0,-7,0,7)&&Contato.CruzaCasa(8,1,-8,1),"paredes da vila");
   Checar(!Contato.CruzaCasa(4.45f,0,4.45f,7)&&!Contato.CruzaCasa(7,0,5,0),"fora ou tangente");
   Checar(Contato.CruzaCasa(5,4,0,4)&&!Contato.CruzaCasa(8,2,2,8),"cantos e diagonais");
   Checar(Contato.NaMira(4,4,.65f,true)&&!Contato.NaMira(4.01f,4,1,true),"limite de contato");
   Checar(!Contato.NaMira(.45f,4,-1,true)&&!Contato.NaMira(10,26,.6f,false),"fora do campo de ataque");
   Checar(Contato.Viagem(24,false)>Contato.Viagem(2,false)&&Contato.Viagem(20,true)<Contato.Viagem(20,false),"viagem dos disparos");
   var salto=new Salto();
   Checar(salto.Comecar(2)&&!salto.Comecar(2),"um salto por vez");
   Checar(salto.Avancar(.05f,2)==2,"preparação no chão");
   float alturaMax=2;
   for(int i=0;i<80;i++)alturaMax=Math.Max(alturaMax,salto.Avancar(.01f,2));
   Checar(!salto.Ativo&&alturaMax>3.1f&&alturaMax<3.2f&&salto.Altura==2,"altura e retorno do salto");
   salto.Comecar(.16f);
   for(int i=0;i<24;i++)salto.Avancar(1f/30,-1.05f);
   Checar(!salto.Ativo&&salto.Altura==-1.05f,"pouso em desnível");
   salto.Comecar(0);
   for(int i=0;i<18;i++)salto.Avancar(1f/30,.045f*i);
   Checar(!salto.Ativo&&salto.Altura>0,"pouso no aclive");
   salto.Reiniciar();Checar(!salto.Ativo&&salto.Velocidade==0,"limpar salto");
   Checar(Contato.Prioridade(16,1,true)<Contato.Prioridade(5,.8f,true),"mira prioriza o centro");
   Checar(Contato.Prioridade(16,1,false)>Contato.Prioridade(5,.8f,false),"prioridade por proximidade sem mira");
   for(int i=0;i<Especie.Lista.Length;i++){
      var especies=Especie.Lista[i];
      var clipes=GestosDaEspecie.Escolher(especies,true,0);
      Checar(!string.IsNullOrEmpty(clipes.corrida)&&!string.IsNullOrEmpty(clipes.queda)&&clipes.ponto>.2f&&clipes.ponto<.9f,"movimentos de "+especies.nome);
      if(especies.Dragao)Checar(clipes.ataque!=GestosDaEspecie.Escolher(especies,false,1).ataque,"alternar ataques do dragão");
   }
   Checar(Investida.PercorreLinha(Instinto.Voo)&&Investida.PercorreLinha(Instinto.Investida)&&!Investida.PercorreLinha(Instinto.Raio),"avanço físico");
   Checar(!Investida.Alcancou(0,7,0,1,1.7f),"ainda fora do contato");
   Checar(Investida.Alcancou(.8f,2,0,4,1.7f)&&!Investida.Alcancou(1.8f,2,0,4,1.7f),"passagem entre quadros e desvio");
   Checar(Investida.Alcancou(1,0,0,0,1)&&!Investida.Alcancou(1.5f,0,0,0,1),"posição parada");
   Checar(Investida.Fracao(-1,.5f)==0&&Investida.Fracao(9,.5f)==1&&Investida.Fracao(.25f,.5f)<.5f,"aceleração");
   Checar(Investida.Duracao(2)<Investida.Duracao(10)&&Investida.Duracao(10)<1,"distância da investida");
   Checar(Perigo.Contem(0,6,0,0,0,10,1.7f,true)&&Perigo.Contem(1.7f,6,0,0,0,10,1.7f,true)&&!Perigo.Contem(1.8f,6,0,0,0,10,1.7f,true)&&!Perigo.Contem(0,-2,0,0,0,10,1.7f,true),"perigo: a faixa acaba nas pontas e na meia largura");
   Checar(Perigo.Contem(0,0,9,9,3,4,6,false)&&!Perigo.Contem(0,0,9,9,3,4,4.9f,false)&&Math.Abs(Perigo.Distancia(0,10,5,5,0,0,false)-10)<.0001f,"perigo: o círculo vale em torno do alvo, não da criatura");
   // Muralha de gelo: o dragão pousado em (0,0), o herói em (0,14), eixo ao longo de +z.
   Func<float,float,bool> aberto=(x1,z1)=>true;
   var muro=Muralha.Montar(0,0,0,14,11,aberto);
   Checar(muro!=null&&muro.Pecas==3&&Math.Abs(muro.cx)<.001f&&Math.Abs(muro.cz-7)<.001f,"muralha: três blocos no meio do caminho");
   Checar(Muralha.LarguraCorredor>=3.5f&&Math.Abs(muro.CentroDoCorredor(0)+muro.CentroDoCorredor(1))<.001f&&muro.CentroDoCorredor(1)>Muralha.MeioBloco,"muralha: dois corredores largos e simétricos");
   Checar(!muro.Cruza(0,0,0,14),"muralha: sem colisão antes de subir");
   for(int i=0;i<muro.Pecas;i++)muro.altura[i]=1;
   Checar(muro.Cruza(0,0,0,14)&&muro.Cruza(0,0,4.2f,14),"muralha: o bloco bloqueia o sopro e o tiro em linha reta");
   Checar(!muro.Cruza(4.2f,0,4.2f,14)&&!muro.Cruza(-4.2f,0,-4.2f,14),"muralha: os corredores deixam passar");
   // Rota segura do herói até o dragão pelo corredor do lado oposto ao perigo.
   muro.perigo=0;int seguro=1-muro.perigo;float sx=muro.px*muro.CentroDoCorredor(seguro),sz=muro.pz*muro.CentroDoCorredor(seguro);
   Checar(!muro.Cruza(0,14,sx,9.5f)&&!muro.Cruza(sx,9.5f,sx,4.5f)&&!muro.Cruza(sx,4.5f,0,0),"muralha: o corredor seguro liga o herói ao dragão");
   Checar(Math.Abs(sx)>4&&sz==0,"muralha: o corredor seguro fica a 4 m ou mais do eixo");
   float qx=0,qz=14;muro.Empurrar(ref qx,ref qz,Muralha.MeioHeroi);
   Checar(qx==0&&qz==14&&muro.Distancia(0,14,1)>6,"muralha: nasce longe do herói e não o empurra");
   float rx=.5f,rz=7.2f;muro.Empurrar(ref rx,ref rz,Muralha.MeioHeroi);
   Checar(muro.Distancia(rx,rz,1)>=Muralha.MeioHeroi-.01f,"muralha: quem está dentro do bloco sai pelo lado mais perto");
   var sobre=Muralha.Montar(0,0,0,14,11,aberto);for(int i=0;i<sobre.Pecas;i++)sobre.altura[i]=1;
   sobre.OmitirPerto(0,7,.95f);float ox=0,oz=7;sobre.Empurrar(ref ox,ref oz,Muralha.MeioHeroi);
   Checar(!sobre.viva[1]&&sobre.viva[0]&&sobre.viva[2]&&ox==0&&oz==7,"muralha: herói em cima da linha: o bloco some, ele não se move");
   var apertada=Muralha.Montar(0,0,0,14,11,(x1,z1)=>Math.Abs(x1)<5);
   Checar(apertada!=null&&apertada.Pecas==1,"muralha: sem espaço nas pontas ela encolhe");
   Checar(Muralha.Montar(0,0,0,14,11,(x1,z1)=>false)==null&&Muralha.Montar(0,0,0,6,11,aberto)==null,"muralha: sem espaço ou perto demais não nasce");
   float k0,k1,k2,k3,kr;muro.Corredor(1,out k0,out k1,out k2,out k3,out kr);
   Checar(Math.Abs(k3-k1-2*Muralha.ProfundidadeCorredor)<.01f&&kr>=Muralha.LarguraCorredor/2,"muralha: a faixa de gelo cobre o corredor inteiro");
   Checar(Investida.Passou(0,0,0,12,0,6,1.7f,false)&&!Investida.Passou(0,0,0,12,5,6,1.7f,false)&&!Investida.Passou(0,0,0,12,0,6,1.7f,true),"investida: quadro longo (travada) não pula o herói e o golpe acerta uma vez");
   Checar(Investida.Machuca(1,1,true)&&!Investida.Machuca(.9f,1,true)&&!Investida.Machuca(2,1,false),"investida: dano só fora da esquiva e sem parede");
   // Jogador-teste: javali (atraso 1,2 s, raio 1,7) e corvo (0,78 s, raio 1,6) numa faixa de 10 m ao longo de +z.
   Func<float,float,float,float,bool> livre=(a1,b1,c1,d1)=>true;
   int danos;
   foreach(var golpe in new[]{new[]{1.2f,1.7f},new[]{.78f,1.6f}}){
      float atraso=golpe[0],raio2=golpe[1];
      float quando=SimularInvestida(atraso,raio2,0,0,0,10,t=>Em(0,6),0,livre,out danos);
      Checar(danos==1&&quando>=atraso,"investida: parado na faixa leva um único dano, só depois do aviso");
      Checar(quando<atraso+.6f,"investida: o contato vem logo após o avanço começar");
      SimularInvestida(atraso,raio2,0,0,0,10,t=>Em(raio2+1.5f,6),0,livre,out danos);
      Checar(danos==0,"investida: ao lado da faixa não há dano");
      SimularInvestida(atraso,raio2,0,0,0,10,t=>t<atraso-.2f?Em(0,6):Em(4,6),0,livre,out danos);
      Checar(danos==0,"investida: sair da faixa durante o aviso evita o golpe");
      SimularInvestida(atraso,raio2,0,0,0,10,t=>Em(0,2+(t-atraso)*0),0,livre,out danos);
      Checar(danos==1,"investida: quem está no começo da faixa também é atingido uma vez");
      SimularInvestida(atraso,raio2,0,0,0,10,t=>t<atraso+.45f?Em(5,6):Em(0,2),0,livre,out danos);
      Checar(danos==0,"investida: entrar na faixa depois que a criatura já passou não machuca");
      SimularInvestida(atraso,raio2,0,0,0,10,t=>Em(0,6),atraso+.5f,livre,out danos);
      Checar(danos==0,"investida: a esquiva protege a passagem e o golpe não volta depois");
      SimularInvestida(atraso,raio2,0,0,0,10,t=>Em(0,6),atraso-.1f,livre,out danos);
      Checar(danos==1,"investida: sem proteção na hora da passagem o dano acontece");
      Checar(atraso>=.6f,"investida: o aviso dá tempo de reagir");
   }
   Func<float,float,float,float,bool> semParede=(x0,z0,x1,z1)=>!Contato.CruzaCasa(x0,z0,x1,z1);
   SimularInvestida(1.2f,1.7f,0,9,0,-3,t=>Em(0,-4.4f),0,livre,out danos);
   Checar(danos==1,"parede: sem casa no caminho o herói atrás do alvo leva o golpe");
   SimularInvestida(1.2f,1.7f,0,9,0,-3,t=>Em(0,-4.4f),0,semParede,out danos);
   Checar(danos==0,"parede: casa entre a criatura e o herói bloqueia o dano");
   foreach(var especie in Especie.Lista)
      Checar(new Decisao(especie.ia,new Rival(),2,0,1,true,true,0).atraso>=.6f,"aviso mínimo de "+especie.nome);
   var dragoes=new HashSet<string>();
   foreach(var tipo in new[]{Instinto.Fogo,Instinto.Gelo,Instinto.Raio,Instinto.Acido,Instinto.Vulcao}){
      var d1=new Decisao(tipo,new Rival(),8,0,1,true,true,0);
      Checar(dragoes.Add(d1.linha+"/"+d1.alcance+"/"+d1.raio+"/"+d1.atraso),"dragões com golpes distintos: "+tipo);
   }
   // Piso por pose: sobe só o que atravessaria a plataforma e nunca desce a criatura.
   var fundo=new float[]{-.2f,-.1f,0,.1f,.2f};
   Checar(Math.Abs(Enquadre.Piso(fundo,0)-.2f)<.0001f&&Enquadre.Piso(fundo,.5f)==0&&Enquadre.Piso(fundo,1)==0,"enquadre: pose que mergulha sobe, pose acima do chão não");
   Checar(Math.Abs(Enquadre.Piso(fundo,.25f)-.1f)<.0001f&&Math.Abs(Enquadre.Piso(fundo,.125f)-.15f)<.0001f,"enquadre: o piso acompanha o clipe entre as fases");
   Checar(Math.Abs(Enquadre.Piso(new float[]{-.6f},.4f)-.6f)<.0001f&&Enquadre.Piso(null,.5f)==0&&Enquadre.Piso(new float[]{.3f},0)==0,"enquadre: piso sem medida ou com uma só fase");
   Checar(Enquadre.Piso(fundo,-5)==Enquadre.Piso(fundo,0)&&Enquadre.Piso(fundo,9)==Enquadre.Piso(fundo,1),"enquadre: fase fora do clipe");
   Checar(Math.Abs(Enquadre.Interpolar(new float[]{0,1,0},.25f)-.5f)<.0001f&&Enquadre.Interpolar(new float[]{3},.7f)==3&&Enquadre.Interpolar(null,.5f)==0,"enquadre: centro da pose acompanha o clipe");
   Checar(Enquadre.Reduzir(1.5f,1)==1,"enquadre: criatura que cabe não muda");
   Checar(Math.Abs(Enquadre.Reduzir(4,1)-.5f)<.0001f,"enquadre: altura demais encolhe");
   Checar(Math.Abs(Enquadre.Reduzir(1,3)-.5f)<.0001f,"enquadre: envergadura demais encolhe (asas cortadas)");
   Checar(Enquadre.Reduzir(4,6)==Enquadre.RaioMaximo/6&&Enquadre.Reduzir(4,6)<Enquadre.Reduzir(4,1),"enquadre: vale o limite mais apertado");
   var alturas=new float[1000];for(int i=0;i<1000;i++)alturas[i]=i<3?-50:1+i*.001f;
   Checar(Enquadre.Percentil(alturas,1000,.005f)>0&&Enquadre.Percentil(alturas,1000,0)==-50&&Enquadre.Percentil(new float[0],0,.5f)==0,"percentil ignora vértices soltos");
   var nomes=new HashSet<string>();
   for(int i=0;i<30;i++){
     var c=Caminhos.Lista[i];int f=i/5;
     Checar(c.familia==f&&nomes.Add(c.nome),"identidade");
     Checar(a.Liberado(i)==(i%5==0),"iniciais");
     Checar(!c.Divino(1),"escala inicial");
     var veterano=new Heroi();veterano.experiencia[f]=500000;
     Checar(veterano.Maestria(f)==80,"limite");
     Checar(veterano.Liberado(i)==(c.dificuldade<4),"prova de chefe");
     veterano.chefes=1;Checar(veterano.Liberado(i),"desbloqueio");
     Checar(c.Divino(32)==(c.dificuldade==4),"escala divina");
     Checar(c.Escala(80)>=c.Escala(20),"curva");
   }
   var r=a.Memoria(3);r.Venceu(true);r.Venceu(true);r.Venceu(false);
   Checar(b.Memoria(3).vitorias==0,"isolamento");
   Checar(a.Memoria(3).titulo.Contains("Flagelo"),"rival");
   var xml=new XmlSerializer(typeof(Heroi));var w=new StringWriter();xml.Serialize(w,a);
   var copia=(Heroi)xml.Deserialize(new StringReader(w.ToString()));
   Checar(copia.Memoria(3).vitorias==3,"memória serializável");
   a.Vitoria(3,5,true);Checar(a.xp==840&&a.chefes==1&&r.vitorias==0,"revanche");
   a.caminho=5;a.Vitoria(3,5,false);Checar(a.experiencia[0]==840&&a.experiencia[1]==70,"maestria separada");
   var adaptativo=new Rival();
   for(int i=0;i<20;i++)adaptativo.Observar(12);
   Checar(adaptativo.longe==6 && new Decisao(Instinto.Matilha,adaptativo,10,0,1,true,true,0).acao==Acao.Flanquear,"aprende distância");
   for(int i=0;i<4;i++)adaptativo.Observar(2);
   Checar(!adaptativo.EsperaDistancia && new Decisao(Instinto.Matilha,adaptativo,3,0,1,true,false,0).acao==Acao.Recuar,"muda estilo");
   foreach(var tipo in new[]{Instinto.Fogo,Instinto.Gelo,Instinto.Raio,Instinto.Acido,Instinto.Vulcao}){
      var area=new Decisao(tipo,adaptativo,8,0,.5f,true,true,2);
      var linha=new Decisao(tipo,adaptativo,8,0,.4f,true,true,3);
      Checar(!area.linha && linha.linha && area.atraso>1 && linha.atraso>1,"segunda fase "+tipo);
   }
   var vistos=new HashSet<Instinto>();
   foreach(var e in Especie.Lista){
     vistos.Add(e.ia);
     Checar(File.Exists("Assets/Resources/Arte/"+e.modelo+".fbx"),e.modelo);
     Checar(new Decisao(e.ia,r,55,0,1,true,true,0).acao==Acao.Voltar,"limite");
     Checar(new Decisao(e.ia,r,30,0,1,false,true,0).acao==Acao.Patrulhar,"patrulha");
     var d=new Decisao(e.ia,r,2,0,1,true,true,0);
     Checar(d.atraso>.4f&&d.raio>0&&d.alcance>0,"aviso");
   }
   Checar(vistos.Count==12,"instintos");
   Checar(new Decisao(Instinto.Matilha,r,10,0,1,true,true,1).acao==Acao.Flanquear,"flanco");
   Checar(new Decisao(Instinto.Matilha,r,2,0,.1f,true,false,1).acao==Acao.Recuar,"aprendizado");
   Checar(new Decisao(Instinto.Distancia,r,2,0,1,true,true,0).acao==Acao.Recuar,"distância");
   Checar(new Decisao(Instinto.Emboscada,r,12,0,1,false,true,0).acao==Acao.Patrulhar,"emboscada");
   var mineiro=new Heroi();
   for(int i=0;i<4;i++){
      Checar(!mineiro.Coletar(i,2)&&mineiro.Coletar(i,0)&&!mineiro.Coletar(i,2),"cofre fechado");
      Checar(mineiro.Coletar(i,1)&&mineiro.Coletar(i,2)&&!mineiro.Coletar(i,2),"cofre único");
   }
   Checar(mineiro.moedas==320&&mineiro.minerio==16&&!mineiro.Coletar(4,0)&&!mineiro.Coletar(-1,0),"tesouro");
   var antigo=new Heroi();antigo.ValidarVisual();
   Checar(antigo.rosto==0 && antigo.cabelo==0 && antigo.tez==0,"herói legado");
   var customizado=new Heroi{rosto=3,cabelo=5,tez=3,cor=5,modelo=2};
   customizado.ValidarVisual();customizado.Escolher(5);customizado.Fixar();
   Checar(customizado.rosto==3 && customizado.cabelo==5 && customizado.tez==3 && customizado.cor==5 && customizado.modelo==2,"aparência independe da classe");
   var corrompido=new Heroi{rosto=-1,cabelo=9,tez=7,cor=-1,modelo=4};corrompido.ValidarVisual();
   Checar(corrompido.rosto+corrompido.cabelo+corrompido.tez+corrompido.cor+corrompido.modelo==0,"limites do visual");
   var heroiEditado=new Heroi{caminho=0,classeFixa=1,nome="Estela",moedas=501,xp=67};
   heroiEditado.CopiarVisual(customizado);
   Checar(heroiEditado.rosto==3&&heroiEditado.cabelo==5&&heroiEditado.tez==3&&heroiEditado.modelo==2&&heroiEditado.cor==5,"aplicar visual");
   Checar(heroiEditado.classeFixa==1&&heroiEditado.caminho==0&&heroiEditado.nome=="Estela"&&heroiEditado.moedas==501&&heroiEditado.xp==67,"preservar o herói");
   var explorador=new Heroi();
   for(int id=0;id<24;id++)Checar(explorador.Explorar(id)&&!explorador.Explorar(id),"descoberta única");
   Checar(explorador.Descobertos==24 && explorador.minerio==24 && explorador.pocoes==19 && explorador.moedas==360,"tesouros");
   Checar(!explorador.Explorar(-1)&&!explorador.Explorar(24)&&new Heroi().Descobertos==0,"limites de exploração");
   var j=new Heroi{missao=1};
   Checar(!j.Entregar()&&!j.Comprar()&&!j.Forjar(),"início");
   for(int i=0;i<3;i++)j.Vitoria(i,1+i,false);
   Checar(j.Entregar()&&!j.Entregar()&&j.moedas==108,"recompensa única");
   Checar(j.Forjar()&&j.minerio==0&&j.moedas==48,"forja");
   j.missao=3;j.Vitoria(1,1,false);Checar(!j.Entregar(),"alfa errado");
   j.Vitoria(3,4,false);Checar(j.Entregar(),"alfa");
   j.missao=5;j.Vitoria(5,6,true);Checar(j.Entregar(),"chefe");
   j.xp=810;int saldo=j.moedas;Checar(j.Comprar()&&!j.Comprar()&&j.moedas==saldo-400,"escritura");
   Console.WriteLine(total+" verificacoes OK");
 }
}
