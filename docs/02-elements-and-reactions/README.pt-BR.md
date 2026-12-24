| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 2. Elementos e reações

## O loop

O MonoGame chama `Update` e `Draw` 60 vezes por segundo. Cada `StageRun.Update` faz as mesmas coisas
na mesma ordem:

1. Obedece ao jogador: elemento, bomba, passo.
2. Queima os pavios e explode o que venceu.
3. Espalha o fogo e envelhece o vapor.
4. Move os inimigos.
5. Fere quem está em perigo.
6. Confere toques, água funda e a saída.

O passo tem teto de 1/30 s: um engasgo do computador deixa o jogo mais lento em vez de quebrá-lo.

## Movimento em grade

`GridWalker` vai sempre do centro de uma célula ao centro de uma vizinha. Isso dá três coisas de
graça: um toque curto anda exatamente uma célula, ninguém prende em quinas, e o bot pode falar em
células. Com duas teclas pressionadas, `Directions.Split` tenta primeiro a que vira.

## Piso e bloco

Cada célula tem um **piso** e pode ter um **bloco** em cima. Separar os dois é o que mantém as
reações pequenas:

| Antes | Fogo | Gelo | Elétrica | Ar |
|---|---|---|---|---|
| Caixa | Queima | | | Desliza até 3 células |
| Bloco de gelo | Vira poça | | | |
| Água funda | | Vira gelo (uma ponte) | Conduz | |
| Ponte de gelo | Volta a ser água | | | |
| Poça | Seca | Vira geada | Conduz | |
| Óleo | Queima e espalha | Apaga, se estiver queimando | | |
| Chama | | Apaga | | |
| Gerador | | | Liga | |
| Bloco de metal | | | Conduz | |

Uma caixa empurrada para a água funda vira tábuas, uma ponte que nunca derrete. Ninguém escreveu a
regra "derreta um bloco de gelo para fazer uma poça e eletrocute quem estiver nela": ela sai da
tabela.

## Explosões como dados

Uma explosão é uma entrada no `BlastCatalog`:

```csharp
new(BlastKind.Plasma, BlastShape.Piercing, ExtraRange: 2, Burns: true, Shocks: true, BreaksMetal: true),
```

`StageRun` nunca pergunta "é plasma?". Pergunta se queima, dá choque ou quebra metal.

| Forma | Alcance |
|---|---|
| Cross | Quatro braços; o primeiro bloco para cada um |
| Piercing | Quatro braços que só param em paredes, portas e geradores |
| Flood | Células abertas, passo a passo, dobrando esquinas |
| Square | Um quadrado, com ou sem paredes |
| Lightning | As células em volta, mais todo inimigo e gerador a até 5 células |

`BlastPlanner` transforma uma forma em uma lista de células **sem mudar nada**. Três clientes usam:
a própria explosão, as marcas no chão e o bot. A prévia não mente, porque é o mesmo código.

## Cadeias

Uma explosão que alcança uma bomba não a explode na hora. `Bomb.Trigger` acende um pavio curto
(0,14 s) e decide no que ela se transforma:

* mesmo elemento, ou uma combinação: a bomba explode como ela mesma;
* outro elemento puro: `BlastCatalog.Combine` dá a mistura.

![Plasma: o fogo detonou uma bomba elétrica](../media/images/meltdown.png)

Exemplo com fogo em (1, 1) e elétrica em (2, 1), solta 0,3 s depois:

| Tempo | O que acontece |
|---|---|
| 0,00 s | A de fogo é solta |
| 0,30 s | A elétrica é solta |
| 2,40 s | A de fogo explode e alcança a elétrica |
| 2,54 s | A elétrica explode como plasma |

A ordem não importa para o resultado, só para o lugar: a mistura acontece onde está a **segunda**
bomba. Por que não misturar três elementos? Porque quatro elementos já dão seis pares para lembrar, e
trios trariam mais regras do que ideias.

## Fogo que viaja

Óleo em chamas manda uma faísca para cada vizinho, que chega 0,08 s depois. Óleo acende óleo e
caixas; uma caixa em chamas acende só óleo. Esse detalhe importa: se caixas acendessem caixas, uma
bomba limparia qualquer depósito. O óleo também detona bombas, e se mistura com elas como o fogo.

## Vento

O vento trata cada braço da ponta mais distante para a mais próxima, então o que está longe abre
espaço para o resto. Um inimigo de pé desliza 3 células. Um congelado desliza até algo pará-lo, e
**estilhaça** se esse algo for duro. Na água funda, os dois se vão.

## Inimigos

| Inimigo | Anda | Fraqueza |
|---|---|---|
| Errante | Ao acaso, evitando voltar | Tudo que fere |
| Caçador | Pelo caminho mais curto, a até 8 passos de você; erra 20% das vezes | Tudo que fere |
| Brasa | Ao acaso, até você estar em linha livre; então dispara | Gelo mata; fogo não faz nada |
| Blindado | Na sua direção, de qualquer lugar, devagar | Só congelado, ou plasma |

O caminho mais curto vem de uma busca em largura (`ArenaPaths`). Ela procura de trás para frente, a
partir do objetivo, e a resposta já diz qual vizinho do inimigo está mais perto.

Inimigos congelados, atordoados ou empurrados não ferem. Dentro do vapor, `IEnemyView.PlayerCell` é
`null`, e todos voltam a vagar.

![O jogador se esconde de dois blindados dentro do vapor](../media/images/fogbound.png)

## Justiça

* As células em perigo são marcadas antes da explosão (dá para desligar).
* Perder uma vida dá 2,5 s de escudo, e os inimigos ignoram um jogador com escudo.
* Um inimigo congelado treme antes de descongelar.
* Quando a última bomba acaba, o jogo diz como reiniciar.
