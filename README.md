# Aurora · Protótipo Unity de RPG Medieval
Projeto separado, em desenvolvimento. Editor alvo 6000.7.0f1 com Universal Render Pipeline 17.7.0. O cenário usa o material AuroraLit e os efeitos usam o shader Aurora/Fulgor. Sem migração de saves Godot. O lançamento público não está preparado.

## Uso
Abra esta pasta no Unity Hub com a licença pessoal ativa. A primeira importação cria Assets/Aurora.unity. Pressione Play. Para criar o executável, feche o Editor e use Compilar.ps1 no PowerShell. Testar.ps1 roda apenas as regras independentes. O jogo não exige conexão ao Meshy.

| Entrada | Função |
|---|---|
| WASD, mouse e roda | Caminhar, girar e afastar a câmera |
| Shift, Alt | Corrida e esquiva |
| Clique esquerdo | Ataque direcionado ao alvo mais próximo no campo frontal |
| Q, E, F, R | Poder, ação de família, proteção e suprema. Desbloqueios nas maestrias 1 a 4 |
| Tab | Pátio — experimentar a próxima classe. Campanha — rever caminho e montaria |
| G | Montar ou descer. Desça para lutar |
| T, 1 | Conversar ou usar um serviço, beber poção |
| Esc | Pausa, ajustes e salvar |

## Primeira rota
Escolha um dos três espaços, digite o nome e teste as seis classes com Tab. Enter abre a confirmação. A classe fica permanente quando você confirma. O próximo personagem poderá pular o treino. Aproxime-se da fonte. Fale com Brenna e siga a estrada do norte. Volte após os três lobos, entregue e peça o próximo contrato. O ferreiro usa 3 minérios e 60 moedas. O Sítio dos Campos fica ao sul e custa 400 moedas a partir do nível 4. Descansar ativa o retorno à fogueira. Os rivais ganham nome, força e lembrança do estilo de quem derrotaram. A revanche rende experiência extra.

## Estado e limites
- Primeira implementação local de 30 caminhos em seis famílias, 24 tipos de inimigos com 12 comportamentos, 96 posições de encontro e quatro montarias alternativas. Algumas habilidades e animações ainda são compartilhadas. Os caminhos mais raros exigem maestria 16 e um chefe. Na maestria 32 a suprema deles alcança 55 m de dano e ganha um efeito vertical de 230 m.
- O cenário é um protótipo com oito rotas, vegetação e construções provisórias. A área não equivale ao mapa Godot. Os contratos, a forja e o terreno representam o começo da campanha. O menu usa interface provisória. A personalização inicial inclui nome, família e cor de manto.
- Pendentes de produção: adaptação manual das poses de montaria e armas, materiais, verificação de colisões e câmera, efeitos exclusivos, migração de inventário, cidades, masmorras, campanhas, subclasses históricas, criador corporal completo e rede cooperativa. Não há cliente multiplayer funcional.
- Para decisões, estrutura e regras de integração, leia AGENTS.md.

## Exploração
Cada uma das oito rotas tem um acampamento, uma ruína e um geodo. Fora do pátio, a indicação de direção surge a menos de 70 m de um ponto ainda não visitado. Aproxime-se a menos de 4 m e use T fora de combate. Cada local concede uma recompensa por personagem. As montanhas do horizonte fazem parte do céu e ficam fora da área jogável.

## Rios e cavernas
Há dois rios rasos, cada um com três pontes. Fora das pontes a travessia é mais lenta. Para chegar à Gruta do Âmbar, siga pela Estrada do Norte, cruze a ponte e procure à direita da estrada. As demais grutas ficam nas rotas leste, sul e oeste. A indicação aparece a menos de 78 metros. Chegue a menos de 5 metros e aperte T fora do combate.
Nas galerias, procure um selo em cada ramificação lateral e use T nos altares. No fundo, a relíquia rende 80 moedas e 4 minérios uma vez por herói. Retorne ao arco branco e use T para sair. As cavernas são áreas de exploração a pé, sem combate. O save preserva selos e recompensas, e a partida volta à vila ao carregar. Os novos andares e toldos das casas são externos.
