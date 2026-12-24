| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 2. Elements and reactions

## The loop

MonoGame calls `Update` and `Draw` 60 times per second. Each `StageRun.Update` does the same things
in the same order:

1. Obey the player: element, bomb, step.
2. Burn the fuses and explode what is due.
3. Spread fire and age the steam.
4. Move the enemies.
5. Hurt whoever stands in danger.
6. Check touches, deep water and the exit.

The step is capped at 1/30 s: a hiccup of the computer slows the game down instead of breaking it.

## Moving on a grid

`GridWalker` always goes from the center of a cell to the center of a neighbor. That gives three
things for free: a short tap is exactly one cell, nobody gets stuck on corners, and the bot can speak
in cells. With two keys held, `Directions.Split` tries the one that turns first.

## Floor and block

Each cell has a **floor** and may have a **block** on it. Keeping them apart is what makes the
reactions small:

| Before | Fire | Ice | Electric | Air |
|---|---|---|---|---|
| Crate | Burns | | | Slides up to 3 cells |
| Ice block | Becomes a puddle | | | |
| Deep water | | Becomes ice (a bridge) | Conducts | |
| Ice bridge | Becomes water again | | | |
| Puddle | Dries | Becomes frost | Conducts | |
| Oil | Burns and spreads | Goes out, if burning | | |
| Flame | | Goes out | | |
| Generator | | | Turns on | |
| Metal block | | | Conducts | |

A crate pushed into deep water turns into planks, a bridge that never melts. Nobody wrote a rule for
"melt an ice block to make a puddle, then electrocute whoever stands in it": it follows from the
table.

## Explosions as data

An explosion is an entry in `BlastCatalog`:

```csharp
new(BlastKind.Plasma, BlastShape.Piercing, ExtraRange: 2, Burns: true, Shocks: true, BreaksMetal: true),
```

`StageRun` never asks "is it plasma?". It asks whether it burns, shocks or breaks metal.

| Shape | Reach |
|---|---|
| Cross | Four arms; the first block stops each one |
| Piercing | Four arms that only stop at walls, doors and generators |
| Flood | Open cells, step by step, around corners |
| Square | A square, walls or not |
| Lightning | The cells around, plus every enemy and generator within 5 cells |

`BlastPlanner` turns a shape into a list of cells **without changing anything**. Three clients share
it: the explosion itself, the marks on the floor and the bot. The preview cannot lie, because it is
the same code.

## Chains

An explosion that reaches a bomb does not explode it at once. `Bomb.Trigger` sets a short fuse
(0.14 s) and decides what it becomes:

* same element, or a combination: the bomb goes off as itself;
* another pure element: `BlastCatalog.Combine` gives the mix.

![Plasma: fire set off an electric bomb](../media/images/meltdown.png)

Worked example with fire at (1, 1) and electric at (2, 1), dropped 0.3 s later:

| Time | What happens |
|---|---|
| 0.00 s | Fire is dropped |
| 0.30 s | Electric is dropped |
| 2.40 s | Fire explodes and reaches the electric bomb |
| 2.54 s | The electric bomb explodes as plasma |

The order does not matter for the result, only for the place: the mix happens where the **second**
bomb is. Why not mix three elements? Because four elements already give six pairs to remember, and
triples would add more rules than ideas.

## Fire that travels

Burning oil sends a spark to each neighbor, which arrives 0.08 s later. Oil lights oil and crates; a
burning crate lights only oil. That last detail matters: if crates lit crates, one bomb would clear
any warehouse. Oil also sets off bombs, and mixes with them as fire does.

## Wind

Wind treats each arm from the far end to the near one, so whatever is farther makes room for the
rest. An enemy on its feet slides 3 cells. A frozen one slides until something stops it, and
**shatters** if that something is hard. In deep water, both are gone.

## Enemies

| Enemy | Moves | Weakness |
|---|---|---|
| Wanderer | At random, avoiding turning back | Anything that hurts |
| Hunter | By the shortest way, up to 8 steps from you; wrong 20% of the time | Anything that hurts |
| Ember | At random, until you are on a clear line; then charges | Ice kills it; fire does nothing |
| Armored | Toward you from anywhere, slowly | Only while frozen, or plasma |

The shortest way comes from breadth-first search (`ArenaPaths`). It searches backwards, from the goal,
so the answer tells directly which neighbor of the enemy is closer.

Frozen, stunned and pushed enemies do not hurt. Inside steam, `IEnemyView.PlayerCell` is `null`, and
every enemy goes back to wandering.

![The player hides from two armored enemies inside the steam](../media/images/fogbound.png)

## Fairness

* The cells in danger are marked before the explosion (it can be turned off).
* Losing a life gives 2.5 s of shield, and enemies ignore a shielded player.
* A frozen enemy trembles before it thaws.
* When the last bomb is gone, the game says how to restart.
