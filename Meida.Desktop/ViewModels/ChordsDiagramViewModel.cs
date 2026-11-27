using System.Collections.ObjectModel;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Meida.Desktop.ViewModels;

public partial class FingerPosition : ObservableObject
{
    private const double MarkerSize = 18;
    
    [ObservableProperty] private int _fingerNumber;
    [ObservableProperty] private int _stringNumber;
    [ObservableProperty] private int _fretNumber;
    [ObservableProperty] private int? _fretBaseNumber;
    [ObservableProperty] private double _timelineX;
    [ObservableProperty] private double _tabY;

    
    public double XPosition => 111 - (StringNumber - 1) * 20;
    public double YPosition => 33 + (FretNumber - 1) * 25;


    public Thickness PositionMargin =>
        new(XPosition - MarkerSize / 2, YPosition - MarkerSize / 2, 0, 0);
}

public partial class ChordsDiagramViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BaseFretLabel))]
    private int _baseFret = 1;

    [ObservableProperty]
    private string _chordName = "C Major";

    [ObservableProperty] private bool _isSelected;
    public string BaseFretLabel => BaseFret > 1 ? $"{BaseFret}fr" : string.Empty;

    [ObservableProperty] private int[] _muted = [];
    public ObservableCollection<FingerPosition> Fingers { get; set; } = new();

    public IRelayCommand<ChordsDiagramViewModel>? SelectChordCommand { get; set; }

 
    [ObservableProperty] private bool _isCurrent;



}


 