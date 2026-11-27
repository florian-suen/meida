using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;
using Sortable.Avalonia;

namespace Meida.Desktop.ViewModels;

public partial class PlayerViewModel : ViewModelBase
{
    [NotifyPropertyChangedFor(nameof(ViewportOffset))] [ObservableProperty]
    private double _viewportOffsetX;

    public Vector ViewportOffset => new(ViewportOffsetX, 0);
    public double ViewportWidth => 4 * PixelsPerChord;
    public double MaxOffsetX => Math.Max(0, BoardWidth - ViewportWidth);

    [ObservableProperty] [NotifyPropertyChangedFor(nameof(PlayIconKind))]
    private bool _isPlaying;

    [ObservableProperty] private bool _isRepeating;

    [ObservableProperty] private double _playheadX = 15;

    [ObservableProperty] private double _boardWidth = 700;

    [ObservableProperty] private int _currentChordIndex = -1;

    public CancellationTokenSource? _cts;
    public ObservableCollection<FingerPosition> AllTabNotes { get; } = new();
    private const double PixelsPerChord = 175;
    private const double BeatDurationMs = 1000;
    private int _lastSoundedIndex = -1;

    [ObservableProperty] private ObservableCollection<ChordsDiagramViewModel> _selectedChordsOrder = new();

    [ObservableProperty] private string _selectedItem;
    
    public AvaloniaList<string> BackgroundMusic { get; } =
        ["G Major", "A Major", "B Major", "C Major"];

    public MaterialIconKind PlayIconKind =>
        IsPlaying ? MaterialIconKind.PauseCircle : MaterialIconKind.PlayCircle;

    public PlayerViewModel()
    {
        //if (selectedChordsOrder is not null && selectedChordsOrder.Count > 0) SelectedChordsOrder = selectedChordsOrder; else
        
        SelectedChordsOrder.CollectionChanged += OnChordsChanged;
    }

 
   

    private void OnChordsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        Console.Write("HI");

        if (IsPlaying)
        {
            _cts?.Cancel();
            IsPlaying = false;
        }
        RebuildTabBoard();
    }

    public void RebuildTabBoard()
    {
        AllTabNotes.Clear();


        var contentWidth = SelectedChordsOrder.Count * PixelsPerChord + 200;
        BoardWidth = Math.Max(700, contentWidth);

        const double stringSpacing = 25;
        const double topMargin = 13.5;

        for (var i = 0; i < SelectedChordsOrder.Count; i++)
        {
            var chord = SelectedChordsOrder[i];
            var noteX = i * PixelsPerChord + 100;
            
            foreach (var finger in chord.Fingers)
            {
                var y = topMargin + (finger.StringNumber - 1) * stringSpacing;

                finger.TimelineX = noteX;
                finger.TabY = y;
                finger.FretBaseNumber ??= finger.FretNumber + chord.BaseFret - 1;
                AllTabNotes.Add(finger);
            }
        }


        var maxPlayhead = Math.Max(15, BoardWidth - 15);
        if (PlayheadX > maxPlayhead) PlayheadX = maxPlayhead;


        if (ViewportOffsetX > MaxOffsetX) ViewportOffsetX = Math.Max(0, MaxOffsetX);

        OnPropertyChanged(nameof(MaxOffsetX));
    }

    private void UpdateViewportToPlayhead()
    {
        const double margin = 350;
        if (PlayheadX < ViewportOffsetX + margin)
            ViewportOffsetX = Math.Max(0, PlayheadX - margin);
        else if (PlayheadX > ViewportOffsetX + ViewportWidth - margin)
            ViewportOffsetX = Math.Min(MaxOffsetX, PlayheadX - ViewportWidth + margin);
    }


    private double LastChordEndX =>
        SelectedChordsOrder.Count > 0
            ? SelectedChordsOrder.Count * PixelsPerChord + 100
            : 700;

    private Task? _playTask;
    
    public IRelayCommand<ChordsDiagramViewModel>? SelectChordCommand { get; set; }


    private readonly object _syncLock = new();

    partial void OnCurrentChordIndexChanged(int oldValue, int newValue)
    {
        if (oldValue >= 0 && oldValue < SelectedChordsOrder.Count) SelectedChordsOrder[oldValue].IsCurrent = false;

        // 2. Highlight the new chord
        if (newValue >= 0 && newValue < SelectedChordsOrder.Count) SelectedChordsOrder[newValue].IsCurrent = true;
    }

    [RelayCommand]
    public async Task Play()
    {
       
        if (IsPlaying)
        {
            await StopLoopAsync();
            return;
        }

        if (SelectedChordsOrder.Count == 0) return;


        if (PlayheadX >= LastChordEndX)
        {
            PlayheadX = 15;
            CurrentChordIndex = -1;
            _lastSoundedIndex = -1;
            ViewportOffsetX = 0;
        }

        await StopLoopAsync();

        lock (_syncLock)
        {
            _cts = new CancellationTokenSource();
            IsPlaying = true;
            _playTask = PlayCoreAsync(_cts.Token);
        }
    }

    private async Task PlayCoreAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                if (PlayheadX >= LastChordEndX)
                {
                    if (!IsRepeating) break;


                    PlayheadX = 15;
                    CurrentChordIndex = -1;
                    _lastSoundedIndex = -1;
                    ViewportOffsetX = 0;


                    await Task.Delay(500, token);
                    continue;
                }

                var idx = ChordIndexAtX(PlayheadX);


                if (idx != _lastSoundedIndex && idx >= 0 && idx < SelectedChordsOrder.Count)
                {
                    CurrentChordIndex = idx;
                    PlayChordSound(SelectedChordsOrder[idx].ChordName);
                    _lastSoundedIndex = idx;
                 
                      
                }


                var nextBoundary = (idx + 1) * PixelsPerChord + 100;


                if (Math.Abs(PlayheadX - nextBoundary) < 0.1) nextBoundary += 1;

                var distanceToMove = nextBoundary - PlayheadX;

                if (distanceToMove <= 0)
                {
                    await Task.Delay(10, token);
                    continue;
                }

                await AnimatePlayhead(distanceToMove, token);


                if (token.IsCancellationRequested) break;
            }
        }
        catch (OperationCanceledException)
        {
            
        }
        finally
        {
            if (!token.IsCancellationRequested) IsPlaying = false;
        }
    }

    private async Task StopLoopAsync()
    {
        CancellationTokenSource? cts;
        Task? task;

        lock (_syncLock)
        {
            cts = _cts;
            task = _playTask;
            _cts = null;
            _playTask = null;
            IsPlaying = false;
        }

        cts?.Cancel();

        if (task is not null)
            try
            {
                await task;
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Playback error: {ex.Message}");
            }

        cts?.Dispose();
    }

    [RelayCommand]
    private void Seek(double x)
    {
        PlayheadX = Math.Clamp(x, 15, BoardWidth - 15);
        UpdateViewportToPlayhead();


        var uiIdx = (int)Math.Floor((PlayheadX - 100) / PixelsPerChord);
        CurrentChordIndex = uiIdx < 0 ? 0 : Math.Clamp(uiIdx, 0, SelectedChordsOrder.Count - 1);
    }

    private int ChordIndexAtX(double x)
    {
        if (SelectedChordsOrder.Count == 0) return -1;

        var idx = (int)Math.Floor((x - 100) / PixelsPerChord);


        if (idx < -1) return -1;
        if (idx >= SelectedChordsOrder.Count) return SelectedChordsOrder.Count - 1;

        return idx;
    }

    [RelayCommand]
    private void Pause()
    {
        _ = StopLoopAsync();
    }

    private async Task AnimatePlayhead(double distanceToMove, CancellationToken token)
    {
        if (distanceToMove <= 0) return;
        var durationMs = BeatDurationMs * (distanceToMove / PixelsPerChord);
        if (durationMs < 1) durationMs = 1;

        const int frames = 60;
        var step = distanceToMove / frames;
        var frameDelayMs = durationMs / frames;


        var delay = (int)Math.Max(1, frameDelayMs);

        for (var f = 0; f < frames; f++)
        {
            if (token.IsCancellationRequested) return;
            
            PlayheadX += step;
            UpdateViewportToPlayhead();

            await Task.Delay(delay, token);
        }


        var currentIdx = ChordIndexAtX(PlayheadX);
        var exactTarget = (currentIdx + 1) * PixelsPerChord + 100;


        if (Math.Abs(PlayheadX - exactTarget) < 1.0)
        {
            PlayheadX = exactTarget;
            UpdateViewportToPlayhead();
        }
    }

    private void PlayChordSound(string chordName)
    {
        Console.WriteLine(chordName);
    }
    
    [RelayCommand]
    private void UpdateChordOrder(SortableUpdateEventArgs e)
    {
        e.ApplyUpdateMutation();
        RebuildTabBoard();
    }


    [RelayCommand]
    private void PrevChord()
    {
        if (SelectedChordsOrder.Count == 0) return;

        if (CurrentChordIndex <= 0)
        {
            CurrentChordIndex = 0;
            PlayheadX = 15;
            _lastSoundedIndex = -1;
        }
        else
        {
            var targetIndex = CurrentChordIndex - 1;
            var targetX = targetIndex * PixelsPerChord + 100;

            CurrentChordIndex = targetIndex;
            PlayheadX = targetX;


            _lastSoundedIndex = targetIndex - 1;
        }

        UpdateViewportToPlayhead();
    }

    [RelayCommand]
    private void NextChord()
    {
        if (SelectedChordsOrder.Count == 0) return;


        var targetIndex = CurrentChordIndex < 0 ? 0 : Math.Min(CurrentChordIndex + 1, SelectedChordsOrder.Count - 1);


        var targetX = targetIndex * PixelsPerChord + 100;

        CurrentChordIndex = targetIndex;
        PlayheadX = targetX;


        _lastSoundedIndex = targetIndex - 1;

        UpdateViewportToPlayhead();
    }
}