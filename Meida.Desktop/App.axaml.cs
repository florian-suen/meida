using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Meida.Desktop.Services;
using Meida.Desktop.ViewModels;
using Meida.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Meida.Desktop;

public class App : Application
{
    
    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        collection.AddCommonServices();

        var services = collection.BuildServiceProvider();
        var vm = services.GetRequiredService<MainWindowViewModel>();
        
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = vm
            };
        }
       
        base.OnFrameworkInitializationCompleted();
    }
}

public static class ServiceCollectionExtensions
{
    public static void AddCommonServices(this IServiceCollection collection)
    {
        collection.AddSingleton<PlayerViewModel>();
        collection.AddTransient<ChordsViewModel>();
        collection.AddTransient<MainWindowViewModel>();
        collection.AddSingleton<SettingsService>();
    }
}