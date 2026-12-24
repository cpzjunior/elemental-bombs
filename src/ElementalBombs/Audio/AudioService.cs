using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using ElementalBombs.Settings;

namespace ElementalBombs.Audio;

/// <summary>Every sound effect of the game.</summary>
public enum SoundCue
{
    /// <summary>A bomb is dropped.</summary>
    Drop,

    /// <summary>No bomb available.</summary>
    Denied,

    /// <summary>Another element was selected.</summary>
    Select,

    /// <summary>Fire explodes.</summary>
    Fire,

    /// <summary>Ice explodes.</summary>
    Ice,

    /// <summary>Electricity explodes.</summary>
    Electric,

    /// <summary>Air explodes.</summary>
    Air,

    /// <summary>A combination explodes.</summary>
    Combination,

    /// <summary>A generator starts.</summary>
    Generator,

    /// <summary>Doors or the exit open.</summary>
    Open,

    /// <summary>A crate falls into the water.</summary>
    Splash,

    /// <summary>An enemy is frozen or stunned.</summary>
    Held,

    /// <summary>An enemy is gone.</summary>
    Defeated,

    /// <summary>The player loses a life.</summary>
    Hurt,

    /// <summary>The stage is cleared.</summary>
    Cleared,

    /// <summary>No lives left.</summary>
    Lost,

    /// <summary>A star appears on the result screen.</summary>
    Star,

    /// <summary>Menu selection moved or value changed.</summary>
    MenuMove,

    /// <summary>Menu item activated.</summary>
    MenuConfirm,

    /// <summary>Going back, or a disabled item.</summary>
    MenuBack,
}

/// <summary>
/// Plays the synthesized sound effects. Master volume goes to MonoGame's global
/// <c>SoundEffect.MasterVolume</c> (shared with the music); the effects volume is applied per sound.
/// </summary>
public sealed class AudioService : IDisposable
{
    private readonly Dictionary<SoundCue, SoundEffect> _effects = new();
    private float _sfxVolume = 1f;

    /// <summary>Synthesizes every effect. On machines without audio, the service stays silent.</summary>
    public AudioService()
    {
        try
        {
            Add(SoundCue.Drop, ToneGenerator.Generate(240f, 150f, 0.09f, Waveform.Triangle, 0.45f));
            Add(SoundCue.Denied, ToneGenerator.Generate(180f, 160f, 0.08f, Waveform.Square, 0.14f));
            Add(SoundCue.Select, ToneGenerator.Generate(480f, 640f, 0.05f, Waveform.Triangle, 0.3f));
            Add(SoundCue.Fire, ToneGenerator.Generate(170f, 45f, 0.38f, Waveform.Noise, 0.42f));
            Add(SoundCue.Ice, ToneGenerator.Generate(1300f, 700f, 0.3f, Waveform.Triangle, 0.32f));
            Add(SoundCue.Electric, ToneGenerator.Generate(620f, 90f, 0.26f, Waveform.Square, 0.17f));
            Add(SoundCue.Air, ToneGenerator.Generate(900f, 260f, 0.34f, Waveform.Noise, 0.24f));
            Add(SoundCue.Combination, ToneGenerator.Generate(110f, 440f, 0.5f, Waveform.Triangle, 0.5f));
            Add(SoundCue.Generator, ToneGenerator.Generate(130f, 520f, 0.35f, Waveform.Square, 0.15f));
            Add(SoundCue.Open, ToneGenerator.Generate(392f, 784f, 0.4f, Waveform.Triangle, 0.42f));
            Add(SoundCue.Splash, ToneGenerator.Generate(420f, 120f, 0.28f, Waveform.Noise, 0.3f));
            Add(SoundCue.Held, ToneGenerator.Generate(880f, 980f, 0.1f, Waveform.Triangle, 0.25f));
            Add(SoundCue.Defeated, ToneGenerator.Generate(330f, 990f, 0.18f, Waveform.Square, 0.16f));
            Add(SoundCue.Hurt, ToneGenerator.Generate(420f, 140f, 0.45f, Waveform.Square, 0.2f));
            Add(SoundCue.Cleared, ToneGenerator.Generate(523f, 1568f, 0.7f, Waveform.Triangle, 0.4f));
            Add(SoundCue.Lost, ToneGenerator.Generate(330f, 110f, 0.8f, Waveform.Triangle, 0.45f));
            Add(SoundCue.Star, ToneGenerator.Generate(988f, 1480f, 0.14f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuMove, ToneGenerator.Generate(520f, 520f, 0.03f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuConfirm, ToneGenerator.Generate(660f, 990f, 0.09f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuBack, ToneGenerator.Generate(440f, 300f, 0.08f, Waveform.Triangle, 0.35f));
        }
        catch (Exception)
        {
            // No audio device (e.g. OpenAL missing): run silently instead of crashing.
            Dispose();
        }
    }

    /// <summary>Applies the volumes chosen in the options.</summary>
    /// <param name="settings">Current settings.</param>
    public void ApplySettings(GameSettings settings)
    {
        if (_effects.Count == 0)
        {
            return;
        }

        SoundEffect.MasterVolume = settings.MasterVolume / (float)GameSettings.MaxVolume;
        _sfxVolume = settings.SfxVolume / (float)GameSettings.MaxVolume;
    }

    /// <summary>Plays an effect.</summary>
    /// <param name="cue">Which effect.</param>
    /// <param name="pitch">-1 (one octave down) to 1 (one octave up).</param>
    /// <param name="pan">-1 (left speaker) to 1 (right speaker).</param>
    public void Play(SoundCue cue, float pitch = 0f, float pan = 0f)
    {
        if (_sfxVolume <= 0f || !_effects.TryGetValue(cue, out var effect))
        {
            return;
        }

        effect.Play(_sfxVolume, Math.Clamp(pitch, -1f, 1f), Math.Clamp(pan, -1f, 1f));
    }

    /// <summary>Releases the sound buffers.</summary>
    public void Dispose()
    {
        foreach (var effect in _effects.Values)
        {
            effect.Dispose();
        }

        _effects.Clear();
    }

    /// <summary>Wraps PCM bytes into a MonoGame sound.</summary>
    private void Add(SoundCue cue, byte[] pcm) =>
        _effects[cue] = new SoundEffect(pcm, ToneGenerator.SampleRate, AudioChannels.Mono);
}
