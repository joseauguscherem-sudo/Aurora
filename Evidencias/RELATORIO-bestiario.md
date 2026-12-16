# Rodadas 1 a 3 do Cloud: bestiário, combate dos inimigos e encaixe do Guerreiro e do Arqueiro

A rodada 4 (Dragão de Gelo, fúria "Catedral de Geada") está em `RELATORIO-gelo.md`.

Base: `main` em da70d12. Branch: `cloud/aurora-bestiario`. Nada aqui foi aprovado pelo José. "Visto" quer dizer conferido por Claude em foto; não é aceite visual.

## Ambiente e o que rodou
Windows 11, Unity 6000.7.0f1 (licença Personal ativa), GPU AMD Radeon RX 6600, .NET Framework csc.

| Etapa | Resultado | Como |
|---|---|---|
| Testes de lógica na base | 456 verificações OK | `Testar.ps1` |
| Testes de lógica agora | 517 verificações OK | `Testar.ps1` |
| Compilação no Unity | OK, `Build Finished, Result: Success` | `ConfigurarURP.Testar` em batch, só `BuildURP` do clone |
| Saves (3 slots, classe fixa, troca de caminho na família, isolamento) | exit 0, dois `SAVE OK` | `Aurora.exe --save-a` e `--save-b -batchmode -nographics` |
| Combate em jogo (javali, corvo, 3 dragões, varredura das 24, auditor, pausa, troca de caminho) | **35 verificações, 0 falhas**, exit 0 | `Aurora.exe --prova-combate` em janela 1280x720 |
| Encaixe do Guerreiro e do Arqueiro (rodada 3) | **24 verificações, 0 falhas**, exit 0 | `Aurora.exe --prova-heroi` em janela 1280x720 |
| Prova jogável completa | exit 0 em 44 s, 6 supremas | `Aurora.exe --prova-aurora` em janela 1280x720 |
| Bestiário, 24 espécies | exit 0 | `Aurora.exe --prova-aurora --criaturas` |

Não rodei `Compilar.ps1` nem `Publicar.ps1`. `BuildPatio` e `Downloads\Aurora - RPG` não foram tocados. A pasta de saves reais (`AppData\LocalLow\Oficina do Ze\Aurora`) não tem nenhum `viajante-*.json`, e os hashes dos arquivos que existem lá (Player.log e analytics) são idênticos antes e depois.

A prova cobre, em automação: pátio das 6 classes, passo lateral e recuo, salto, fonte e câmera diante da casa, parede, flecha que erra e flecha que acerta após o voo, aparência aplicada e cancelada, matilha, fúria do dragão, descobertas, travessia a pé no rio, ponte e as 4 grutas. Não é partida jogada por uma pessoa.

## Reprodução do defeito (antes)
O bestiário escalava e aterrava cada criatura pela pose de bind, não pelas poses que o jogo mostra. Escrevi uma conferência em coordenadas de tela (`ConferirQuadroLivro`): para cada pose (repouso, passo, corrida, aviso, ataque, reação e queda, em 5 fases) e 4 giros, nenhum ponto pode sair da área do modelo (x de 0,41 a 0,995, y de 0,29 a 0,985 do viewport) nem ficar 3 cm abaixo da plataforma.

Antes da correção, **24 de 24 espécies reprovaram** (a maioria só na pose de queda ou em marcha). Casos mais fortes, medidos no antigo enquadramento:
- Corvo: base 34 cm abaixo da plataforma no voo e no rasante; fora do quadro em Voo, Rasante e queda.
- Salamandra: até 60 cm abaixo da plataforma (percentil 0,5% dos vértices), abrindo de x 0,29 a 1,10 (estoura os dois lados).
- Rato: 17 cm abaixo, x de 0,36 a 1,01 (invade o painel da esquerda).
- Sapo: pés encostados na borda inferior e fora do quadro no ataque e na morte.
- Dragões e humanos: pose de morte fora do quadro; dragões atravessam a plataforma no segundo ataque.

Não reproduzi "sapo pequeno demais" no bestiário: no repouso o sapo ocupa quase toda a largura. Não reproduzi "patas com material faltando" como material nulo: o inspetor (`Assets/Editor/InspecionarCriaturas.cs`) mostra que nenhum material é nulo, e sim modelos montados com peças soltas (ver abaixo).

## O que mudou
- `Assets/Scripts/Core/Enquadre.cs` (sem Unity): `Piso`, `Interpolar`, `Reduzir`, `Percentil`.
- `Bestiario.cs`: mede todas as poses da espécie uma vez (percentil de 0,5% a 99,5%, para não depender de um vértice perdido), centraliza cada pose na plataforma, sobe só o que atravessaria o chão (nunca desce) e encolhe só se a altura ou a envergadura passarem de 2,0 m e 1,5 m. Vale só para a prévia; o mundo e o combate não mudam.
- `GestosInimigos.cs`: `Amostrar` e `Restaurar`, para medir uma pose sem mistura de clipes.
- `AtaquesInimigos.cs` + `Core/Bestiario.cs`: as decisões "o trecho percorrido neste quadro passou pelo herói?" e "esse contato machuca?" (fora da esquiva e sem parede) saíram do `ExecutarAtaque` para `Investida.Passou` e `Investida.Machuca`. O comportamento é o mesmo; agora o teste usa o mesmo código do jogo.
- `Prova.cs`: o modo do bestiário falha com exit 43 se alguma espécie sair do quadro.
- `Tools/Verificar.cs`: +61 verificações (ver abaixo).

Depois: **24 de 24 aprovadas** na mesma conferência. O encolhimento só ocorre no sapo (0,97) e na salamandra (0,94). Prova visual: `Corvo-antes-depois.jpg` (queda e recuperação) e `Bestiario-24-especies.jpg` (as 24 após a correção).

## Regressão de combate (lógica, sem Unity)
Jogador-teste da investida, com os parâmetros do javali (aviso 1,2 s, raio 1,7) e do corvo (0,78 s, raio 1,6) numa faixa de 10 m:
parado na faixa leva um único dano e só depois do aviso; ao lado da faixa não leva; sair da faixa durante o aviso evita; entrar depois que a criatura passou não machuca; a esquiva protege a passagem e o golpe não volta depois; sem proteção machuca; uma casa entre a criatura e o herói bloqueia o dano; quadro longo (travada) não pula o herói. Também: toda espécie tem aviso mínimo de 0,6 s e os 5 dragões têm golpes distintos (forma, alcance, raio e aviso).

Teste de mutação: quebrei de propósito 7 regras numa cópia temporária (esquiva ignorada, parede ignorada, golpe repetido, varredura trocada por ponto, aviso removido, piso que desce, envergadura ignorada). A suíte reprovou as 7. Um mutante (varredura por ponto) sobreviveu na primeira versão da suíte e por isso acrescentei o caso do quadro longo.

## Verificação das 24 espécies
Estado: foto do repouso no giro padrão, vista por Claude, e conferência de enquadre das poses. "Enquadre OK" é teste automatizado, não aprovação.

| # | Espécie | Foto (repouso) | Enquadre | Observação |
|---|---|---|---|---|
| 01 | Lobo da Trilha | sem defeito visível | OK | |
| 02 | Javali de Ardósia | sem defeito visível | OK | |
| 03 | Salteador | sem defeito visível | OK | |
| 04 | Alfa da Mata | sem defeito visível | OK | mesmos clipes e mesma decisão do lobo |
| 05 | Urso da Casca | defeito de modelo | OK | pernas em caixas e patas em discos achatados, peças separadas (55 componentes) |
| 06 | Corvo Agoureiro | corrigido | OK | afundava 34 cm; pernas finas laranja |
| 07 | Sapo das Brumas | sem defeito visível | OK | encolhe 0,97; ocupa quase toda a largura |
| 08 | Espírito da Água | sem defeito visível | OK | |
| 09 | Raiz Errante | sem defeito visível | OK | |
| 10 | Rato das Ruínas | defeito de modelo | OK | patas são discos laranja separados abaixo do corpo (58 componentes) |
| 11 | Sentinela do Vale | defeito leve | OK | cascos como bolas separadas |
| 12 | Ogro Esmagador | sem defeito visível | OK | |
| 13 | Salamandra de Brasa | defeito de modelo | OK | parte da malha aparece fora da plataforma, canto inferior esquerdo (cerca de 1,3% dos vértices em marcha). A malha é conexa, então a causa provável é peso de osso, não peça solta; não confirmei |
| 14 | Lenhador Oco | **defeito grave de modelo** | OK | sem malha de pernas entre os pés (y 2 cm) e os ombros (y 82 cm); tronco flutua |
| 15 | Vigia da Estrada | sem defeito visível | OK | |
| 16 | Lobisomem | sem defeito visível | OK | |
| 17 | Ancestral de Fogo | sem defeito visível | OK | quatro patas e duas asas visíveis |
| 18 | Ancestral do Gelo | sem defeito visível | OK | idem |
| 19 | Ancestral do Raio | sem defeito visível | OK | idem; maior envergadura |
| 20 | Ancestral do Veneno | sem defeito visível | OK | idem |
| 21 | Ignarok | sem defeito visível | OK | idem |
| 22 | Batedor da Lua | sem defeito visível | OK | |
| 23 | Arauto do Inverno | sem defeito visível | OK | |
| 24 | Sacerdote da Cinza | sem defeito visível | OK | |

Não verifiquei por baixo (a câmera do bestiário é fixa e a conferência gira só no eixo vertical) nem em câmera lenta. As fotos são de frente ou de lado, no repouso.

## Defeitos de modelo que o enquadre não resolve
Lenhador, rato, urso e salamandra precisam ser refeitos ou substituídos no Blender. O pipeline de exportação (`Tools/exportar.py`) lê de `..\RPG Medieval - 5e6633f\assets\3d`, que não está no Git. Preciso que você diga se quer refazer esses quatro ou trocar por outro asset.

## Encaixe do Guerreiro e do Arqueiro (rodada 3, P2)
`--prova-heroi` mede, depois do `LateUpdate`, no pipeline real e na mesma sequência para as duas classes (repouso, trote 5,8 m/s, corrida 9 m/s, ataques, esquivas, mira e largar). O pé usa o ponto de contato do próprio jogo (entre o tornozelo e a bola do pé). Primeiro medi, depois corrigi; antes e depois com as mesmas medidas:

| Medida | Antes | Depois |
|---|---|---|
| Guerreiro, ponta da espada no ataque | 30 cm **abaixo** do chão (27 de 130 quadros) | 7 cm acima (0 de 130) |
| Guerreiro, ponta da espada na esquiva | 24 cm abaixo (12 de 94) | 8 cm acima (0 de 94) |
| Guerreiro, giro do pulso no ataque | de -107° a 0° | de -90° a 0° |
| Arqueiro, ponta do arco parado | 12 cm abaixo (37 de 37 quadros) | 7 cm acima (0 de 37) |
| Arqueiro, ponta do arco ao largar a mira | 12 cm abaixo (24 de 61) | 8 cm acima (0 de 61) |
| Arqueiro, salto do arco em um quadro ao largar a mira | 0,74 m | 0,14 m |
| Arqueiro, ponta do arco na esquiva | 94 cm abaixo (75 de 94 quadros) | 16 cm abaixo (8 de 94) |

Como: a espada do Guerreiro sobe pela mão com o IK de dois segmentos (`ErguerArma`), sem separar a arma da mão; o pulso é limitado a ±90° (`LimitarPulso`); o arco gira em torno da mão só o necessário para a ponta não entrar no chão (`AfastarArcoDoChao`); a mira entra com peso (0,12 s) e sai com peso (0,24 s), misturando a pose de mira com a da animação; na esquiva o arco passa para as costas com transição de 0,08 s. Só o Guerreiro e o Arqueiro foram alterados; as outras quatro classes não foram medidas nem mexidas. As malhas das 6 armas passaram a ser legíveis (`isReadable`) para a prova medir com vértices reais; os `.meta` delas mudam em uma linha cada e o Unity reimporta só essas 6.

Fotos dos quadros-chave: `Heroi-guerreiro.jpg` e `Heroi-arqueiro.jpg` (conferência de Claude, não aceite).

**Não reproduzi:**
- "Corrida que parece caminhada acelerada" pela cadência: o Arqueiro corre a 3,3 passos/s com passada de 2,7 m, coerente com 9 m/s. O 4,2 passos/s do Guerreiro é ruído da métrica (o peso do pé oscila perto de 0,9). A impressão visual, se existir, vem da pose do clipe, que eu não consigo medir com este método.
- Arco atravessando o tronco, fora da transição da esquiva: a menor distância ao eixo do tronco é 0,27 m (o corpo tem cerca de 0,17 m de raio).

**Medido, mas é decisão sua (proposta, não mexi):**
- **Pé deslizando na corrida (Shift):** o pé plantado se move 1,5 a 1,7 m/s em média (picos de 3 a 4 m/s), contra 0,00 m/s no trote. Causa: 9 m/s está acima da velocidade natural do clipe `Sprint_Loop`. O pé fica plantado só ~0,2 s por passo e deriva ~0,2 m, e o IK puxa de volta no máximo 7,9 cm por quadro. Opções: reduzir a corrida para ~7,5 m/s, acelerar o clipe (a cadência sobe de 3,3 para ~3,9 passos/s) ou aceitar.
- **Câmera pequena demais:** o herói ocupa 22% da altura da tela no jogo normal (32 a 37% ao mirar). A distância padrão é 6,7 m. Aproximar para 5,5 m daria cerca de 27%. Não alterei.
- **Arco parado inclinado:** o arco agora fica inclinado para trás no repouso, em vez de pender reto. É a forma mais simples de ele não entrar no chão; se preferir a pose antiga, dá para trocar por arco nas costas também parado.

**Pendências desta rodada:** 2 a 3 quadros de transição na entrada e na saída da esquiva do Arqueiro em que o arco cruza o corpo ou aparece esticado na diagonal; o arco ainda entra 16 cm no chão em 8 de 94 quadros da esquiva; Assassino, Mago, Sacerdote e Invocador não foram revistos.
## Reuso de clipes (onde dois golpes ficam parecidos demais)
- Lobo e Alfa: mesmos clipes e mesma decisão (Matilha). Só a escala difere. Isso é um buraco para o P4 ("lobo comum e alfa jogam diferente").
- Humanos (Salteador, Lenhador, Ogro, Lobisomem, Batedor, Sacerdote, Vigia, Arauto, Espírito): todos usam `Sword_Attack` ou `Spell_Simple_Shoot` da mesma biblioteca. O golpe de espada é idêntico entre eles.
- Dragões: os 5 usam `Dragon_Flying`, `Dragon_Attack` (linha), `Dragon_Attack2` (área), `Dragon_Hit` e `Dragon_Death`. Fogo e Raio (ambos linha) têm o mesmo gesto de corpo; Gelo e Veneno (ambos área) também. Hoje a diferença está no aviso (1,6 / 1,65 / 0,95 / 1,3 / 1,85 s), no formato, alcance e raio, na cor e na condição (gelo reduz velocidade, ácido zera energia, fogo +6 de dano). **A silhueta do movimento não é distinta**, então o pedido de dragões diferentes no movimento continua aberto.

## Combate em jogo (`--prova-combate`, rodada 2)
O jogador-teste roda o `ExecutarAtaque` real com um herói temporário no pátio (arena plana e isolada), sem gravar saves. Cada cenário registra aviso, impacto previsto, instante do dano e resultado; o log completo está em `combate-resultado.txt`.

| Cenário | Resultado |
|---|---|
| Javali parado na faixa | um dano só depois do aviso de 1,20 s; contato 0,30 s depois do impacto |
| Javali só acerta quando passa pelo alvo | herói perto leva o dano 0,03 s após o impacto, herói longe 0,30 s: a faixa não acerta de uma vez |
| Javali: sair da faixa, esquiva no instante, proteção | sem dano nos três; a proteção cobre a passagem e o golpe não volta |
| Javali: recuperação | o segundo aviso vem 1,83 s depois do fim do primeiro golpe |
| Javali: cobertura da fonte | com a fonte no caminho, nenhum aviso e nenhum dano; o controle sem fonte ataca e acerta |
| Javali: interrupção pelo Arqueiro | o tiro durante o aviso cancela a investida (fim em 1,17 s, impacto previsto em 1,70 s); a criatura só tenta de novo 3,0 s depois |
| Javali: rampa de 59% (desnível de 5,3 m em 9 m) | acompanha o terreno e acerta no fim da faixa |
| Corvo: parado, sair da faixa, esquiva, cobertura | um dano só depois de 0,78 s de aviso; sem dano nos outros três |
| Fogo, gelo e raio: aviso legível | fogo 1,60 s (linha, raio 4,0), gelo 1,65 s (círculo, raio 6,0, reduz a velocidade), raio 0,95 s (linha, raio 2,3); um dano só depois do aviso |
| Fogo, gelo e raio: sair da área a tempo | possível em todos (8,1 m, 8,4 m e 4,4 m percorridos durante o aviso) |
| Fase abaixo de 50% de vida | os três alternam linha e círculo, 8 avisos, menor aviso 1,20 s |
| Bestiário aberto pela pausa | abre, sem modelo nem câmera duplicados, câmera lenta a 0,50x do avanço real, o giro não move o herói, volta à pausa com herói, câmera e save idênticos |
| Troca de caminho dentro da família | só fora de combate, só na família, dificuldade 4 exige chefe; classe, maestria e progresso preservados após gravar e reler |

| Varredura das 24 espécies | cada uma rodou parada e saindo de lado no mesmo pátio; todas atacaram |
| Auditor de contato (todos os danos da execução) | zero alertas: nenhum dano antes do contato, através de cobertura, durante a esquiva, fora da área de perigo ou repetido no mesmo golpe |
| Área desenhada = área de dano (todos os avisos da execução) | coincidem: mesma largura, comprimento e raio, nem maior nem menor |

O auditor confere cada dano com `Perigo.Contem` (Core), independente da regra que o liberou, e cada aviso pela geometria das linhas desenhadas no chão. Ele só roda em prova (`emProva`).

**Achado aberto 2: a fuga correndo é apertada em 10 das 24 espécies.** Com 0,3 s de reação e corrida de 5,8 m/s, a folga além da borda da área é menor que 0,5 m para: Lobo da Trilha e Alfa da Mata (0,28 m), Lobisomem (0,28 m), Espírito da Água, Vigia da Estrada e Arauto do Inverno (0,08 m), Sapo, Rato, Salamandra e Batedor da Lua (0,03 m). Na varredura, Sapo, Rato, Salamandra e Batedor da Lua acertam quem sai de lado. Só a esquiva (Alt, proteção de 0,26 s) resolve esses golpes. Isso é dado de balanceamento para o trecho do P4 (lobo e alfa), não defeito de código; não alterei nada.

**Achado aberto 1: na fase de fúria os dragões de fogo, gelo e raio fazem exatamente os mesmos golpes** os dragões de fogo, gelo e raio fazem exatamente os mesmos golpes** (linha de raio 2,2 com aviso 1,20 s, círculo de raio 5,0 com aviso 1,65 s, alternando). `Core/Cerebro.cs` troca os parâmetros de qualquer dragão nessa fase. Só a cor e o efeito diferem. Isso contraria o pedido de dragões distintos e merece decisão de design antes de qualquer mudança; não alterei o balanceamento.

Os 35 cenários passam no estado atual. Na primeira execução dois reprovaram por erro do meu teste, não do jogo (contei a segunda investida como dano da primeira e medi a câmera lenta com tempo real); corrigi os testes e o comportamento do jogo não mudou.

## O que não foi feito ou não foi testado
- P2 foi iniciado só para Guerreiro e Arqueiro (ver acima). P3 e P4 não foram iniciados.
- Cobertura de combate em jogo ainda estreita: interrupção só pelo tiro do Arqueiro (os efeitos de gelo, tempo e fios do Mago e do Assassino não têm cenário); cobertura só pela fonte (casas e muros de grutas não); rampa só para o javali; corvo sem rampa; dragões sem rampa nem cobertura. O jogador-teste anda em linha reta e esquiva uma vez, não é um jogador que reage ao aviso.
- Sem vídeo, sem medida de FPS, sem partida jogada por pessoa. Os tempos em `combate-resultado.txt` são de relógio virtual a 30 quadros por segundo, não de desempenho.
- A prova da troca de caminho testa a regra (`PodeTrocar`) e a gravação, não o clique no botão da tela de caminhos.
- "Por baixo": fotos em `Bestiario-vistas-1.jpg` e `-2.jpg` para 9 espécies. As outras 15 não foram vistas por baixo. A faixa de céu no topo dessas fotos é a borda do cenário do ateliê, não um defeito dos modelos.
- Controles: o jogo usa **Alt** para esquivar (`KeyCode.LeftAlt`), Shift para correr e Espaço para saltar. A ideia antiga era Ctrl. Não remapeei.

## Reproduzir
```
.\Testar.ps1
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod ConfigurarURP.Testar -logFile build.log
BuildURP\Aurora.exe --prova-aurora --criaturas -logFile criaturas.log -screen-fullscreen 0 -screen-width 1280 -screen-height 720
```
Encaixe do herói: `BuildURP\Aurora.exe --prova-heroi [--fotos]` (procure `HEROI`; sai com 51 se um limite falhar; com `--fotos` o salto do arco não é conferido). Fotos em `...\Aurora-quadroHeroi*.png`.
Combate em jogo: `BuildURP\Aurora.exe --prova-combate -logFile combate.log -screen-fullscreen 0 -screen-width 1280 -screen-height 720` (procure `COMBATE`; sai com 50 se algo falhar). Vistas por baixo: `--prova-aurora --criaturas --por-baixo`.
Procure `ENQUADRE` no log. Fotos em `%LOCALAPPDATA%\Temp\Oficina do Ze\Aurora\Aurora-quadroEspecie*.png`.
Inspetor sem janela: `Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod InspecionarCriaturas.Rodar -especie urso -logFile inspecao.log`.

## Próximo item concreto
Decidir com você como cada dragão deve se diferenciar na fúria e no movimento (hoje iguais), e então implementar um dragão por vez com a regressão `--prova-combate` como rede de segurança. Em paralelo, o jogador-teste pode ganhar um herói que reage ao aviso (andar de lado, entrar atrás de um muro) para as casas e para os outros inimigos.
