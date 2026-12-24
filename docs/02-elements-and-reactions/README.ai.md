`StageRun.Update` order: selection and bomb drop, player step, fuses and explosions, fire spread, steam aging, enemies, blast aging, lingering harm, touch, deep water, exit. Steps capped at 1/30 s.

Movement: `GridWalker` moves between cell centers; turning around does not wait for the center; `Slide` moves in a straight line to a target ignoring input. `Directions.Split` prefers the turning key of a diagonal.

Arena: `Floor` (Plain, Water, Ice, Puddle, Frost, Plate, Oil, Planks) and `Block` (None, Wall, Crate, IceBlock, Metal, Generator, Door, Flame) per cell. Fire: crate destroyed, ice block to puddle, Ice to Water, Frost to Puddle, Puddle to Plain, Oil burns 1.1 s. Ice: Water to Ice, Puddle to Frost, flame and burning oil put out. Electricity conducts through Water, Puddle, Plate, Metal, Generator (flood over neighbors); generators stay on and all of them open the doors. Air: crates slide up to 3 cells, sink in deep water as Planks; enemies slide 3 cells, drown in deep water; frozen ones slide until blocked and shatter.

Explosions: `BlastProfile` records in `BlastCatalog` (Shape, ExtraRange, FixedRange, Burns, Freezes, Shocks, Pushes, BreaksMetal, HurtsPlayer). `BlastPlanner.Plan` returns reached cells without side effects and is shared by the run, the preview and the bot; `BlastPlanner.FireSpread` predicts burning oil. Stage range 2 by default: fire, ice, electric 2; air 3; plasma 4 piercing; frost gust 5; steam flood 4; firestorm flood 3; blizzard square radius 2; thunderstorm radius 5 for enemies and generators plus the 3x3 around.

Chains: `Bomb.Trigger` sets a 0.14 s fuse and `BlastCatalog.Combine(bomb, trigger)`; only a different pure element mixes; the mix happens at the triggered bomb. Steam does not trigger bombs. Burning oil triggers bombs as fire. Fuse 2.4 s, blast lasts 0.4 s.

Fire spread: sparks reach neighbors after 0.08 s; oil lights oil and crates, crates light only oil.

Enemies (`EnemyCatalog`): Wanderer (random), Hunter (breadth-first search within 8 steps, 20% mistakes), Ember (charges on a clear line up to 7 cells, fireproof, dies to ice), Armored (chases from anywhere, hurt only while frozen or by plasma). Electricity stuns; it kills in puddles, when frozen, and as thunderstorm. Freeze 6 s, stun 3 s, shield after a lost life 2.5 s. Frozen, stunned or sliding enemies are harmless. Steam makes `IEnemyView.PlayerCell` null.
