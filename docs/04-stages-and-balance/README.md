| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 4. Stages and balance

![Campaign screen](../media/images/campaign.png)

## One idea per stage

A stage is text plus a `RunRules`. Each one adds a single idea, and the briefing explains **what** an
element does, never **where** to use it: finding the place is the puzzle.

![Briefing of a stage](../media/images/stage-intro.png)

## Two solutions

If a puzzle has only one answer, the player is guessing what the author thought. Every stage here has
at least two, and `StageSolutions.cs` in the tests keeps both as scripts. Thin Ice, for example:

| Way | Bombs |
|---|---|
| Freeze the lake, then put out the flame | Ice, ice |
| Melt the ice block, then freeze the canal | Fire, ice |

The tests replay them. If a change in the rules closes a way, the build says which stage broke.

## Stars

| Star | For |
|---|---|
| 1 | Reaching the exit |
| 2 | Doing it within the par time |
| 3 | Doing it within the par of bombs |

Stars do not add up between runs: the campaign keeps the best single run. Stages
open with the **total** of stars, so somebody stuck can go back and polish another stage.

![Result screen](../media/images/result.png)

## Quick play

`ArenaGenerator` draws walls on every second cell, then crates and special cells by chance. Chance can
close the way, so the arena is checked with a search that treats crates and ice blocks as open. If it
fails, another one is drawn. Repairing an arena would take more code and give stranger results.

The start corner is always clear and enemies start at least 7 steps away. The arena number is the
seed: the same number, enemies and crates give the same arena.

![Quick play](../media/images/quick-play.png)

## The bot

`PlayerBot` follows a short script:

| Order | Meaning |
|---|---|
| `3,2` | Go to the cell |
| `3,2 fire` | Go there and drop a bomb |
| `hide` | Find shelter and wait until everything has exploded |
| `wait 1.5` | Wait, staying safe |
| `fight` | Attack until no enemy is left |
| `exit` | Walk to the exit, opening the way |

`BotSenses` answers its two questions: which cells may hurt soon, and how far the closest enemy is.
Three profiles play: *weak* reacts late and sometimes freezes after dropping a bomb, *medium* rarely
does, and *strong* never does.

## Balance by simulation

`BalanceSimulator` plays without graphics, as fast as the processor allows. Fraction of 200 runs that
reached the exit with the first recorded solution:

| Stage | Idea | Weak | Medium | Strong |
|---|---|---|---|---|
| 1. First Spark | Fire burns crates | 100% | 100% | 100% |
| 2. Infestation | The first enemies | 71% | 98% | 97% |
| 3. Thin Ice | Bridges and flames | 100% | 100% | 100% |
| 4. Live Wire | Conductors and generators | 100% | 100% | 100% |
| 5. Headwind | Pushing crates into water | 100% | 100% | 100% |
| 6. Long Fuse | Oil carries fire | 100% | 100% | 100% |
| 7. Meltdown | Plasma | 100% | 100% | 100% |
| 8. Fogbound | Steam and armor | 67% | 83% | 89% |
| 9. Cold Snap | Frost gust and embers | 51% | 76% | 60% |
| 10. Whiteout | Blizzard | 97% | 99% | 100% |
| 11. Storm Cell | Thunderstorm | 96% | 96% | 98% |
| 12. Laboratory | Everything | 42% | 29% | 34% |

Quick play, 200 different arenas:

| Enemies | Weak | Medium | Strong |
|---|---|---|---|
| Easy | 70% | 95% | 94% |
| Normal | 48% | 75% | 70% |
| Hard | 17% | 51% | 42% |

How to read them:

* The first stage must be easy even for the weak bot. It is.
* Puzzle stages are near 100% because the script already knows the answer. The number shows that the
  way works, **not** that the puzzle is easy.
* Where fighting decides (stages 2, 8, 9 and 12), the numbers do measure danger.
* The bot is no expert. It attacks one enemy at a time and never uses steam or chains by itself, so
  *strong* is not always above *medium*. A person should do better, and only a playtest can tell how
  much.
