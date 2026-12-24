Stages are data (`StageCatalog`): arena text, `RunRules`, stars to unlock (0,1,2,3,4,5,6,8,9,11,13,15). One new idea each: fire, enemies, ice, conduction, wind, oil, plasma, steam and armor, frost gust and embers, blizzard, thunderstorm, everything. Stars: exit, par time, par bombs, all from the same run (the best single run is kept). Total stars open stages.

Every stage has two scripts in `tests/ElementalBombs.Tests/StageSolutions.cs`; the test requires each to reach the exit in at least 2 of 24 seeds with the medium bot.

Quick play: `ArenaGenerator.Create(recipe, seed)` draws pillars on even cells plus random crates and special cells, and redraws until `CanBeFinished` (search with crates and ice blocks open) holds; start corner clear; enemies at least 7 steps away.

`PlayerBot` script, orders separated by `;`: `x,y`, `x,y element`, `hide`, `wait seconds`, `fight`, `exit`. Profiles weak, medium, strong differ in reaction time, chance of freezing after a drop and personal space. `BotSenses`: cells in danger (all possible mixes of the bombs present) and steps to the closest enemy. The bot thinks every 5 frames.

Clear rate over 200 runs, first solution, weak/medium/strong: FirstSpark 100/100/100, Infestation 71/98/97, ThinIce 100/100/100, LiveWire 100/100/100, Headwind 100/100/100, LongFuse 100/100/100, Meltdown 100/100/100, Fogbound 67/83/89, ColdSnap 51/76/60, Whiteout 97/99/100, StormCell 96/96/98, Laboratory 42/29/34. Quick play over 200 arenas: easy 70/95/94, normal 48/75/70, hard 17/51/42. Puzzle rates only show that the scripted way works; the bot never improvises steam or chains, so strong is not always above medium.
