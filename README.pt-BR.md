| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# Elemental Bombs: Chain Reactions

Jogo de ação e puzzle com quatro bombas elementais, arenas que mudam a cada explosão e reações em
cadeia que misturam os elementos. Feito com MonoGame (C#/.NET): uma campanha de doze fases e um jogo
rápido com arenas geradas.

Este é um **jogo didático**, feito com a skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): o código é todo documentado, e a
[documentação](#aprenda-com-o-código) explica como e por que ele foi feito assim.

## Recursos

- **Quatro elementos:** fogo queima, gelo congela, eletricidade corre por água e metal, ar empurra.
- **Seis combinações:** uma bomba atingida pela explosão de outro elemento se mistura com ele.
- **Uma arena que reage:** caixas, gelo, água, poças, óleo, metal, geradores, portas e chamas.
- **Quatro inimigos:** cada um com seu jeito de andar e suas fraquezas.
- **Doze fases, uma ideia em cada,** e pelo menos duas soluções para todas elas.
- **Três estrelas por fase:** sair, bater o tempo, usar poucas bombas. Estrelas abrem as próximas.
- **Jogo rápido:** arenas sorteadas a partir de um número, então uma boa pode ser repetida ou
  compartilhada.
- **Opções:** 5 idiomas (English, Português, Español, Italiano, Deutsch), volumes, tela cheia,
  4 temas de cores, prévia da explosão e uma chave para os efeitos de movimento.
- **Sem arquivos de imagem ou som:** a arte são formas simples, e os efeitos e a música do menu são
  sintetizados.

## Screenshots

Tiradas do jogo enquanto o bot de simulação jogava. O jogo está em inglês nas imagens.

| | |
|---|---|
| ![Menu principal](docs/media/images/main-menu.png) | ![Fio Desencapado: a eletricidade corre pela água](docs/media/images/live-wire.png) |
| ![Pavio Longo: o óleo leva o fogo](docs/media/images/long-fuse.png) | ![Derretimento: o plasma atravessa a parede de metal](docs/media/images/meltdown.png) |
| ![Onda de Frio: a rajada gélida congela e arremessa um inimigo](docs/media/images/cold-snap.png) | ![Laboratório: a tempestade de fogo dobra esquinas](docs/media/images/laboratory.png) |

## Vídeos

> **Nota:** os vídeos não têm som. O MonoGame não expõe o áudio final, então o gravador do jogo (F3)
> captura só a imagem.

Clique em uma imagem para abrir o vídeo.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261224-201359.mp4"><img src="docs/media/images/video-first-spark.png" alt="Fase 1, Primeira Faísca: duas caixas, duas bombas (0:20)"></a><br><sub>▶ Fase 1, Primeira Faísca: duas caixas, duas bombas (0:20)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-201423.mp4"><img src="docs/media/images/video-infestation.png" alt="Fase 2, Infestação: os dois errantes derrotados (0:38)"></a><br><sub>▶ Fase 2, Infestação: os dois errantes derrotados (0:38)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261224-201506.mp4"><img src="docs/media/images/video-thin-ice.png" alt="Fase 3, Gelo Fino: a ponte de gelo e a chama (0:21)"></a><br><sub>▶ Fase 3, Gelo Fino: a ponte de gelo e a chama (0:21)</sub></td>
</tr>
</table>

## Requisitos

O jogo de desktop só precisa do [.NET 10 SDK](https://dotnet.microsoft.com/download). As outras
versões são opcionais:

| Versão | Projeto | MonoGame | O que instalar além do .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/ElementalBombs` | DesktopGL 3.8.6.1 | Nada |
| Navegador | `src/ElementalBombs.Web` | WebGL2 3.8.7-preview.1 (uma prévia) | Workload `wasm-tools` |
| Android 9 ou mais novo | `src/ElementalBombs.Android` | Android 3.8.6.1 | Workload `android`, Android SDK e um JDK |

Os comandos estão em [Gerar as versões de navegador e Android](docs/03-how-to/README.pt-BR.md#gerar-as-versões-de-navegador-e-android).

## Executar

```bash
dotnet run --project src/ElementalBombs
dotnet test
```

O primeiro build restaura as ferramentas de conteúdo do MonoGame (`.config/dotnet-tools.json`) e
compila as fontes.

## Como jogar

| | Teclado | Controle | Toque |
|---|---|---|---|
| Mover | Setas ou WASD | Analógico esquerdo ou direcional | Polegar esquerdo, em qualquer ponto da metade esquerda |
| Soltar bomba | Espaço | A | Botão redondo à direita |
| Escolher o elemento | 1-4, Q/E | LB/RB | Toque no elemento |
| Reiniciar a fase | R | Y | Menu de pausa |
| Pausa | Esc ou P | Start | Botão no canto |
| Tela cheia | F11 ou Alt+Enter | | |
| Screenshot | F2 | | |
| Gravar vídeo (precisa do ffmpeg) | F3 | | |

Todos os dispositivos funcionam ao mesmo tempo. Com o dedo, os elementos passam para o lado
direito, junto do botão da bomba, e os menus têm um direcional, um **OK** e um **X** (voltar) na tela. Em builds Debug, **F9** vence e **F10** perde a fase
na hora.

| Bomba | Arena | Inimigos |
|---|---|---|
| Fogo | Queima caixas e óleo, derrete gelo | Mata a maioria |
| Gelo | Congela a água, que vira ponte, e apaga chamas | Congela; mata brasas |
| Elétrica | Corre por água e metal, liga geradores | Atordoa; mata em poças |
| Ar | Empurra caixas; caixa na água funda vira ponte | Empurra, até para dentro da água |

| Mistura | Resultado |
|---|---|
| Fogo + gelo | **Vapor:** uma nuvem que esconde você |
| Fogo + eletricidade | **Plasma:** longo alcance, quebra metal |
| Gelo + eletricidade | **Nevasca:** congela um quadrado, mesmo atrás de paredes |
| Fogo + ar | **Tempestade de fogo:** chamas que dobram esquinas |
| Gelo + ar | **Rajada gélida:** congela inimigos e os joga contra a parede |
| Eletricidade + ar | **Trovoada:** atinge inimigos e geradores em volta, mesmo atrás de paredes |

Suas próprias explosões também ferem você, menos as de ar e de vapor.

## Aprenda com o código

| Capítulo | O que você vai aprender |
|---|---|
| [1. Arquitetura](docs/01-architecture/README.pt-BR.md) | Camadas, a regra "o Core não conhece o MonoGame", padrões, coordenadas |
| [2. Elementos e reações](docs/02-elements-and-reactions/README.pt-BR.md) | Game loop, movimento em grade, explosões como dados, cadeias, inimigos |
| [3. Receitas](docs/03-how-to/README.pt-BR.md) | Adicionar fase, inimigo, texto, som; capturar; publicar |
| [4. Fases e equilíbrio](docs/04-stages-and-balance/README.pt-BR.md) | Desenho das fases, estrelas, arenas geradas, o bot e a simulação |
| [5. Áudio](docs/05-audio/README.pt-BR.md) | Sons e música sem arquivos |

Regras garantidas pelo build: avisos são erros, sem usings implícitos, tipos de referência anuláveis
e **documentação XML obrigatória** em todo membro público.

## Release

`scripts/publish.ps1` roda os testes e gera um pacote autocontido por sistema em
`artifacts/release/<versão>/` ([detalhes](docs/03-how-to/README.pt-BR.md#publicar-uma-release)).

## Contribuição e licença

Contribuições são bem-vindas: veja [CONTRIBUTING](CONTRIBUTING.pt-BR.md). O código está sob a
[licença MIT](LICENSE).

## Créditos

Conceito original: [Elemental Bombs: Chain Reactions](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/elemental-bombs-chain-reactions), do repositório
[project-ideas](https://github.com/cpzjunior/project-ideas). Ele se inspira em clássicos de ação com
bombas e labirintos; personagens, arenas, arte e som daqui são originais.

Fontes: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) e Anonymous Pro (Mark
Simonson), ambas sob a SIL Open Font License (veja `src/ElementalBombs/Content/Fonts`). Música e
efeitos sonoros: originais, gerados pelo código do jogo.
