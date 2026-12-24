| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 5. Áudio

Não há arquivos de som. Todo efeito e a música do menu são calculados quando o jogo abre.

## Efeitos

Um efeito é uma onda que desliza de um tom a outro enquanto some:

```csharp
Add(SoundCue.Ice, ToneGenerator.Generate(1300f, 700f, 0.3f, Waveform.Triangle, 0.32f));
```

De 1300 Hz até 700 Hz, em 0,3 s, com uma onda suave, a 32% do volume. A 44.100 amostras por segundo,
são 13.230 números.

| Onda | Parece | Usada em |
|---|---|---|
| Triangle | Uma flauta | Gelo, menus, boas notícias |
| Square | Um console antigo | Eletricidade, dano |
| Noise | Ronco no grave, chiado no agudo | Fogo, vento, água |

O ruído é um nível aleatório que muda duas vezes por ciclo, então o tom dele ainda significa algo. Os
números aleatórios têm semente fixa: o som é igual toda vez que o jogo abre.

Dois detalhes importam para o ouvido. Cada som leva 4 ms para subir, porque um começo brusco estala. E
cada elo de uma reação em cadeia toca um pouco mais agudo, então o jogador ouve o tamanho da cadeia.

## Música

`MenuTheme` é uma partitura escrita como dados: 16 compassos a 96 batidas por minuto, ou
64 × 60 / 96 = 40 segundos por volta. O que a mantém agradável depois de uma hora:

* a melodia só usa a escala pentatônica de mi menor (E G A B D), em que nenhuma nota briga com outra;
* nada passa de G5 (784 Hz);
* a terceira seção tira o tambor, para descansar o ouvido;
* `SongRenderer` aplica um filtro passa-baixa, que tira a parte áspera das ondas.

Os testes conferem a escala, a nota mais alta, a duração da volta e o pico de volume. Se a música é
boa, só uma pessoa pode dizer.

## Reprodução

`AudioService` toca os efeitos e `MusicService` repete a música, baixando-a durante a partida. Em uma
máquina sem áudio, os dois ficam em silêncio e o jogo continua.
