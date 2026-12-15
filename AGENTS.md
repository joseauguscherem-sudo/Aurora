# Aurora — orientações para continuar
Trabalhe só nesta pasta. A cópia Godot 5e6633f na pasta irmã é referência preservada. Não substitua saves dela. Português brasileiro e custo adicional zero. Nunca grave tokens, chaves ou arquivos de licença no projeto. Não envie recursos a repositórios públicos. Não marque algo como aprovado pelo José sem aceite explícito.

## Entrada
- Leia README.md e Tools/origens.json. O nome Aurora é provisório.
- Unity 6000.7.0f1, URP 17.7.0 (Assets/Settings/AuroraURP.asset), entrada clássica, Windows x64. Assets/Editor/Preparar.cs cria uma cena vazia. Jogo.Abrir instancia o controlador depois do carregamento. Não duplicar o controlador na cena.
- Execute Testar.ps1 para testar o núcleo sem Unity. Compilar.ps1 usa a licença ativa local e gera BuildPatio/Aurora.exe. Inspecione build.log. Registre separadamente compilação, teste lógico, vídeo nativo e aceite visual.
- Arte vem dos arquivos locais. Tools/exportar.py requer Blender 5.3 em modo background e a pasta Aurora como diretório de trabalho. Tools/validar_fbx.py reabre cada FBX e grava Tools/fbx.json. Não distribuir os modelos avulsos. Preserve os avisos de Tools/LICENCAS-ORIGEM.txt. Verifique origem e direitos dos modelos Meshy antes de distribuição.

## Responsabilidades
- Assets/Scripts/Core não depende de Unity. Caminhos.cs tem as seis famílias e cinco caminhos por família. Mundo.cs guarda espécies, dados do personagem e recompensas. Cerebro.cs decide o comportamento por espécie, distância, memória e estado.
- Jogo.cs contém entrada, câmera, ciclo e saves. Há três arquivos viajante-N.json em Application.persistentDataPath e cópia .bak. Índices de caminhos e inimigos são persistidos. Antes de reordenar, introduza identificadores estáveis e migração versionada.
- Cenario.cs monta a vila e regiões. Encontros.cs executa as decisões. Poderes.cs contém os efeitos e o combate. Jornada.cs cuida dos objetivos e serviços. Interface.cs cuida das telas.
- Tools/Verificar.cs deve ficar fora de Assets. Para uma nova regra, acrescente casos de sucesso e recusa, rode os testes e valide no Editor. A serialização XML do teste não substitui teste de save JSON no Unity.
- Meta de longo prazo: RPG cooperativo para quatro com mundos persistentes. Começa como aventureiro e pode tornar-se imperador. Família fixa por personagem após o pátio. Só o caminho dentro da família muda fora do combate. Patio.cs e Fulgor.cs controlam o treinamento e os efeitos. Tools/heroi.py recompõe os dois trajes. Tools/texturas.py gera Tintas depois de exportar os FBX. Raridade de um caminho justifica crescimento acelerado. Reservar efeitos que atravessam o horizonte para poucos poderes. A primeira prioridade de qualidade é movimento e clareza do contato. Não confundir volume visual e raio de dano.
- Ao alterar animações, confira sem partículas primeiro. Validar de frente, de lado e por baixo, em velocidade normal e lenta, incluindo o retorno do ciclo. Conferir aviso, alcance, parede, alvo e desaparecimento do efeito após validar o movimento. Não substituir um original por uma versão visualmente reprovada.

## Publicação local
Após cada alteração jogável, execute Compilar.ps1 na sessão gráfica do José com Aurora fechado. Ele gera BuildURP, depois chama Publicar.ps1 para testar dois saves temporários e as seis supremas. O teste abre uma janela por cerca de meio minuto. A publicação salva cópias anteriores em BuildBackup com data e hora, atualiza BuildPatio e Downloads\Aurora - RPG e compara os hashes. Confirme os dois destinos antes de avisar que a versão está disponível. Não use Preparar.Compilar diretamente para publicar. Não exclua backups sem autorização.
Supremas.cs desenha os efeitos por família. Poderes.cs define o alcance e o dano. Para conferir em jogo, use Tab e R no pátio.

## Encontros
Na campanha, ataques diretos atualizam a memória de curta ou longa distância de cada rival. O limite de seis pontos permite mudar de estratégia. Dano contínuo, invocações e o pátio ficam fora dessa contagem. Lobos próximos coordenam as janelas de ataque. Dragões com metade da vida ou menos alternam entre linha e círculo. Prova.cs simula a entrada de um segundo lobo durante o aviso e a transição do dragão de fogo. A prova usa um herói temporário.

## Bestiário e contato dos inimigos
A prévia mede todas as poses de cada espécie (Bestiario.cs, regras em Core/Enquadre.cs): centraliza, sobe só o que atravessaria a plataforma e encolhe só se passar de 2,0 m de altura ou 1,5 m de raio. Não confie na pose de bind do Modelo para posicionar criaturas animadas. BakeMesh(malha,true) com TransformPoint dá o tamanho de tela; com false os vértices vêm 100 vezes maiores. Prova.cs falha com exit 43 se alguma espécie sair do quadro. A regra de contato da investida (javali, corvo) está em Investida.Passou e Investida.Machuca, usadas pelo jogo e por Tools/Verificar.cs. Assets/Editor/InspecionarCriaturas.cs mede malha, materiais e peças de cada FBX sem janela. O relatório e as pendências de modelo (lenhador, rato, urso, salamandra) estão em Evidencias/RELATORIO-bestiario.md.

## Paisagem e exploração
Paisagem.cs gera o chão, a vegetação, a iluminação e as aves. Os shaders Firmamento e Prado animam céu e capim. Mantenha o material Folhagem em Resources para o Unity incluir a variante de recorte alfa. Exploracao.cs posiciona os 24 locais antes de gerar as árvores. Preserve os índices de 0 a 23 em Heroi.descobertas (rota × 3 + tipo). O zero de saves antigos indica nenhum local coletado. Prova.cs verifica os três tipos na rota norte, os testes de saves usam o último índice da última rota.

## Relevo e galerias
A ordem de inicialização em Mundo é importante. MontarMarcos e Portais definem as áreas planas usadas em Relevo.cs antes de Paisagem chamar GerarSolo. Altura interpola os triângulos em uma grade de 2 metros e Chao inclui as pontes. Use Livre para movimento na superfície. Os avisos em Poderes acompanham o solo. Correnteza.shader compartilha a expressão de Canal com Relevo.cs.
Grutas.cs instancia o interior abaixo do terreno ao interagir. CaminharGruta verifica as células laterais e a câmera usa Cabe. Preserve os três bits por gruta no campo tesouros de Heroi. Os dois primeiros são os selos e o último registra a relíquia. Prova.cs percorre as quatro grutas, testa a saída e confere duas travessias.
