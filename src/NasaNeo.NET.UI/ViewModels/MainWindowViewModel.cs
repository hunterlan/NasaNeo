using System;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace NasaNeo.NET.UI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public string Greeting { get; } = "Welcome to Avalonia!";
    
    [ObservableProperty]
    private bool _isPaneOpen = true;
    
    [ObservableProperty]
    private NavigationItemTemplate? _selectedNavigationItem;
    
    [ObservableProperty]
    private ViewModelBase _currentPage = new FeedPageViewModel();
    
    partial void OnSelectedNavigationItemChanged(NavigationItemTemplate? value)
    {
        if (value is null)
        {
            return;
        }
        
        var instance = Activator.CreateInstance(value.ModelType);
        if (instance is null)
        {
            return;
        }

        CurrentPage = instance as ViewModelBase;
    }

    public ObservableCollection<NavigationItemTemplate> NavItems { get; } =
    [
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

        Application.Current!.TryFindResource(iconKey, out var res);
        Icon = (StreamGeometry)res!;
    }
    
    public string Label { get; }

    public Type ModelType { get; }
    
    public StreamGeometry Icon { get; }
}