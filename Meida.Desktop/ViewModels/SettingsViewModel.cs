using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Meida.Desktop.Services;
using SukiUI;
using SukiUI.Enums;

namespace Meida.Desktop.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly SettingsService _settingsService;
    private readonly AppSettings _settings;

    [ObservableProperty] private SukiColor? _selectedColour;

    public ObservableCollection<SukiColor> Colours { get; } = new()
    {
        SukiColor.Red,
        SukiColor.Orange,
        SukiColor.Blue,
        SukiColor.Green
    };

    public SettingsViewModel(SettingsService settingsService)
    {
        _settingsService = settingsService;
        _settings = settingsService.Settings;


        if (Enum.TryParse<SukiColor>(_settings.ColorTheme, out var savedColor))
        {
            _selectedColour = savedColor;
        }
        else
        {
            _selectedColour = SukiColor.Red;
        }


        SukiTheme.GetInstance().ChangeColorTheme(_selectedColour.Value);
    }

    partial void OnSelectedColourChanged(SukiColor? value)
    {
        if (value is null) return;
        SukiTheme.GetInstance().ChangeColorTheme(value.Value);
        _settings.ColorTheme = value.Value.ToString();
        _settingsService.Save(_settings);
    }
}