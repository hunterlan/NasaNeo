using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace NasaNeo.NET.UI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public string Greeting { get; } = "Welcome to Avalonia!";
    
    [ObservableProperty]
    private bool _isPaneOpen = true;

    [RelayCommand]
    private void TogglePane() => IsPaneOpen = !IsPaneOpen;
}