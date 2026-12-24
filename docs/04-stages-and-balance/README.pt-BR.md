| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 4. Fases e equilíbrio

![Tela da campanha](../media/images/campaign.png)

## Uma ideia por fase

Uma fase é um texto mais um `RunRules`. Cada uma acrescenta uma única ideia, e a apresentação explica
**o que** um elemento faz, nunca **onde** usá-lo: achar o lugar é o puzzle.

![Apresentação de uma fase](../media/images/stage-intro.png)

## Duas soluções

Se um puzzle tem só uma resposta, o jogador está adivinhando o que o autor pensou. Toda fase daqui
tem pelo menos duas, e `StageSolutions.cs`, nos testes, guarda ambas como roteiros. Em Gelo Fino, por
exemplo:

| Caminho | Bombas |
|---|---|
| Congelar o lago e apagar a chama | Gelo, gelo |
| Derreter o bloco de gelo e congelar o canal | Fogo, gelo |

Os testes repetem as duas. Se uma mudança nas regras fechar um caminho, o build diz qual fase
quebrou.

## Estrelas

| Estrela | Por |
|---|---|
| 1 | Chegar à saída |
| 2 | Chegar dentro do tempo |
| 3 | Chegar dentro do limite de bombas |

As estrelas não se somam entre partidas: a campanha guarda a melhor partida inteira. As fases abrem
pelo **total** de estrelas, então quem travou pode voltar e melhorar outra fase.

![Tela de resultado](../media/images/result.png)

## Jogo rápido

`ArenaGenerator` põe paredes em células alternadas e sorteia caixas e células especiais. O acaso pode
fechar o caminho, então a arena passa por uma busca que trata caixas e blocos de gelo como abertos.
Se falhar, outra é sorteada. Consertar a arena daria mais código e resultados mais estranhos.

O canto inicial fica sempre livre e os inimigos começam a pelo menos 7 passos. O número da arena é a
semente: o mesmo número, com os mesmos inimigos e caixas, dá a mesma arena.

![Jogo rápido](../media/images/quick-play.png)

## O bot

`PlayerBot` segue um roteiro curto:

| Ordem | Significado |
|---|---|
| `3,2` | Ir até a célula |
| `3,2 fire` | Ir até lá e soltar uma bomba |
| `hide` | Achar abrigo e esperar tudo explodir |
| `wait 1.5` | Esperar em segurança |
| `fight` | Atacar até não sobrar inimigo |
| `exit` | Andar até a saída, abrindo caminho |

`BotSenses` responde às duas perguntas dele: que células podem ferir em breve, e a que distância está
o inimigo mais próximo. Três perfis jogam: *weak* (fraco) reage tarde e às vezes trava depois de
soltar a bomba, *medium* (médio) raramente trava, e *strong* (forte) nunca.

## Equilíbrio por simulação

`BalanceSimulator` joga sem gráficos, na velocidade que o processador permitir. Fração de 200
partidas que chegou à saída com a primeira solução gravada:

| Fase | Ideia | Fraco | Médio | Forte |
|---|---|---|---|---|
| 1. Primeira Faísca | Fogo queima caixas | 100% | 100% | 100% |
| 2. Infestação | Os primeiros inimigos | 71% | 98% | 97% |
| 3. Gelo Fino | Pontes e chamas | 100% | 100% | 100% |
| 4. Fio Desencapado | Condutores e geradores | 100% | 100% | 100% |
| 5. Vento Contrário | Empurrar caixas na água | 100% | 100% | 100% |
| 6. Pavio Longo | Óleo leva o fogo | 100% | 100% | 100% |
| 7. Derretimento | Plasma | 100% | 100% | 100% |
| 8. Neblina | Vapor e blindados | 67% | 83% | 89% |
| 9. Onda de Frio | Rajada gélida e brasas | 51% | 76% | 60% |
| 10. Brancura Total | Nevasca | 97% | 99% | 100% |
| 11. Célula de Tempestade | Trovoada | 96% | 96% | 98% |
| 12. Laboratório | Tudo | 42% | 29% | 34% |

Jogo rápido, 200 arenas diferentes:

| Inimigos | Fraco | Médio | Forte |
|---|---|---|---|
| Fácil | 70% | 95% | 94% |
| Normal | 48% | 75% | 70% |
| Difícil | 17% | 51% | 42% |

Como ler:

* A primeira fase precisa ser fácil até para o bot fraco. E é.
* As fases de puzzle ficam perto de 100% porque o roteiro já sabe a resposta. O número mostra que o
  caminho funciona, **não** que o puzzle é fácil.
* Onde o combate decide (fases 2, 8, 9 e 12), os números medem mesmo o perigo.
* O bot não é um especialista. Ele ataca um inimigo por vez e nunca usa vapor ou cadeias por conta
  própria, por isso *strong* nem sempre fica acima de *medium*. Uma pessoa deve ir melhor, e só um
  teste jogando diz quanto.
