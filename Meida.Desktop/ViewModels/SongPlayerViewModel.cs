using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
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
    private double _currentBeat;
    private CancellationTokenSource? _cts;
    private Task? _playTask;
    private readonly object _syncLock = new();


    private bool _isScrubbing;

    public bool IsScrubbing
    {
        get => _isScrubbing;
        set
        {
            _isScrubbing = value;
            if (!value && IsPlaying)
            {
                double leftPad = Song?.Tab?.LeftPad ?? 0;
                _currentBeat = Math.Max(0, (PlayheadX - leftPad) / 60.0);
            }
        }
    }
    

    public double MaxPlayheadX => Song?.Tab?.TabNotes?.Count > 0
        ? BoardWidth
        : 700;

    partial void OnPlayheadXChanged(double value)
    {
     
        
        UpdateViewportToPlayhead();
    }


    [ObservableProperty] [NotifyPropertyChangedFor(nameof(ViewportOffset))]
    private double _viewportOffsetX;

    public Vector ViewportOffset => new(ViewportOffsetX, 0);


    public double ViewportWidth => 700;

    public double MaxOffsetX => Math.Max(0, BoardWidth - ViewportWidth);


    [ObservableProperty] [NotifyPropertyChangedFor(nameof(PlayIconKind))]
    private bool _isPlaying;

    [ObservableProperty] private bool _isRepeating;


    [NotifyPropertyChangedFor(nameof(CurrentTimeDisplay))]
    [NotifyPropertyChangedFor(nameof(CurrentTimeSeconds))]
    [ObservableProperty]
    private double _playheadX = 20;


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Tunings))]
    [NotifyPropertyChangedFor(nameof(BoardWidth))]
    [NotifyPropertyChangedFor(nameof(MaxOffsetX))]
    [NotifyPropertyChangedFor(nameof(TotalTimeDisplay))]
    [NotifyPropertyChangedFor(nameof(TotalTimeSeconds))]
    private Song _song;


    partial void OnSongChanged(Song? value)
    {
        PlayheadX = 20;
        ViewportOffsetX = 0;
        _ = StopLoopAsync();
    }

    public double BoardWidth => Math.Max(
        ViewportWidth,
        Song?.Tab?.TabNotes?.Count > 0
            ? Song.Tab.LeftPad + Song.Tab.TabNotes[^1].TimelineX + ViewportWidth / 2.0
            : ViewportWidth
    );

    public MaterialIconKind PlayIconKind => IsPlaying ? MaterialIconKind.Pause : MaterialIconKind.Play;

    public static readonly int[] Tops = [137, 111, 87, 61, 36, 10];

    public TuningRender[] Tunings =>
        Song?.Tab?.Tuning?.Notes?.Select((t, i) => new TuningRender { Top = Tops[i], Note = t }).ToArray()
        ?? Array.Empty<TuningRender>();

    public IRelayCommand GoToMainSongs { get; set; }


    [RelayCommand]
    private async Task Play()
    {
        if (Song?.Tab?.TabNotes == null || Song.Tab.TabNotes.Count == 0)
            return;

        if (IsPlaying)
        {
            await StopLoopAsync();
            return;
        }


        double leftPad = Song.Tab.LeftPad;
        var maxX = leftPad + Song.Tab.TabNotes[^1].TimelineX;

        if (PlayheadX >= maxX)
        {
            PlayheadX = 15;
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
            var pixelsPerBeat = 60.0;
            var beatsPerSecond = 2.0;

            double leftPad = Song.Tab.LeftPad;


            _currentBeat = Math.Max(0, PlayheadX / pixelsPerBeat);

            while (!token.IsCancellationRequested)
            {
                var maxX = leftPad + MaxPlayheadX;

               
                if (PlayheadX >= maxX)
                {
                    if (!IsRepeating) break;

                    PlayheadX = 15;
                    _currentBeat = 0;
                    ViewportOffsetX = 0;
                    await Task.Delay(500, token);
                    continue;
                }

                var stepSeconds = 0.016;
                //_currentBeat += beatsPerSecond * stepSeconds;
                //PlayheadX = _currentBeat * pixelsPerBeat;


                if (!_isScrubbing)
                {
                    _currentBeat += beatsPerSecond * stepSeconds;
                    PlayheadX = leftPad + _currentBeat * 60.0;
                    UpdateViewportToPlayhead();
                }

                await Task.Delay((int)(stepSeconds * 1000), token);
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


    private void UpdateViewportToPlayhead()
    {
        var centerX = ViewportWidth / 2.0;
        var maxPlayheadX = MaxPlayheadX;

        if (PlayheadX < centerX)
            ViewportOffsetX = 0;
        else if (PlayheadX > maxPlayheadX - centerX)
            ViewportOffsetX = MaxOffsetX;
        else
            ViewportOffsetX = PlayheadX - centerX;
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
    private void Prev()
    {
        _ = StopLoopAsync();
        PlayheadX = PlayheadX - 100 < 15 ? 15 : PlayheadX - 100; 
    }

    [RelayCommand]
    private void Next()
    {
        _ = StopLoopAsync();
        PlayheadX = PlayheadX + 100 > MaxPlayheadX ? MaxPlayheadX : PlayheadX + 100;
    }

    public string CurrentTimeDisplay => FormatTime(CurrentTimeSeconds);
    public string TotalTimeDisplay => FormatTime(TotalTimeSeconds);

    public double CurrentTimeSeconds
    {
        get
        {
            if (Song?.Tab?.TabNotes == null || Song.Tab.TabNotes.Count == 0)
                return 0;

            double leftPad = Song.Tab.LeftPad;
            var pixelsPerBeat = 60.0;
            var beatsPerSecond = 2.0;


            var beats = (PlayheadX - leftPad) / pixelsPerBeat;
            var current = Math.Max(0, beats / beatsPerSecond);

            if (current > TotalTimeSeconds) return TotalTimeSeconds;
            return current;
        }
    }

    public double TotalTimeSeconds
    {
        get
        {
            if (Song?.Tab?.TabNotes == null || Song.Tab.TabNotes.Count == 0)
                return 0;

            double leftPad = Song.Tab.LeftPad;
            var pixelsPerBeat = 60.0;
            var beatsPerSecond = 2.0;

            var lastNoteX = Song.Tab.TabNotes[^1].TimelineX;
            var beats = lastNoteX / pixelsPerBeat;
            return beats / beatsPerSecond;
        }
    }

    private string FormatTime(double totalSeconds)
    {
        if (totalSeconds <= 0) return "0:00";

        var minutes = (int)(totalSeconds / 60);
        var seconds = (int)(totalSeconds % 60);
        return $"{minutes}:{seconds:D2}";
    }

 
    
 
     
    
    
    
}