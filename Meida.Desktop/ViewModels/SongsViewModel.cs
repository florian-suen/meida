using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Meida.Desktop.ViewModels;

public partial class SongsViewModel : ViewModelBase
{
    [ObservableProperty] private ObservableObject _currentPage;
    private readonly SongPlayerViewModel _player = new();
    private readonly SongsMainViewModel _main = new();


    [RelayCommand]
    private void GoMainSongs()
    {
        CurrentPage = _main;
    }


    [RelayCommand]
    private void GoPlayer(Song song)
    {
        _player.Song = song;
        CurrentPage = _player;
    }


    public SongsViewModel()
    {
        _main.GoToPlayer = GoPlayerCommand;
        _player.GoToMainSongs = GoMainSongsCommand;
        CurrentPage = _main;
        
    }
    
}

 