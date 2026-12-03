using System;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;

namespace Meida.Desktop.ViewModels;

public class TuningRender
{
    public int Top { get; set; }
    public string Note { get; set; } = "";
}

public partial class SongPlayerViewModel : ViewModelBase
{
    public string BoardWidth { get; set; } = "25000";
    public string ViewportOffset { get; set; } = "60";
    public string PlayheadX { get; set; } = "15";

    public static readonly int[] Tops = [137, 111, 87, 61, 36, 10];


    public TuningRender[] Tunings =>
        Song.Tab.Tuning.Notes.Select((t, i) => new TuningRender { Top = Tops[i], Note = t }).ToArray();

    public MaterialIconKind PlayIconKind => true ? MaterialIconKind.Play : MaterialIconKind.Pause;

    public IRelayCommand GoToMainSongs { get; set; }

    [ObservableProperty] private bool _isRepeating;

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(Tunings))]
    private Song _song;
    
    [RelayCommand]
    private void Play()
    {
    }

    [RelayCommand]
    private void Next()
    {
        foreach (var t in _song.Tab.TabNotes)
            Console.WriteLine($"{t.FretDisplay} {t.TimelineX}");
    }

    [RelayCommand]
    private void Prev()
    {
    }
}

 