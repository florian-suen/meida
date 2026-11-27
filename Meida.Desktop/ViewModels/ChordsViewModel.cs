using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using Avalonia.Data.Converters;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Meida.Desktop.ViewModels;

public partial class ChordsViewModel : ViewModelBase
{
    
    
    [ObservableProperty] private double _topPanelProportion = 0.15;

    public ChordsViewModel(PlayerViewModel playerVm)
    {
        MajChords =
        [
            new ChordsDiagramViewModel
            {
                Muted = [6],
                ChordName = "C Chord",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 1, StringNumber = 2, FretNumber = 1 },
                    new FingerPosition { FingerNumber = 2, StringNumber = 4, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 5, FretNumber = 3 }
                ]


            },
            new ChordsDiagramViewModel
            {
                ChordName = "G Chord",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 2, StringNumber = 6, FretNumber = 3 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 5, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 1, FretNumber = 3 }
                ]
            },
            new ChordsDiagramViewModel
            {
                Muted = [5, 6],
                ChordName = "D Chord",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 1, StringNumber = 3, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 2, StringNumber = 1, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 2, FretNumber = 3 }
                ]
            },
            new ChordsDiagramViewModel
            {
                Muted = [6],
                ChordName = "A Chord",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 1, StringNumber = 4, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 2, StringNumber = 3, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 2, FretNumber = 2 }
                ]
            },
            new ChordsDiagramViewModel
            {
                ChordName = "E Chord",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 2, StringNumber = 5, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 4, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 3, FretNumber = 1 }
                ]
            },
            new ChordsDiagramViewModel
            {
                ChordName = "F Chord",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 1, StringNumber = 6, FretNumber = 1 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 5, FretNumber = 3 },
                    new FingerPosition { FingerNumber = 4, StringNumber = 4, FretNumber = 3 },
                    new FingerPosition { FingerNumber = 2, StringNumber = 3, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 2, FretNumber = 1 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 1, FretNumber = 1 }
                ]
            },
            new ChordsDiagramViewModel
            {
                Muted = [6],
                ChordName = "B Chord",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 1, StringNumber = 1, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 5, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 2, StringNumber = 2, FretNumber = 4 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 3, FretNumber = 4 },
                    new FingerPosition { FingerNumber = 4, StringNumber = 4, FretNumber = 4 }
                ]
            }
        ];
        MinChords =
        [
            new ChordsDiagramViewModel
            {
                Muted = [6],
                ChordName = "A Minor",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 2, StringNumber = 4, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 3, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 2, FretNumber = 1 }
                ]
            },
            new ChordsDiagramViewModel
            {
                Muted = [6],
                BaseFret = 3,
                ChordName = "C Minor",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 1, StringNumber = 5, FretNumber = 1 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 4, FretNumber = 3 },
                    new FingerPosition { FingerNumber = 4, StringNumber = 3, FretNumber = 3 },
                    new FingerPosition { FingerNumber = 2, StringNumber = 2, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 1, FretNumber = 1 }
                ]
            },
            new ChordsDiagramViewModel
            {
                BaseFret = 3,
                ChordName = "G Minor",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 1, StringNumber = 6, FretNumber = 1 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 5, FretNumber = 3 },
                    new FingerPosition { FingerNumber = 4, StringNumber = 4, FretNumber = 3 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 3, FretNumber = 1 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 2, FretNumber = 1 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 1, FretNumber = 1 }
                ]
            },
            new ChordsDiagramViewModel
            {
                Muted = [5, 6],
                ChordName = "D Minor",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 2, StringNumber = 3, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 2, FretNumber = 3 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 1, FretNumber = 1 }
                ]
            },

            new ChordsDiagramViewModel
            {
                ChordName = "E Minor",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 2, StringNumber = 5, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 4, FretNumber = 2 }
                ]
            },
            new ChordsDiagramViewModel
            {
                ChordName = "F Minor",
                Fingers =
                [
                    new FingerPosition { FingerNumber = 1, StringNumber = 6, FretNumber = 1 },
                    new FingerPosition { FingerNumber = 3, StringNumber = 5, FretNumber = 3 },
                    new FingerPosition { FingerNumber = 4, StringNumber = 4, FretNumber = 3 },
                    new FingerPosition { FingerNumber = 2, StringNumber = 3, FretNumber = 2 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 2, FretNumber = 1 },
                    new FingerPosition { FingerNumber = 1, StringNumber = 1, FretNumber = 1 }
                ]
            }
        ];

        foreach (var chord in MajChords) chord.SelectChordCommand = SelectChordCommand;
        foreach (var chord in MinChords) chord.SelectChordCommand = SelectChordCommand;

        PlayerVM = playerVm;
        PlayerVM.SelectChordCommand = SelectChordCommand;
        PlayerVM.SelectedChordsOrder = SelectedChordsOrder;

        SelectedChordsOrder.CollectionChanged += OnChordsChanged;
    }

    private void OnChordsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        Console.Write("HI");

        if (PlayerVM.IsPlaying)
        {
            PlayerVM._cts?.Cancel();
            PlayerVM.IsPlaying = false;
        }

        PlayerVM.RebuildTabBoard();
    }


    [ObservableProperty] private bool _isPlayerSelected;

    partial void OnIsPlayerSelectedChanged(bool value)
    {
        if (!value && PlayerVM.IsPlaying)
            _ = PlayerVM.Play();
    }

    
    
    
    public ObservableCollection<ChordsDiagramViewModel> MajChords { get; set; }
    public ObservableCollection<ChordsDiagramViewModel> MinChords { get; set; }
    public PlayerViewModel PlayerVM { get; }
    private ObservableCollection<ChordsDiagramViewModel> SelectedChordsOrder { get; } = new();
    
    [RelayCommand]
    private void SelectChord(ChordsDiagramViewModel chord)
    {
        if (chord.IsSelected)
            SelectedChordsOrder.Remove(chord);
        else
            SelectedChordsOrder.Add(chord);
        chord.IsSelected = !chord.IsSelected;
    }
}

public class StringNumberToXConverter : IValueConverter
{
    public double StringSpacing { get; set; } = 20;
    public double LeftMargin { get; set; } = 6;
    public bool String1OnRight { get; set; } = true;

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var stringNumber = (int)value!;

        var offset = String1OnRight ? 6 - stringNumber : stringNumber - 1;
        return LeftMargin + offset * StringSpacing;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
