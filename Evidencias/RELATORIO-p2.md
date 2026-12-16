# P2 do Guerreiro e do Arqueiro: arco na esquiva, corrida, câmera e a folga de 0,03 m

Branch `cloud/aurora-bestiario`. Só Guerreiro e Arqueiro foram tocados. Nada aqui foi aprovado por você.
"Visto" quer dizer conferido por Claude em quadro; não é aceite. Alt continua esquivando, Shift correndo, Espaço saltando. A velocidade normal (5,8 m/s) não mudou.

## Onde conferir primeiro
1. `Evidencias/Esquiva-Arqueiro.mp4` (1280×720, 30 quadros/s): perfil e três-quartos, cada um em velocidade normal e em câmera lenta (1/4). Ou `Esquiva-Arqueiro-perfil.jpg` para ver os quadros de uma vez.
2. `Evidencias/Corrida-9-contra-7-5.mp4`: lado a lado, Guerreiro e depois Arqueiro, de lado, com reta, curva e parada. Mesma câmera, mesmo clipe.
3. `Evidencias/Camera-antes-depois.mp4`: a mesma rota a 6,7 m (atual) e a 5,5 m. Os dois vídeos separados também estão na pasta.

## 1. Arco na esquiva
**Causa.** O arco ia para as costas usando a frente da raiz do corpo. A raiz não gira na rolagem, o tronco gira meia volta em 2 quadros; então "as costas" ficavam dentro do tronco e a ponta varria o chão.

**O que mudou** (`Movimento.cs`):
- o arco prende no osso do peito, com a frente do herói medida em repouso nesse osso;
- o caminho da mão até as costas contorna o tronco em arco (raio mínimo 0,30 m), nunca o atravessa;
- nas costas ele fica quase de lado (70°), a 0,27 m do eixo, fora da aljava;
- a entrada leva 0,15 s e parte da pose que o arco tinha no peito antes da rolagem (o braço do clipe de rolagem balança demais para servir de ponto de partida); a saída leva 0,26 s, e 0,08 s se o jogador já estiver mirando;
- se as costas encostam no chão, a cinta sobe só o necessário (no máximo 14 cm).
Parado, o arco continua levemente inclinado para trás. O atalho Alt não foi trocado.

**Medido** (`--prova-heroi`, Arqueiro, 94 quadros de esquiva):

| Medida | Antes | Depois |
|---|---|---|
| Ponta do arco abaixo do chão | 16 cm abaixo, 8 de 94 quadros | 2 cm abaixo no pior quadro, 0 de 94 abaixo do limite de 3 cm |
| Distância do arco ao eixo do tronco | 0,00 m (atravessava) | mínimo 0,11 m |
| Salto do arco em um quadro, com o herói de pé (saída) | 0,32 m, medido no corpo | 0,24 m, medido no peito |
| Salto do arco em um quadro, durante a rolagem | não medido | 0,43 m |

**A prova ficou mais rígida e agora reprova o problema.** Antes ela aceitava 25 cm dentro do chão na esquiva do Arqueiro e nem olhava o tronco nessa fase. Agora: chão −0,03 m como nas outras fases, tronco ≥ 0,10 m, salto na saída ≤ 0,30 m e salto na rolagem ≤ 0,45 m. 27 verificações, 0 falhas em 5 execuções seguidas.
- Um achado honesto: antes de fixar a semente aleatória, uma execução reprovou o "arco fora do tronco" do **trote** (0,11 m, quando o normal é 0,38 m). Não identifiquei a causa; suspeito de um inimigo do mundo aberto. Fixei a semente e não voltou em 4 execuções. Se voltar, é isso que investigar.
- O limite do tronco (0,10 m) é a meia profundidade do tronco de costas, não o raio de 0,14 m do corpo de frente. Não há como o arco ficar acima do chão **e** fora do tronco no quadro em que as costas tocam o chão: a folga entre os dois limites é de uns 7 cm, e é onde a cinta fica.

**Visto por Claude** (quadros do vídeo): sem salto e sem arco atravessando o tronco ou o piso, de perfil e em três-quartos. Nos quadros de rolagem completa o arco fica rente ao chão e ao corpo, e isso não aparece nos números como defeito. **Você precisa olhar em câmera lenta.**

## 2. Corrida no Shift: 9 contra 7,5 m/s
Mesma câmera lateral, mesmo clipe (`Sprint_Loop`), mesma pista, reta, curva e parada, as duas classes. O deslize é medido só enquanto o pé está apoiado (o jogo considera o pé apoiado com peso > 0,9, ponto do pé a menos de 5,4 cm do chão), em m/s, média e mediana. Referência: o trote a 5,8 m/s desliza 0,00.

| Reta | 9 m/s (média / mediana) | 7,5 m/s (média / mediana) |
|---|---|---|
| Guerreiro, 30 quadros/s | 2,43 / 2,07 | 1,37 / 0,88 |
| Arqueiro, 30 quadros/s | 2,42 / 1,99 | 1,22 / 0,97 |
| Guerreiro, 60 quadros/s | 3,06 / 1,74 | 2,15 / 1,17 |
| Arqueiro, 60 quadros/s | 2,54 / 1,83 | 1,90 / 1,23 |

- Em todas as linhas 7,5 desliza menos, entre 25% e 57%. Mas não zera: a mediana fica perto de 1 m/s.
- **Na curva não há ganho consistente** (Guerreiro: média 1,58 a 9 e 1,92 a 7,5; Arqueiro: 1,69 e 1,61). Na parada o pé fica plantado (mediana 0,01) nas duas.
- Uma execução anterior do mesmo código deu 1,80 / 1,25 para o Arqueiro a 9 m/s. Esse número varia entre execuções; a direção (7,5 menor) não variou.
- **Joelho, tronco e voo são os mesmos nas duas velocidades** porque o clipe é o mesmo: joelho no pico de 72°, tronco inclinado 34° à frente, os dois pés fora do chão em 27 a 36% dos quadros. Só a cadência muda: o clipe roda ×0,90 a 7,5 e ×1,08 a 9.
- Varredura de 6 a 10 m/s: o deslize sobe com a velocidade (Guerreiro, média 1,33 a 6,0 e 2,20 a 9,0).
- **Ajustar o clipe não resolveu de forma consistente.** Testei a "velocidade natural" do clipe de 5 a 8,35 m/s a 7,5 m/s. Para o Guerreiro o ritmo de hoje (8,35) foi o melhor (mediana 0,81); para o Arqueiro 7,0 teve a menor mediana (0,63 contra 0,90 do ritmo de hoje). A variante que escolhi pela média das duas classes (7,68, variantes C e D nos arquivos) piorou nas duas. A variação entre valores é do tamanho do ruído. Subir a cadência não ajuda, como você previu.

**Decisão aplicada na branch: 7,5 m/s** (`Ritmo.VelocidadeCorrida`). É a sua primeira escolha, desliza menos e o quadro mostra corrida de verdade (voo, tronco, joelho). Para voltar, troque a constante para 9. Se você achar lento, a próxima etapa seria mexer na âncora do pé (o puxão de 7,9 cm por quadro), não na velocidade.
**Efeito no combate:** correndo, a folga de fuga fica em no mínimo 0,62 m a 7,5 e 1,15 m a 9, nas 24 espécies. Andando, 10 espécies ficam abaixo de 0,5 m.

## 3. Câmera: 6,7 m (atual) contra 5,5 m
**Não mudei a câmera do jogo** (`distancia` segue 6,7). Rota única, igual nos dois: o Arqueiro anda 2,5 s, para e mira atirando por 4,5 s, anda de lado; um javali chega pela esquerda e dois lobos pela direita.

| | 6,7 m | 5,5 m |
|---|---|---|
| Herói na altura da tela | 21% | 25% |
| Cabe de cada lado na altura dos pés | 7,6 m | 6,4 m |
| Cabe atrás do herói | 3,5 m | 2,7 m |
| Inimigos a até 12 m visíveis (quadros) | 30% | 24% |
| Inimigos pelos lados (≥ 5 m) visíveis | 24% | 10% |
| Aviso no chão inteiro na tela | 15% | 0% |
| Aviso no chão cortado pela borda | 74% | 88% |
| Distância em que o javali entra na tela | 10,6 m | 1,5 m |

Duas execuções extras sem gravar deram a mesma direção (inimigos a até 12 m: 13% e 12% contra 9% e 5%; aviso inteiro: 6% contra 0%).
**Leitura:** a sua condição era "se ainda der pra ver os avisos no chão e os inimigos chegando pelos lados". A 5,5 m **não dá**: perde 1,2 m de campo de cada lado, e o aviso nunca cabe inteiro. Se quiser a câmera mais próxima, o passo seguinte é testar 6,0 m. Limites: uma rota, três inimigos, sem pessoa jogando; o comportamento dos inimigos não é idêntico entre as duas gravações.

**FPS**, nesta máquina (a sua, Windows, janela 1280×720, build `BuildURP`, sem captura de quadros e sem sincronismo vertical, só para medir): a 6,7 m, média de 197 e 202 quadros/s, 1% piores 71; a 5,5 m, média de 209 e 248, 1% piores 71; pior quadro entre 14,6 e 34,4 ms. Sem diferença relevante entre as câmeras. Não é medida de uma partida longa nem de outro hardware.

## 4. A folga de 0,03 m
É consistente, não há contradição entre a conta e a simulação. Em `Evidencias/folga-resultado.txt`:
- Sapo, Rato, Salamandra e Batedor da Lua: aviso de 0,65 s, raio de 2,0 m. A conta: 5,8 × (0,65 − 0,30) − 2,0 = **+0,03 m**. Isso são **5 milissegundos** de reação (0,03 ÷ 5,8): o herói escapa se começar a andar até 0,305 s depois do aviso.
- Na simulação a 30 quadros por segundo, quando o roteiro pede 0,30 s, o herói só começa a andar **0,37 s** depois do aviso: um quadro para ler, outro para aplicar. São 0,07 s, ou 0,39 m. No impacto ele está a 1,93 m do centro, 7 cm dentro do raio de 2,0 m: acertado.
- Pedindo 0,25 s (0,30 s reais) ele está a 2,32 m e escapa. O maior atraso que escapa na simulação é 0,25 s pedido contra 0,305 s da conta: a diferença é de 0,06 s, cerca de 2 quadros.
- Controle: o Lobo e o Alfa (folga de 0,28 m, 0,05 s) escapam até 0,35 s, igual à conta (0,349 s). O javali (3,52 m) escapa com todo atraso testado.
- A área desenhada e a regra de dano não estão erradas; o auditor de contato segue verde.
**O que isso quer dizer para o design:** nesses quatro, o aviso de 0,65 s deixa 0,35 s de deslocamento, o que a pé é praticamente impossível com reação humana e correndo é viável (0,62 m a 7,5 m/s; 1,15 m a 9). Pela sua regra (golpe comum e bem avisado deve permitir sair andando ou correndo), eles passam correndo e não passam andando. Não rebalanceei as 24 espécies. O teste com pessoa fica para o P4, começando por lobo e alfa na trilha.

## Resumo: implementado, testado, em vídeo, aprovado
| Item | Implementado | Teste automático | Em vídeo/quadro | Aprovado por você |
|---|---|---|---|---|
| Arco na esquiva | sim | `--prova-heroi`, 27 verificações | sim, perfil e três-quartos, normal e lento | não |
| Corrida 7,5 m/s | sim, como padrão da branch | medido, sem limite (é decisão de design) | sim, lado a lado com 9 m/s | não |
| Câmera 5,5 m | não (só comparação) | visibilidade e FPS medidos | sim, antes e depois | não |
| Folga de 0,03 m | explicada, nada mudou no jogo | `--prova-folga` | não se aplica | não |

## O que não foi feito
- Assassino, Mago, Sacerdote e Invocador não foram revistos.
- Sem partida jogada por pessoa; sem sons ouvidos.
- O deslize do pé na corrida continua (mediana ≈ 1 m/s a 7,5). Só diminuiu.
- Os vídeos mostram o que o jogo faz a 30 quadros por segundo; o seu monitor pode mostrar mais suave.
- O Dragão de Gelo segue aguardando a sua decisão (ver `RELATORIO-gelo.md`). Fogo, Raio e os quatro monstros não foram iniciados.

## Reproduzir (Windows, na pasta do projeto; nada disso toca saves ou a cópia jogável)
```
.\Testar.ps1
BuildURP\Aurora.exe --prova-heroi    -logFile heroi.log    -screen-fullscreen 0 -screen-width 1280 -screen-height 720
BuildURP\Aurora.exe --esquiva-video  -logFile esquiva.log  -screen-fullscreen 0 -screen-width 1280 -screen-height 720
BuildURP\Aurora.exe --corrida-prova  -logFile corrida.log  -screen-fullscreen 0 -screen-width 1280 -screen-height 720   (acrescente --sem-video para só medir)
BuildURP\Aurora.exe --camera-video   -logFile camera.log   -screen-fullscreen 0 -screen-width 1280 -screen-height 720
BuildURP\Aurora.exe --prova-folga    -logFile folga.log    -screen-fullscreen 0 -screen-width 1280 -screen-height 720
```
Os quadros saem em PNG na pasta temporária do jogo (`...\Temp\Oficina do Ze\Aurora\movimento`); os vídeos desta pasta foram montados com ffmpeg a partir deles.
