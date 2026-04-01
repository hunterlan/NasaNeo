using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NasaNeo.NET.Infrastructure;
using NasaNeo.NET.UI.ViewModels;
using NasaNeo.NET.UI.Views;

namespace NasaNeo.NET.UI;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();

        var baseUrl = config["NasaApi:BaseUrl"]!;
        var apiKey = config["NasaApi:ApiKey"]!;

        services.AddHttpClient<INasaNeoApiClient, NasaNeoApiClient>(client =>
        {
            client.BaseAddress = new System.Uri(baseUrl.TrimEnd('/') + "/");
        });

        services.AddTransient<FeedPageViewModel>(sp =>
            new FeedPageViewModel(sp.GetRequiredService<INasaNeoApiClient>(), apiKey));
        services.AddTransient<BrowsePageViewModel>();
        services.AddTransient<SettingsPageViewModel>();
        services.AddTransient<MainWindowViewModel>();

        Services = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            DisableAvaloniaDataAnnotationValidation();
            desktop.MainWindow = new MainWindow
            {
                DataContext = Services.GetRequiredService<MainWindowViewModel>(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}