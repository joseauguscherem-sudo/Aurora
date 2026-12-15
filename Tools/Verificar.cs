using Aurora;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
class Verificar {
 static int total;
 static void Checar(bool ok,string s){if(!ok)throw new Exception(s);total++;}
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
