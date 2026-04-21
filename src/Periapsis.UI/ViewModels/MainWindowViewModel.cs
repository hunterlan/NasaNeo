using System;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;

namespace Periapsis.UI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IServiceProvider _serviceProvider;

    // Design-time constructor
    public MainWindowViewModel()
    {
        _serviceProvider = null!;
        _currentPage = new BrowsePageViewModel();
    }

    public MainWindowViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _currentPage = _serviceProvider.GetRequiredService<FeedPageViewModel>();
    }

    [ObservableProperty]
    private bool _isPaneOpen = true;
    
    [ObservableProperty]
    private NavigationItemTemplate? _selectedNavigationItem;
    
    [ObservableProperty]
    private ViewModelBase _currentPage;
    
    partial void OnSelectedNavigationItemChanged(NavigationItemTemplate? value)
    {
        if (value is null || _serviceProvider is null)
        {
            return;
        }
        
        var instance = _serviceProvider.GetRequiredService(value.ModelType);
        if (instance is null)
        {
            return;
        }

        if (instance is not ViewModelBase vm)
        {
            return;
        }

        CurrentPage = vm;
    }

    public ObservableCollection<NavigationItemTemplate> NavItems { get; } =
    [
        new(typeof(DailyHazardsPageViewModel), "WarningRegular"),
        new(typeof(FeedPageViewModel), "AppTitleRegular"),
        new(typeof(BrowsePageViewModel), "SearchRegular"),
        new(typeof(SettingsPageViewModel), "SettingsRegular")
    ];

    [RelayCommand]
    private void TogglePane() => IsPaneOpen = !IsPaneOpen;
}

public class NavigationItemTemplate
{
    public NavigationItemTemplate(Type modelType, string iconKey)
    {
        ModelType = modelType;
        Label = modelType.Name.Replace("PageViewModel", "");

        object? res = null;
        Application.Current?.TryFindResource(iconKey, out res);
        Icon = res as StreamGeometry;
    }
    
    public string Label { get; }

    public Type ModelType { get; }
    
    public StreamGeometry? Icon { get; }
}