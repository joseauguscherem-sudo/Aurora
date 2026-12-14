using System;
namespace Aurora {
public enum Dom { Barreira, Gelo, Onda, Impacto, Cortes, Perfurar, Rajada, Estrelas, Fera, Raizes, Fogo, Raio, Tempo, Sombra, Veneno, Fios, Dreno, Cura, Profecia, Luz, Voo, Mortos, Dragao, Elementais, Espiritos }
public class Caminho {
    public string nome, suprema;
    public Dom dom;
    public int familia, dificuldade;
    public Caminho(int f,string n,Dom d,string r,int grau) {familia=f; nome=n; dom=d; suprema=r; dificuldade=grau;}
    public int Requisito {get{return new[]{0,3,6,10,16}[dificuldade];}}
    public float Escala(int maestria) {return Math.Min(6f,1+Math.Max(0,maestria-Requisito)*(.035f+dificuldade*.037f));}
    public bool Divino(int m){return dificuldade==4 && m>=32;}
}
public static class Caminhos {
 public static readonly string[] Familias={"Guerreiro","Arqueiro","Mago","Assassino","Sacerdote","Invocador"};
 public static readonly Caminho[] Lista={
 new Caminho(0,"Cavaleiro Sagrado",Dom.Barreira,"Mandato do Arcanjo",0),
 new Caminho(0,"Berserker Glacial",Dom.Gelo,"Avalanche",1),
 new Caminho(0,"Espadachim do Lago",Dom.Onda,"Maré das Cem Lâminas",2),
 new Caminho(0,"Cavaleiro Gigante",Dom.Impacto,"Julgamento dos Titãs",4),
 new Caminho(0,"Mestre das Lâminas",Dom.Cortes,"Vendaval de Aço",3),
 new Caminho(1,"Franco-atirador",Dom.Perfurar,"Flecha do Horizonte",0),
 new Caminho(1,"Besteiro",Dom.Rajada,"Salva de Ferro",1),
 new Caminho(1,"Arqueiro Celestial",Dom.Estrelas,"Queda do Firmamento",4),
 new Caminho(1,"Caçador de Feras",Dom.Fera,"Chamado da Alcateia",2),
 new Caminho(1,"Arqueiro Druida",Dom.Raizes,"Bosque Vivo",3),
 new Caminho(2,"Piromante",Dom.Fogo,"Supernova",0),
 new Caminho(2,"Glacial",Dom.Gelo,"Era Glacial",1),
 new Caminho(2,"Trovoante",Dom.Raio,"Tempestade Azul",2),
 new Caminho(2,"Cronomante",Dom.Tempo,"Último Segundo",4),
 new Caminho(2,"Umbramante",Dom.Sombra,"Noite Sem Fim",3),
 new Caminho(3,"Mestre das Sombras",Dom.Sombra,"Domínio do Eclipse",0),
 new Caminho(3,"Venenista",Dom.Veneno,"Névoa Letal",1),
 new Caminho(3,"Tecelão",Dom.Fios,"Catedral de Fios",2),
 new Caminho(3,"Demônio da Noite",Dom.Dreno,"Lua de Sangue",4),
 new Caminho(3,"Ceifador",Dom.Cortes,"Colheita",3),
 new Caminho(4,"Clérigo",Dom.Cura,"Santuário",0),
 new Caminho(4,"Oráculo",Dom.Profecia,"Destino Selado",2),
 new Caminho(4,"Exorcista",Dom.Luz,"Expurgo",1),
 new Caminho(4,"Serafim",Dom.Voo,"Asas do Amanhecer",4),
 new Caminho(4,"Apóstolo do Abismo",Dom.Dreno,"Pacto do Vazio",3),
 new Caminho(5,"Necromante",Dom.Mortos,"Marcha dos Mortos",0),
 new Caminho(5,"Domador de Dragões",Dom.Dragao,"Pacto dos Céus",4),
 new Caminho(5,"Mestre dos Elementais",Dom.Elementais,"Convergência",2),
 new Caminho(5,"Senhor das Bestas",Dom.Fera,"Debandada",1),
 new Caminho(5,"Mestre dos Espíritos",Dom.Espiritos,"Rio de Almas",3)};
}
}
