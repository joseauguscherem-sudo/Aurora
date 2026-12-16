# Câmera nova

Branch `cloud/aurora-bestiario`. Não foi aprovada por você. Dentro do jogo, a tecla **V** troca entre a câmera nova e a antiga, e a escolha fica guardada.
Vídeo: `Evidencias/Camera-nova-antes-depois.mp4` (antiga à esquerda, nova à direita, mesma rota).

## O que estava ruim
Na mira do Arqueiro o zoom caía de 59 para 39 graus: o herói ocupava 35% da tela, cabiam 4,5 m de cada lado, e **nenhum** círculo de aviso em volta do herói cabia fora da barra de habilidades. Andando, o herói ficava baixo na tela e o chão perto dele sumia atrás da barra.

## O que mudou
- Exploração: mais perto (5,7 m em vez de 6,7 m).
- Combate (golpe avisado, inimigo alertado a menos de 16 m ou dano recente): abre para 7,4 m e inclina um pouco mais, em 0,6 s; volta em 1,6 s.
- Mira: a 6 m, sobre o ombro direito, com 56 graus em vez de 39.
- Nos três casos a lente inclina um pouco para baixo, para sobrar chão em volta do herói.
- A roda do mouse e o movimento do mouse continuam mandando. No dragão, montado e nas grutas a câmera é a de antes.

Valores em `Assets/Scripts/Core/Enquadramento.cs`; a câmera em `Assets/Scripts/CameraJogo.cs`.

## Medido (mesma rota, um javali chegando, 1280x720)
| | Antiga | Nova |
|---|---|---|
| Exploração: herói na altura da tela | 21% | 24% |
| Exploração: maior círculo de aviso inteiro em volta do herói | 2,5 m | 2,8 m |
| Exploração: cabe de cada lado na altura dos pés | 7,6 m | 6,7 m |
| Mirando: herói na altura da tela | 35% | 26% |
| Mirando: maior círculo de aviso inteiro | nenhum | 2,7 m |
| Mirando: cabe de cada lado | 4,5 m | 5,8 e 6,7 m |
| Mirando: cabe atrás do herói | 1,8 m | 3,4 m |
| Quadros com a câmera colada no herói ou enterrada | 0 | 0 de 3009 |

FPS nesta máquina, sem sincronismo vertical, só para medir: antiga média 297 (1% piores 181), nova média 260 (1% piores 79). A diferença nos piores quadros apareceu em todas as execuções da nova e eu não investiguei; muito acima de 60 nos dois casos.

## Limites
- Uma rota só, numa encosta sem casas nem árvores perto, com um inimigo à vista. **Não testei a nova na vila, na mata fechada nem contra vários inimigos**, e ninguém jogou com ela.
- Perde 0,9 m de cada lado na exploração, por estar mais perto.
- O aviso comprido do javali (10 m) não cabe inteiro em nenhuma das duas.
- Uma primeira versão colava a câmera dentro do herói no combate (o foco descia para baixo do chão). O teste pegou antes de sair; agora `--camera-video` reprova se isso voltar.
