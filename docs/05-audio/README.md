| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 5. Audio

There are no sound files. Every effect and the menu music are computed when the game starts.

## Effects

An effect is a wave that slides from one pitch to another while it fades:

```csharp
Add(SoundCue.Ice, ToneGenerator.Generate(1300f, 700f, 0.3f, Waveform.Triangle, 0.32f));
```

From 1300 Hz down to 700 Hz, in 0.3 s, with a soft wave, at 32% of the volume. At 44,100 samples per
second, that is 13,230 numbers.

| Wave | Sounds like | Used for |
|---|---|---|
| Triangle | A flute | Ice, menus, good news |
| Square | An old console | Electricity, damage |
| Noise | Rumble when low, hiss when high | Fire, wind, water |

Noise is a random level that changes twice per cycle, so its pitch still means something. The random
numbers have a fixed seed: the sound is the same every time the game starts.

Two details matter to the ear. Each sound takes 4 ms to rise, because a sudden start clicks. And each
link of a chain reaction plays a little higher, so the player hears how long the chain is.

## Music

`MenuTheme` is a score written as data: 16 bars at 96 beats per minute, or 64 × 60 / 96 = 40 seconds
per loop. What keeps it pleasant after an hour:

* the melody only uses the E minor pentatonic scale (E G A B D), where no two notes clash;
* nothing goes above G5 (784 Hz);
* the third section drops the drum, to give the ear a break;
* `SongRenderer` applies a low-pass filter, which removes the harsh part of the waves.

The tests check the scale, the highest note, the length of the loop and the peak volume. Whether it
is good music, only a person can say.

## Playback

`AudioService` plays effects and `MusicService` loops the song, fading it out during a run. On a
machine without audio, both stay silent and the game goes on.
