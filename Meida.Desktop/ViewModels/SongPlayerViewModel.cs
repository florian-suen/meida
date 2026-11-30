using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;

namespace Meida.Desktop.ViewModels;

public partial class SongPlayerViewModel : ViewModelBase
{
    public string BoardWidth { get; set; } = "700";
    public string ViewportOffset { get; set; } = "0";

    public string AllTabNotes { get; set; } = "700";

    public string PlayheadX { get; set; } = "15";
    public MaterialIconKind PlayIconKind => true ? MaterialIconKind.Play : MaterialIconKind.Pause;

    public IRelayCommand GoToMainSongs { get; set; }

    [ObservableProperty] private bool _isRepeating;

    public Song Song { get; set; }


    [RelayCommand]
    private void Play()
    {
    }

    [RelayCommand]
    private void Next()
    {
    }

    [RelayCommand]
    private void Prev()
    {
    }
}