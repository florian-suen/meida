using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Meida.Desktop.ViewModels;

public class SongsMainViewModel : ViewModelBase
{
    public IRelayCommand? GoToPlayer { get; set; }

    public ObservableCollection<Song> Songs { get; set; }

   
    
    public SongsMainViewModel()
    {
        var library = new TuningLibrary(new[]
        {
            new Tuning { Name = "Standard", Notes = new[] { "E", "A", "D", "G", "B", "e" } },
            new Tuning { Name = "Eb Standard", Notes = new[] { "Eb", "Ab", "Db", "Gb", "Bb", "eb" } },
            new Tuning { Name = "D Standard", Notes = new[] { "D", "G", "C", "F", "A", "D" } },
            new Tuning { Name = "Drop D", Notes = new[] { "D", "A", "D", "G", "B", "e" } },
            new Tuning { Name = "Double Drop D", Notes = new[] { "D", "A", "D", "G", "B", "D" } },
            new Tuning { Name = "Drop C", Notes = new[] { "C", "G", "C", "F", "A", "D" } },
            new Tuning { Name = "Drop B", Notes = new[] { "B", "F#", "B", "E", "G#", "C#" } },
            new Tuning { Name = "Open D", Notes = new[] { "D", "A", "D", "F#", "A", "D" } },
            new Tuning { Name = "Open G", Notes = new[] { "D", "G", "D", "G", "B", "D" } },
            new Tuning { Name = "Open E", Notes = new[] { "E", "B", "E", "G#", "B", "e" } },
            new Tuning { Name = "Open A", Notes = new[] { "E", "A", "E", "A", "C#", "e" } },
            new Tuning { Name = "Open C", Notes = new[] { "C", "G", "C", "G", "C", "e" } },
            new Tuning { Name = "DADGAD", Notes = new[] { "D", "A", "D", "G", "A", "D" } },
            new Tuning { Name = "New Standard (NST)", Notes = new[] { "C", "G", "D", "A", "E", "G" } },
            new Tuning { Name = "All Fourths", Notes = new[] { "E", "A", "D", "G", "C", "F" } },
            new Tuning { Name = "DGCGCD", Notes = new[] { "D", "G", "C", "G", "C", "D" } }
        });


        var tabUri = new Uri("avares://Meida.Desktop/Assets/Songs/Tabs/WhenIComeAround.txt");
        string rawTab;
        using (var stream = AssetLoader.Open(tabUri))
        using (var reader = new StreamReader(stream))
        {
            rawTab = reader.ReadToEnd();
        }

         
        Songs =
        [
            new Song
            {
                Name = "When I Come Around",
                Album = "Dookie",
                Band = "Greenday",
                Source = LoadBitmap("avares://Meida.Desktop/Assets/Songs/dookie.jpg"),
                Tab = new TabData { Tuning = library.FindByName("Standard"), TabNotes = TabParser.Parse(rawTab, 4) }
             
            },
            new Song
            {
                Name = "Back In Black",
                Album = "Back In Black",
                Band = "AC/DC",
                Source = LoadBitmap("avares://Meida.Desktop/Assets/Songs/backinblack.jpg")
            },
            new Song
            {
                Name = "Nightrain",
                Album = "Appetite for Destruction",
                Band = "Guns N' Roses",
                Source = LoadBitmap("avares://Meida.Desktop/Assets/Songs/appetitefordestruction.jpg")
            },
            new Song
            {
                Name = "Come As You Are",
                Album = "Nevermind",
                Band = "Nirvana",
                Source = LoadBitmap("avares://Meida.Desktop/Assets/Songs/nevermind.jpg")
            },
            new Song
            {
                Name = "Owner of a Lonely Heart",
                Album = "90125",
                Band = "Yes",
                Source = LoadBitmap("avares://Meida.Desktop/Assets/Songs/90125.jpg")
            },
            new Song
            {
                Name = "The Boys Are Back in Town",
                Album = "Jailbreak",
                Band = "Thin Lizzy",
                Source = LoadBitmap("avares://Meida.Desktop/Assets/Songs/jailbreak.jpg")
            }
        ];
    }

    private static List<TabNote> BuildTab(Action<List<TabNote>> builder)
    {
        var tab = new List<TabNote>();
        builder(tab);
        return tab;
    }
    
    

    private Bitmap LoadBitmap(string uriString)
    {
        var uri = new Uri(uriString);
        using var stream = AssetLoader.Open(uri);
        return new Bitmap(stream);
    }
}

public class Song
{
    public string Name { get; set; } = string.Empty;
    public string Album { get; set; } = string.Empty;
    public string Band { get; set; } = string.Empty;
    
    public Bitmap? Source { get; set; }
    public TabData Tab { get; set; } = new();
}

public static class TabBuilder
{
    public static readonly (int, int)[] C = { (4, 3), (3, 2), (2, 0), (1, 1), (0, 0) };
    public static readonly (int, int)[] CSharp = { (4, 4), (3, 3), (2, 1), (1, 2), (0, 1) };
    public static readonly (int, int)[] D = { (3, 0), (2, 2), (1, 3), (0, 2) };
    public static readonly (int, int)[] DSharp = { (3, 1), (2, 3), (1, 4), (0, 3) };
    public static readonly (int, int)[] E = { (5, 0), (4, 2), (3, 2), (2, 1), (1, 0), (0, 0) };
    public static readonly (int, int)[] F = { (5, -1), (4, 3), (3, 3), (2, 2), (1, 1), (0, 1) };
    public static readonly (int, int)[] FSharp = { (5, 2), (4, 4), (3, 4), (2, 3), (1, 2), (0, 2) };
    public static readonly (int, int)[] G = { (5, 3), (4, 2), (3, 0), (2, 0), (1, 3), (0, 3) };
    public static readonly (int, int)[] GSharp = { (5, 4), (4, 6), (3, 6), (2, 5), (1, 4), (0, 4) };
    public static readonly (int, int)[] A = { (4, 0), (3, 2), (2, 2), (1, 2), (0, 0) };
    public static readonly (int, int)[] BFlat = { (4, 1), (3, 3), (2, 3), (1, 3), (0, 1) };
    public static readonly (int, int)[] B = { (4, 2), (3, 4), (2, 4), (1, 4), (0, 2) };
    public static readonly (int, int)[] Cm = { (4, 3), (3, 5), (2, 5), (1, 4), (0, 3) };
    public static readonly (int, int)[] CSharpm = { (4, 4), (3, 6), (2, 6), (1, 5), (0, 4) };
    public static readonly (int, int)[] Dm = { (3, 0), (2, 2), (1, 3), (0, 1) };
    public static readonly (int, int)[] DSharpm = { (3, 1), (2, 3), (1, 4), (0, 2) };
    public static readonly (int, int)[] Em = { (5, 0), (4, 2), (3, 2), (2, 0), (1, 0), (0, 0) };
    public static readonly (int, int)[] Fm = { (5, -1), (4, 3), (3, 3), (2, 1), (1, 1), (0, 1) };
    public static readonly (int, int)[] FSharpm = { (5, 2), (4, 4), (3, 4), (2, 2), (1, 2), (0, 2) };
    public static readonly (int, int)[] Gm = { (5, 3), (4, 5), (3, 5), (2, 3), (1, 3), (0, 3) };
    public static readonly (int, int)[] GSharpm = { (5, 4), (4, 6), (3, 6), (2, 4), (1, 4), (0, 4) };
    public static readonly (int, int)[] Am = { (4, 0), (3, 2), (2, 2), (1, 1), (0, 0) };
    public static readonly (int, int)[] BFlatm = { (4, 1), (3, 3), (2, 3), (1, 2), (0, 1) };
    public static readonly (int, int)[] Bm = { (4, 2), (3, 4), (2, 4), (1, 3), (0, 2) };

    public static void Chord(List<TabNote> tab, (int, int)[] voicing, double beat)
    {
        foreach (var (s, f) in voicing)
            if (f >= 0)
                tab.Add(new TabNote { StringIndex = s, Fret = f, Time = beat });
    }


    public static void Note(List<TabNote> tab, int str, int fret, double beat)
    {
        tab.Add(new TabNote { StringIndex = str, Fret = fret, Time = beat });
    }

    public static void Progression(List<TabNote> tab, double startBeat, params (int, int)[][] chords)
    {
        var currentBeat = startBeat;
        foreach (var chord in chords)
        {
            Chord(tab, chord, currentBeat);
            currentBeat += 4; // Automatically moves to the next measure (4/4 time)
        }
    }
}

public class TabData : ObservableObject
{
    public Tuning Tuning { get; init; }
    public List<TabNote> TabNotes { get; init; }

    public string Key { get; init; } = "E";
}

public class TabNote : ObservableObject
{
    public int StringIndex { get; init; }
    public int Fret { get; init; }
    public double Time { get; init; }


    public string FretDisplay => Fret < 0 ? "x" : Fret.ToString();
    public const double PixelsPerBeat = 60;
    public const double LeftPad = 30;
    public static readonly double[] StringY = { 20, 45, 70, 95, 120, 145 };

    public double TimelineX => LeftPad + Time * PixelsPerBeat;
    public double TabY => StringY[StringIndex] - 7;
     
}

public static class TabParser
{
    public static List<TabNote> Parse(string rawTab, int columnsPerBeat)
    {
        var allNotes = new List<TabNote>();


        var validLines = rawTab
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.TrimEnd())
            .Where(l => Regex.IsMatch(l, @"^[A-Ga-g#b]+\s*\|"))
            .ToList();

        Console.WriteLine(validLines.Count);


        for (var i = 0; i < validLines.Count; i += 6)
        {
            if (i + 6 > validLines.Count) break;

            var blockLines = validLines.Skip(i).Take(6).ToList();
            var repeatCount = 1;

            // --- HANDLE REPEATS ---
            // The "x8" or "x1 (Guitar 2...)" can be on ANY line, so we check all 6.
            for (var j = 0; j < 6; j++)
            {
                var match = Regex.Match(blockLines[j], @"\|\s*x(\d+)");
                if (match.Success)
                {
                    repeatCount = int.Parse(match.Groups[1].Value);
                    // Cut off the repeat text so it doesn't break the grid
                    blockLines[j] = blockLines[j].Substring(0, match.Index + 1);
                }
            }

            var blockNotes = new List<TabNote>();
            double blockLength = 0;

            // Clean up the lines and find the max length
            for (var stringIndex = 0; stringIndex < 6; stringIndex++)
            {
                var line = blockLines[stringIndex];
                var dataStart = line.IndexOf('|');
                if (dataStart < 0) continue;

                // Replace pipes with dashes to keep columns perfectly aligned
                var data = line.Substring(dataStart + 1).Replace('|', '-');
                blockLines[stringIndex] = data; // Save cleaned data

                // Calculate block length
                var len = data.Length / (double)columnsPerBeat;
                if (len > blockLength) blockLength = len;
            }

            // --- EXTRACT NOTES ---
            for (var stringIndex = 0; stringIndex < 6; stringIndex++)
            {
                var data = blockLines[stringIndex];

                // Find Fret Numbers (including multi-digit ones like 12)
                foreach (Match m in Regex.Matches(data, @"\d+"))
                    blockNotes.Add(new TabNote
                    {
                        StringIndex = stringIndex,
                        Fret = int.Parse(m.Value),
                        Time = (double)m.Index / columnsPerBeat
                    });

                // Find Muted Notes ('x' or 'X')
                foreach (Match m in Regex.Matches(data, @"[xX]"))
                    blockNotes.Add(new TabNote
                    {
                        StringIndex = stringIndex,
                        Fret = -1,
                        Time = (double)m.Index / columnsPerBeat
                    });
            }

            // --- ADD TO MAIN LIST ---
            for (var r = 0; r < repeatCount; r++)
            {
                var timeOffset = r * (blockLength + 1.0); // +1 beat pause between repeats
                foreach (var note in blockNotes)
                    allNotes.Add(new TabNote
                    {
                        StringIndex = note.StringIndex,
                        Fret = note.Fret,
                        Time = note.Time + timeOffset
                    });
            }
        }

        return allNotes.OrderBy(n => n.Time).ToList();
    }
}

public class Tuning
{
    public string Name { get; init; } = "";
    public string[] Notes { get; init; } = Array.Empty<string>();
}

public class TuningLibrary
{
    private readonly Dictionary<string, Tuning> _byNotes =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, Tuning> _byName =
        new(StringComparer.OrdinalIgnoreCase);

    public TuningLibrary(IEnumerable<Tuning> tunings)
    {
        foreach (var t in tunings)
        {
            _byNotes[MakeNotesKey(t.Notes)] = t;
            _byName[t.Name] = t; // later duplicates overwrite — see note below
        }
    }

    private static string MakeNotesKey(IEnumerable<string> notes)
    {
        return string.Join(",", notes.Select(n => n.Trim().ToUpperInvariant()));
    }

    public Tuning? FindByNotes(params string[] notes)
    {
        return _byNotes.TryGetValue(MakeNotesKey(notes), out var t) ? t : null;
    }

    public Tuning? FindByName(string name)
    {
        return _byName.TryGetValue(name.Trim(), out var t) ? t : null;
    }
}

 



 


