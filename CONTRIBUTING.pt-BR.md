| 🇺🇸 [en](CONTRIBUTING.md) | 🇧🇷 [pt-BR](CONTRIBUTING.pt-BR.md) | 🤖 [ai](CONTRIBUTING.ai.md) |
|---|---|---|

# Como contribuir

Contribuições para o Elemental Bombs são bem-vindas. Este é um jogo didático: o código é feito para
ser lido tanto quanto jogado. Correções, equilíbrio, fases novas, traduções e código mais claro
contam igualmente.

## Issues

Para um bug, informe se possível: versão do jogo (no menu principal), sistema operacional, fase ou
número da arena, passos para reproduzir e o que você esperava. Para uma ideia, explique como ela muda
o jeito de jogar. Discuta mudanças grandes em uma issue antes.

## Pull requests

Mantenha o foco e explique o que mudou e por quê. Antes de abrir:

* Rode `dotnet build` e `dotnet test`. Avisos são erros.
* Jogue a mudança pelo menos uma vez: testes não mostram se algo é divertido.

## Regras do código

* Mantenha o `Core/` sem MonoGame.
* Comunique por eventos (`EventBus`), não por chamadas diretas entre sistemas.
* Documente todo membro público com `/// <summary>` e escreva todo `using` explicitamente.
* Escreva comentários em inglês e explique o porquê, não só o quê.
* Adicione ou atualize testes para mudanças no `Core/`. Uma fase nova precisa de duas soluções em
  `StageSolutions.cs`.
* Justifique mudanças de equilíbrio com a
  [simulação](docs/04-stages-and-balance/README.pt-BR.md#equilíbrio-por-simulação).

## Traduções

Os textos do jogo ficam em `scripts/generate-texts.cs`, com os cinco idiomas lado a lado. Adicione a
linha lá e rode `dotnet run scripts/generate-texts.cs`; nunca edite os JSON à mão. Use só caracteres
Latin-1 e textos curtos. Mudanças na documentação devem chegar a todos os formatos; se não puder
traduzir, mude a versão em inglês e avise.

## Recursos

A arte são formas simples e o áudio é sintetizado. Não adicione imagens, sons, músicas ou fontes que
você não possa compartilhar, nem personagens de outros jogos.

## Licença

Ao contribuir, você concorda que sua contribuição seja distribuída sob a [licença MIT](LICENSE).
