| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 1. Arquitetura

O jogo inteiro segue uma regra: **o `Core/` não conhece o MonoGame**. Todo o resto existe para
mostrar o que acontece no Core ou para dizer a ele o que o jogador quer.

```text
Input ──RunCommand──▶ Core (StageRun) ──eventos──▶ Scenes, Audio
                         │
                         └──estado somente leitura──▶ Rendering
```

Para quem vem de aplicações de negócio: o Core é a camada de domínio, as cenas são os controllers e
o MonoGame é o framework web. Útil, substituível e mantido do lado de fora.

## Pastas

| Pasta | Responsabilidade | Pode depender de |
|---|---|---|
| `Core/` | Arena, bombas, inimigos, fases, progresso, bot, simulação | Só .NET |
| `Scenes/` | Uma classe por tela; conecta tudo | Todas |
| `Rendering/` | Primitivas, arte, layout, captura | Core, MonoGame |
| `Input/` | Dispositivos transformados em comandos | Core, MonoGame |
| `Platform/` | O que muda entre desktop, navegador e Android | MonoGame |
| `Audio/` | Sintetizador e reprodução | MonoGame |
| `UI/`, `Localization/`, `Settings/` | Menus, textos, preferências salvas | Core, MonoGame |

O que isso compra: os testes nunca abrem uma janela, e milhares de partidas podem ser simuladas para
conferir se toda fase tem saída
([capítulo 4](../04-stages-and-balance/README.pt-BR.md#equilíbrio-por-simulação)).

## Padrões e onde encontrá-los

| Padrão | Onde | Por quê |
|---|---|---|
| Composition root | `ElementalBombsGame.LoadContent` | Os serviços são criados uma vez, em um lugar legível |
| Máquina de estados | `SceneManager` | Uma tela ativa; a troca espera o próximo update |
| Observer | `Core/Events/EventBus.cs` | A partida diz "uma caixa andou"; som e partículas reagem |
| Strategy | `IPlayerController` | Os dispositivos do jogador e o bot são intercambiáveis |
| Command | `RunCommand` | Controladores pedem; `StageRun` decide |
| Dados no lugar de código | `BlastCatalog`, `EnemyCatalog`, `StageCatalog` | Uma variante nova é uma entrada nova, não um `if` novo |

### Eventos, na prática

```csharp
Listen<DoorsOpened>(_ =>
{
    Services.Audio.Play(SoundCue.Open);
    ShowBanner(Text.Get("run.doorsOpen"), Theme.Good);
});
```

`StageRun` publicou o evento sem saber que existe som. As cenas assinam em `Enter` e cancelam em
`Exit`; esquecer a segunda metade manteria telas mortas reagindo para sempre.

### Regras como records

`RunRules` é um record imutável com todos os números de uma partida. Uma fase é
`RunRules.Default with { FireBombs = 3, ParBombs = 1, ... }`, e o jogo rápido monta o seu a partir do
menu. Ninguém muda as regras no meio da partida por acidente.

### Uma visão estreita para os inimigos

Inimigos recebem um `IEnemyView`, não o `StageRun` inteiro. Ele responde quatro perguntas, e uma
delas, "onde está o jogador?", pode responder `null`. O vapor esconde o jogador em uma única linha de
código, e nenhum inimigo trapaceia lendo outra coisa.

## Um jogo, várias plataformas

`Platform/IGamePlatform.cs` lista tudo o que muda entre os sistemas: onde ficam os saves, se o
jogo pode fechar, se ele roda em uma janela, se o dedo é o controle habitual. As cenas fazem
perguntas ("posso sair?") e nunca verificam em que sistema estão.

| Projeto | Classe de plataforma | Saves | Fica de fora |
|---|---|---|---|
| `src/ElementalBombs` | `DesktopPlatform` | Arquivos | — |
| `src/ElementalBombs.Web` | `WebPlatform` | `localStorage` do navegador | Capturas, "Sair" |
| `src/ElementalBombs.Android` | `AndroidPlatform` | Arquivos do aplicativo | Capturas, opções de janela |

Os projetos web e Android incluem os arquivos do projeto de desktop, em vez de referenciar uma
biblioteca, porque cada um compila com um pacote diferente do MonoGame.

O toque segue a mesma ideia: `TouchStick` transforma um dedo em direção e não sabe nada de bombas,
`TouchLayout` diz onde fica cada botão, tanto para o desenho quanto para a entrada, e
`PlayerController` os coloca no mesmo `RunCommand` do teclado. O direcional não tem lugar fixo: o
centro é onde o polegar encosta, porque ninguém olha para o polegar enquanto corre.

## Coordenadas

| Espaço | Unidade | Usado por |
|---|---|---|
| Core | Células: (2, 3) tem centro em (2.5, 3.5) | Regras, inimigos, bot |
| Tela virtual | 1280x720 pixels | Cenas e arte |
| Janela | Pixels reais | Só o `Renderer`, com barras pretas se preciso |

`ArenaLayout` converte o primeiro no segundo. Exemplo: o centro da célula (2, 3) fica em
164 + 2,5 × 56 = 304 e 94 + 3,5 × 56 = 290.

## Aleatoriedade

Cada partida tem um `Random` com semente. Mesma semente e mesmos comandos, mesma partida: é isso que
torna repetível um teste com inimigos errantes, e que permite ao jogo rápido chamar uma arena por um
número.

## Saves

`JsonFileStore<T>` guarda `settings.json` e `campaign.json` na pasta de dados do aplicativo. Os
arquivos podem ser editados à mão ou vir de outra versão, então cada tipo tem um método `Sanitize`
que devolve os valores à faixa válida. Um arquivo quebrado vira um começo novo, nunca um travamento.
Se a pasta de dados do aplicativo não existir ou não aceitar gravação, `SaveFolder` tenta a pasta do
usuário e depois uma temporária, e nesse último caso o jogo mostra um aviso.
