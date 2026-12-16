# Dragão de Gelo: fúria "Catedral de Geada" e enquadramento no bestiário

Branch `cloud/aurora-bestiario`. Só o Gelo foi tocado. Fogo, Raio, Lenhador, Rato, Urso e Salamandra não foram iniciados.
Nada aqui foi aprovado por você. "Visto" quer dizer conferido por Claude em quadro; não é aceite.

## Onde conferir primeiro
1. `Evidencias/Gelo-fase-furia-completo.mp4` (12 s, plano alto): a geada no chão, a muralha subindo, o corredor marcado em vermelho, a queda, a recuperação e o Guerreiro usando o corredor seguro. É onde você decide se a rota se entende.
2. `Evidencias/Gelo-voo-pouso-rig.mp4` (12 s, de lado, **sem nenhum efeito de impacto**): voo, freio, pouso e recuperação. É onde você vê o rig.
3. No jogo: menu, Bestiário, página 18 (Ancestral do Gelo). Gire com o botão direito.
4. `Evidencias/Gelo-voo-recorte-patas.jpg`: o ponto que **não ficou bom** (ver "Não atendido").

## O que o Gelo tinha antes
Um golpe só: círculo de raio 6 no herói, aviso de 1,65 s, mais a alternância genérica de fúria (linha/círculo, igual para Fogo, Raio e Gelo). Não existiam sopro, mordida nem estalactite funcionando, então não havia o que "aproveitar". Também não existia nenhum som de gelo nos 16 sons do projeto.

## Implementado
- **Muralha** (`Core/Muralha.cs`, sem Unity): linha perpendicular ao eixo dragão-herói, com um bloco central e dois corredores de 4 m. Colisão, bloqueio de linha de tiro, peças que não nascem em cima do herói e encolhimento quando falta espaço nas pontas.
- **Sequência da fúria** (`Catedral.cs`), disparada pelo gatilho de fúria que já existia (menos de 50% de vida), **uma vez por luta**:
  1. Voo baixo em curva larga até um ponto de pouso a ~14 m do herói. Cabeça à frente, tronco inclinado para dentro da curva, freio com o nariz subindo, toque com poeira.
  2. Finca as garras (peito erguido). A geada marca no chão a pegada de cada bloco, com mancha preenchida, contorno e rachaduras. A colisão só começa cerca de 2 s depois da geada aparecer.
  3. A muralha sobe em 1,1 s. Peça que cairia em cima do herói simplesmente não nasce.
  4. Um corredor é marcado (contorno vermelho, rachaduras, poeira e lascas caindo) por 2,2 s. É o corredor do lado em que o herói está naquele instante; depois de marcado não muda.
  5. O gelo cai usando o `ExecutarAtaque` real, então vale o mesmo dano base, a mesma regra de cobertura e o mesmo auditor de todos os golpes. O Gelo ainda reduz a velocidade de quem é atingido.
  6. Recuperação de 3,8 s (pose de impacto esticada, corpo afundado, tremor). A muralha começa a baixar em 1,8 s e some em 3,0 s. Peças, linhas, poeira e colisão são destruídos no mesmo quadro.
- **Sons** gerados por código (ruído filtrado): raspar, rachar, muralha e queda. Não há asset de áudio novo.
- **Bestiário**: câmera por criatura (o Gelo a 6,7 m em vez de 5,54 m; o modelo não é encolhido) e conferência com 8 giros e limites de x de 0,45 a 0,955 e y de 0,32 a 0,95 do viewport (3 a 4,5% de margem em cada lado).
- Cuidado de limpeza: reiniciar a luta, morrer, o dragão morrer ou reaparecer, e o herói sair a mais de 100 m destroem o gelo.

## Testado automaticamente (`--prova-combate`, 51 verificações, 0 falhas)
A tabela diz o que o teste **realmente mede**.

| Pedido | O que o teste mede | Resultado |
|---|---|---|
| Aviso antes da colisão | tempo entre a geada aparecer e a primeira colisão | 2,07 s |
| Aviso antes da queda | tempo entre marcar o corredor e o impacto | 2,20 s |
| Nenhum dano antes do impacto | herói entra e fica no corredor marcado: um dano só, 0,03 s depois do impacto previsto. O auditor também confere todo dano da execução | passou |
| Zero dano no corredor seguro | Guerreiro andando (5,8 m/s) pelo corredor sem gelo até o dragão: nenhum dano durante a sequência | passou |
| Parede bloqueia o sopro | um dragão de linha (Raio) com a muralha de pé não ataca nem fere o herói atrás do bloco em 5 s; sem a muralha, ataca e fere. O Gelo não tem sopro | passou |
| Muralha não prende o jogador | herói parado em cima da linha: o bloco não nasce e ele não se mexe; herói empurrando o bloco com ele de pé: fica a 0,45 m da face, do lado dele; regras de espaço no núcleo | passou |
| Gelo e colisão somem juntos | depois da recuperação não resta peça, linha, poeira nem colisão; durante a descida a colisão só existe enquanto o bloco está visível | passou |
| Reiniciar a luta não deixa objeto | `Entrar` no meio da marca: 0 objetos de gelo ou aviso na cena, colisão nula | passou |
| A fúria não dispara duas vezes | 45 s de luta abaixo de 50%: 1 fúria e 1 sequência | passou |
| Guerreiro tem chance real de contra-atacar | chega em 0,44 s depois do impacto e acerta 6 golpes com o dragão recuperando | passou |
| Arqueiro tem chance real, sem vencer parado longe | atrás do bloco a linha até o dragão está fechada; de dentro do corredor seguro ela abre e 7 tiros acertam na recuperação, sem dano | passou |
| Área desenhada = área de dano | o auditor compara o desenho do corredor com a faixa de dano | passou |
| Margem do dragão no bestiário | extremos na tela em 8 giros e todas as poses: x 0,553 a 0,834 (limite 0,45 a 0,955), y 0,357 a 0,766 (limite 0,32 a 0,95) | passou |

Também: 13 verificações novas de geometria no núcleo (`Testar.ps1` passou de 519 para 532). Regressão do resto, tudo verde: prova jogável (6 supremas), bestiário (24), herói (24), saves de 3 slots. Os saves reais continuam idênticos.

**O que esses testes não provam:** que a animação está boa, que a muralha lê bem para um humano, que os sons soam bem, nem desempenho. Os heróis dos testes são scriptados e começam a andar assim que o corredor é marcado; não medi um herói que erra de corredor nem um jogador real.

## Mostrado em vídeo
Os dois vídeos foram gravados em janela 1280x720, 30 quadros por segundo, com câmera de teste (não é a câmera do jogo). Vi quadros-chave, não ouvi áudio.
- A leitura do espaço é boa no plano alto: geada, blocos azuis, corredor marcado e rota segura se distinguem.
- A muralha ainda é de caixas com crenelas. É um protótipo de forma, não arte.
- O dragão fica pequeno no plano alto.

## Não atendido (o que ficou de fora ou ficou ruim)
- **Voo com patas recolhidas e asas independentes: não ficou convincente.** O clipe `Dragon_Flying` é uma pose de dragão empinado, de pé. Tentei recolher as patas girando os ossos `pata_*` por código e dar um balanço próprio a cada asa. Nas fotos em tamanho cheio (`Gelo-voo-recorte-patas.jpg`) as dianteiras dobram para a frente em vez de ficarem sob o peito e as traseiras ainda pendem. Isso pede um clipe de voo novo, que não consigo criar aqui sem Blender e sem baixar nada.
- **Pouso em quatro tempos** (asas abrindo, patas estendidas, contato, peso baixando) só existe como inclinação do corpo, freio por pitch, poeira e som. As patas não estendem de forma legível.
- **Combate normal do Gelo**: sopro, mordida e queda de gelo como golpes separados, com preparações diferentes, **não foram feitos**. O Gelo continua com o círculo único. A "queda de gelo" só existe dentro da fúria.
- **Fase inicial "cruza de lado pra bloquear caminho"**: não feita.
- **Antes de aparecer, gelo nas pedras e peso raspando**: não feito. Só os sons de pouso e muralha.
- **A câmera normal do jogo** não foi testada com a muralha (as paredes podem cortar a câmera; `LimitarCamera` não conhece a muralha). Os vídeos usam câmera de teste.
- **Borda do mapa**: o espaço da muralha exige ponto dentro de 430 m, fora de água, casas, fonte e desníveis maiores que 1,3 m, mas não testei um herói encostado na borda.
- **Sons**: gerados por código, não ouvidos por mim.
- **Mais de uma classe**: só Guerreiro e Arqueiro foram usados nos testes de contra-ataque.
- **Tom sombrio**: a luz e o cenário do mundo são os existentes, claros e verdes. Não mexi.

## Decisões que preciso de você
1. O voo: aceita o clipe atual de dragão empinado para o protótipo, ou prefere que eu monte um voo novo (precisa de Blender e de seu OK)?
2. A muralha: o plano alto já responde "o jogador entende a rota"? Se sim, o próximo passo é o combate normal do Gelo e só depois a arte.
3. A câmera do jogo com a muralha: quer que a câmera recue ou atravesse a muralha?

## Arquivos
Novos: `Assets/Scripts/Core/Muralha.cs`, `Assets/Scripts/Catedral.cs`, `Assets/Scripts/ProvaGelo.cs`.
Alterados: `Encontros.cs` (gatilho, estado, limpeza), `Cenario.cs` (colisão e linha de tiro da muralha), `Movimento.cs` (postura de voo), `Jogo.cs` (limpeza ao reiniciar, câmera de prova, argumentos), `Fulgor.cs` (efeitos desligáveis só em prova), `Bestiario.cs` (câmera por criatura, 8 giros, margem), `Prova.cs` (fotos), `ProvaCombate.cs`, `Tools/Verificar.cs`, `Assets/Editor/InspecionarCriaturas.cs` (lista os ossos de uma espécie).

## Reproduzir no Windows
```
.\Testar.ps1
Unity.exe -batchmode -nographics -quit -projectPath . -executeMethod ConfigurarURP.Testar -logFile build.log
BuildURP\Aurora.exe --prova-combate -logFile combate.log -screen-fullscreen 0 -screen-width 1280 -screen-height 720
BuildURP\Aurora.exe --gelo-video -logFile gelo-video.log -screen-fullscreen 0 -screen-width 1280 -screen-height 720
BuildURP\Aurora.exe --prova-aurora --criaturas --gelo-vistas -logFile gelo-vistas.log -screen-fullscreen 0 -screen-width 1280 -screen-height 720
```
Procure `Gelo:` no log do combate. O vídeo grava PNGs em `%LOCALAPPDATA%\Temp\Oficina do Ze\Aurora\gelo-rig` e `gelo-completo`; juntei com `ffmpeg -framerate 30 -i q%04d.png -c:v libx264 -pix_fmt yuv420p`. As fotos do bestiário ficam em `...\Aurora-quadroGelo-*.png`.
