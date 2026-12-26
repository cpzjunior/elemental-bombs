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

## Gerar as versões de navegador e Android

As duas compilam os mesmos arquivos do jogo de desktop; cada projeto só acrescenta um ponto de
entrada e uma classe de plataforma. Elas não estão na solution, porque precisam de ferramentas
extras e o jogo de desktop não.

### Navegador

**Usa:** o projeto `src/ElementalBombs.Web`, o .NET compilado para WebAssembly e uma prévia do
MonoGame, a primeira com suporte à web.

**Instale**, só uma vez (o `dotnet-serve` é um pequeno servidor web para testar):

```bash
dotnet workload restore src/ElementalBombs.Web/ElementalBombs.Web.csproj
dotnet tool install -g dotnet-serve
```

**Gere e teste:**

```bash
dotnet publish src/ElementalBombs.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Abra `http://localhost:8080`. Abrir o `index.html` direto do disco não funciona. Para publicar,
envie o conteúdo de `artifacts/web/wwwroot` para o itch.io ou o GitHub Pages como está. Os saves
ficam no navegador do jogador.

### Android

**Usa:** o projeto `src/ElementalBombs.Android`, o MonoGame estável, o Android SDK e um JDK. O Visual
Studio não é necessário.

**Instale**, só uma vez. O segundo comando baixa o Android SDK e o JDK para `C:\android` e aceita
as licenças do Android; os dois últimos dizem ao build onde eles estão. No Linux e no macOS, troque
as pastas e defina as duas variáveis no seu shell.

```powershell
dotnet workload install android
dotnet build src/ElementalBombs.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Depois, abra um novo terminal. Se você usa o Visual Studio, a carga de trabalho "Desenvolvimento de
interface do usuário de aplicativo multiplataforma do .NET" substitui este passo.

**Gere e teste**, com um celular conectado (depuração USB ligada) ou um emulador aberto:

```bash
dotnet build src/ElementalBombs.Android -t:Run
```

Para ter um `.apk` e copiar para o celular, use `./scripts/publish.ps1 -Android`
([Publicar uma release](#publicar-uma-release)).

Para atender outro sistema, implemente `Platform/IGamePlatform.cs` em um projeto como esses.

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

O script vem da skill e encontra sozinho o projeto, o nome e a versão. `-Web` acrescenta a
versão de navegador em `.zip` e `-Android` acrescenta um `.apk`, assinado com a chave de debug
do computador que o gera: o celular só atualiza o jogo se o `.apk` novo tiver a mesma chave.
