| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 3. Receitas

## Adicionar uma fase

1. Adicione um valor em `StageId` e uma entrada em `StageCatalog`, na ordem da campanha.
2. Desenhe a arena com 11 linhas de 17 caracteres. A borda deve ser parede; um `@` e um `E`.

| Símbolo | Significa | Símbolo | Significa |
|---|---|---|---|
| `#` | Parede | `c` | Caixa |
| `.` | Piso | `i` | Bloco de gelo |
| `~` | Água funda | `M` | Bloco de metal |
| `,` | Poça | `G` | Gerador |
| `=` | Placa de metal | `D` | Porta |
| `o` | Óleo | `F` | Chama |
| `@` | Início | `E` | Saída |
| `w` | Errante | `h` | Caçador |
| `e` | Brasa | `a` | Blindado |

3. Adicione `stage.<Id>`, `stage.<Id>.description` e `stage.<Id>.help`
   ([textos](#adicionar-um-texto-traduzido)).
4. Escreva duas soluções em `tests/ElementalBombs.Tests/StageSolutions.cs`
   ([roteiro](../04-stages-and-balance/README.pt-BR.md#o-bot)).
5. Rode os testes. Eles repetem as duas soluções e reclamam de textos que não cabem.

## Adicionar um inimigo

1. Adicione um valor em `EnemyKind` e uma entrada em `EnemyCatalog`: comportamento, velocidades,
   visão, fraquezas.
2. Dê a ele uma letra em `ArenaMap.Parse` e em `ArenaGenerator.SymbolOf`, e inclua a letra em
   `ScreenDrawing.DrawArena`.
3. Desenhe-o em `ActorArt.DrawEnemy` e adicione o texto `enemy.<Kind>`.

Só um jeito novo de andar precisa de código novo: um valor em `Behavior` e um caso em `Enemy`.

## Adicionar um texto traduzido

Adicione uma linha na tabela de `scripts/generate-texts.cs`, com os cinco idiomas, e rode:

```bash
dotnet run scripts/generate-texts.cs
```

Nunca edite os JSON à mão. As fontes só têm caracteres Latin-1.

## Adicionar um idioma

Adicione uma coluna no script, um `Language` em `LanguageCatalog` e, se preciso, o código de duas
letras em `FromCulture`. Os testes conferem se não falta nenhuma chave.

## Adicionar uma opção

1. Uma propriedade em `GameSettings`, com os limites em `Sanitize`.
2. Um método em `GameServices` que aplica e salva.
3. Uma linha em `OptionsScene`: `ChoiceItem`, `SliderItem` ou `ButtonItem`.
4. O texto dela.

![Opções](../media/images/options.png)

## Adicionar uma tela (cena)

Herde de `Scene`, sobrescreva `Update` e `Draw` e abra com `Services.Scenes.Switch(...)`. Assine
eventos em `Enter` e cancele em `Exit`.

## Adicionar um efeito sonoro

Adicione um valor em `SoundCue`, uma linha no construtor de `AudioService` e um `Play` onde o evento
é ouvido ([capítulo 5](../05-audio/README.pt-BR.md)).

## Mudar a música

Edite acordes e melodia em `Audio/Music/MenuTheme.cs`. Os testes a mantêm dentro da escala e abaixo
de G5.

## Mudar o ícone

Edite `scripts/make-icon.cs` e rode `dotnet run scripts/make-icon.cs`.

## Capturar screenshots e vídeo

* **F2** salva um PNG em `Imagens/Elemental Bombs/`.
* **F3** inicia e para um MP4 em `Vídeos/Elemental Bombs/`.

As capturas têm sempre 1280x720, seja qual for o tamanho da janela. Se o sistema não tiver essas
pastas, elas vão para `Elemental Bombs/` na pasta do usuário. O vídeo precisa do
[ffmpeg](https://ffmpeg.org) no `PATH`: no Windows, `winget install Gyan.FFmpeg`, e depois reabra o
terminal ou a IDE.

O vídeo não tem som, porque o MonoGame não expõe o áudio final. Para um trailer com som, use um
gravador de tela como o OBS Studio. Pare a gravação com F3 ou fechando a janela; o botão Stop do
depurador mata o jogo e pode quebrar o arquivo.

## Publicar uma release

`scripts/publish.ps1` gera os pacotes que os jogadores baixam. Ele roda no PowerShell 7.4+
(Windows, Linux ou macOS):

1. Mude a versão em **dois** lugares: `<Version>` no `ElementalBombs.csproj` e
   `GameInfo.Version` (mostrada no menu). O script para se os dois não baterem.
2. Rode `./scripts/publish.ps1` na raiz do repositório. Ele roda os testes, publica um build
   Release autocontido por sistema (o jogador não precisa do .NET) e empacota cada um em
   `artifacts/release/<versão>/`.
3. Crie a tag `v<versão>` (por exemplo `v1.1.0`) no GitHub e anexe os pacotes na release.

O padrão são todos os sistemas desktop que o MonoGame suporta: Windows, Linux e macOS, cada um
em x64 e ARM64. Escolha menos com `-Runtimes win-x64, linux-x64`. Builds Release não têm as
teclas de debug (F9/F10). Os pacotes de Windows são `.zip`; os de Linux e macOS são `.tar.gz`,
que guarda a permissão de executar o jogo. O build de macOS não é notarizado pela Apple, então
na primeira abertura o jogador precisa autorizá-lo nos ajustes de privacidade e segurança do
sistema.

O script vem da skill e encontra sozinho o projeto, o nome e a versão. As opções `-Web` e
`-Android` exigem um projeto para a plataforma, que este jogo ainda não tem.
