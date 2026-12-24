using System.Collections.Generic;

namespace ElementalBombs.Audio.Music;

/// <summary>
/// The menu music: an original 16-bar loop composed for this game. Curious and a little sneaky,
/// like somebody mixing bottles in a laboratory after hours.
/// </summary>
/// <remarks>
/// Choices that keep it pleasant for hours:
/// <list type="bullet">
/// <item>Calm tempo (96 BPM) and an E minor progression (Em - C - G - D), with a darker
/// Am - Em - C - D contrast in the third section.</item>
/// <item>Melody only on the E minor pentatonic scale (E G A B D): no clashing notes.</item>
/// <item>Nothing above G5 (784 Hz): no piercing highs.</item>
/// <item>A walking bass with an off-beat answer; the contrast section drops the drum to give
/// the ear a break.</item>
/// </list>
/// </remarks>
public static class MenuTheme
{
    /// <summary>Highest MIDI note any instrument may use (G5).</summary>
    public const int HighestNote = 79;

    /// <summary>Pitch classes of the E minor pentatonic scale (D=2, E=4, G=7, A=9, B=11).</summary>
    public static readonly int[] MelodyScale = { 2, 4, 7, 9, 11 };

    private const int BeatsPerBar = 4;

    // Chords as (bass root, arpeggio notes); MIDI numbers.
    private static readonly (int Bass, int[] Arp) Em = (40, new[] { 55, 59, 64, 67 });
    private static readonly (int Bass, int[] Arp) C = (36, new[] { 55, 60, 64, 67 });
    private static readonly (int Bass, int[] Arp) G = (43, new[] { 55, 59, 62, 67 });
    private static readonly (int Bass, int[] Arp) D = (38, new[] { 57, 62, 66, 69 });
    private static readonly (int Bass, int[] Arp) Am = (45, new[] { 57, 60, 64, 69 });

    /// <summary>Builds the song.</summary>
    public static Song Create()
    {
        var chords = new[]
        {
            Em, C, G, D, // A
            Em, C, G, D, // A'
            Am, Em, C, D, // B: contrast, no kick drum
            Em, C, D, Em, // A''
        };

        // Melody per bar: (MIDI note or 0 for a rest, length in beats). Each bar sums to 4 beats.
        var melody = new (int Midi, float Beats)[][]
        {
            new[] { (64, 0.5f), (67, 0.5f), (71, 1f), (69, 0.5f), (67, 1.5f) },
            new[] { (0, 0.5f), (64, 0.5f), (67, 1f), (64, 2f) },
            new[] { (62, 0.5f), (67, 0.5f), (71, 1f), (74, 1f), (71, 1f) },
            new[] { (69, 3f), (0, 1f) },

            new[] { (64, 0.5f), (67, 0.5f), (71, 1f), (69, 0.5f), (67, 1.5f) },
            new[] { (0, 0.5f), (67, 0.5f), (71, 1f), (76, 2f) },
            new[] { (74, 1f), (71, 0.5f), (69, 0.5f), (67, 2f) },
            new[] { (69, 1f), (62, 2f), (0, 1f) },

            new[] { (69, 2f), (76, 2f) },
            new[] { (71, 1.5f), (67, 0.5f), (71, 2f) },
            new[] { (67, 1f), (69, 1f), (71, 1f), (76, 1f) },
            new[] { (74, 3f), (0, 1f) },

            new[] { (64, 0.5f), (67, 0.5f), (71, 1f), (69, 0.5f), (67, 1.5f) },
            new[] { (0, 1f), (64, 1f), (67, 1f), (71, 1f) },
            new[] { (69, 1f), (67, 0.5f), (62, 0.5f), (69, 2f) },
            new[] { (64, 3f), (0, 1f) },
        };

        var notes = new List<Note>();
        for (var bar = 0; bar < chords.Length; bar++)
        {
            var start = bar * BeatsPerBar;
            var chord = chords[bar];
            var isContrastSection = bar is >= 8 and < 12;

            AddBass(notes, chord.Bass, start);
            AddArpeggio(notes, chord.Arp, start);
            if (!isContrastSection)
            {
                notes.Add(new Note(Instrument.Kick, 0, start, 0.5f));
                notes.Add(new Note(Instrument.Kick, 0, start + 2f, 0.5f));
            }

            var beat = (float)start;
            foreach (var (midi, length) in melody[bar])
            {
                if (midi > 0)
                {
                    notes.Add(new Note(Instrument.Lead, midi, beat, length));
                }

                beat += length;
            }
        }

        return new Song(96f, chords.Length * BeatsPerBar, notes);
    }

    /// <summary>A walking bass: root, fifth, octave and an off-beat step back to the root.</summary>
    private static void AddBass(List<Note> notes, int root, int barStart)
    {
        notes.Add(new Note(Instrument.Bass, root, barStart, 0.9f));
        notes.Add(new Note(Instrument.Bass, root + 7, barStart + 1f, 0.9f));
        notes.Add(new Note(Instrument.Bass, root + 12, barStart + 2f, 0.9f));
        notes.Add(new Note(Instrument.Bass, root + 7, barStart + 3.5f, 0.4f));
    }

    /// <summary>Short broken chords after each beat, like drops falling into a flask.</summary>
    private static void AddArpeggio(List<Note> notes, int[] chord, int barStart)
    {
        var pattern = new[] { 1, 2, 3, 2 };
        for (var beat = 0; beat < pattern.Length; beat++)
        {
            notes.Add(new Note(Instrument.Arpeggio, chord[0], barStart + beat + 0.5f, 0.3f));
            notes.Add(new Note(Instrument.Arpeggio, chord[pattern[beat]], barStart + beat + 0.75f, 0.25f));
        }
    }
}
