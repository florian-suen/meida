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
    private CancellationTokenSource? _cts;
    private Task? _playTask;
    private readonly object _syncLock = new();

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

    [ObservableProperty] private double _playheadX = 15;


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Tunings))]
    [NotifyPropertyChangedFor(nameof(BoardWidth))]
    [NotifyPropertyChangedFor(nameof(MaxOffsetX))]
    private Song _song;


    partial void OnSongChanged(Song? value)
    {
        PlayheadX = 15;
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
        var maxBeat = Song.Tab.TabNotes[^1].Time;
        var maxX = leftPad + maxBeat * 60.0;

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


            var currentBeat = Math.Max(0, PlayheadX / pixelsPerBeat);

            while (!token.IsCancellationRequested)
            {
                var maxBeat = Song.Tab.TabNotes[^1].Time;
                var maxX = leftPad + maxBeat * pixelsPerBeat;

                Console.WriteLine($"{PlayheadX} - {maxX}");
                if (PlayheadX >= maxX)
                {
                    if (!IsRepeating) break;

                    PlayheadX = 15;
                    currentBeat = 0;
                    ViewportOffsetX = 0;
                    await Task.Delay(500, token);
                    continue;
                }

                var stepSeconds = 0.016;
                currentBeat += beatsPerSecond * stepSeconds;
                PlayheadX = currentBeat * pixelsPerBeat;


                UpdateViewportToPlayhead();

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
        PlayheadX = 15;
        ViewportOffsetX = 0;
    }

    [RelayCommand]
    private void Next()
    {
        Console.WriteLine(BoardWidth);
        Console.WriteLine(ViewportOffsetX);
        Console.WriteLine(ViewportWidth);
    }
}