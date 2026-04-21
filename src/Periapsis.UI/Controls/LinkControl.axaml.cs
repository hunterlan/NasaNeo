using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Periapsis.UI.Controls;

public partial class LinkControl : UserControl
{
    public static readonly StyledProperty<string> UrlProperty =
        AvaloniaProperty.Register<LinkControl, string>(nameof(Url), string.Empty);

    public string Url
    {
        get => GetValue(UrlProperty);
        set => SetValue(UrlProperty, value);
    }

    public LinkControl()
    {
        InitializeComponent();
    }

    private async void OnLinkClicked(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Url)) return;

        var launcher = TopLevel.GetTopLevel(this)?.Launcher;
        if (launcher is not null)
            await launcher.LaunchUriAsync(new Uri(Url));
    }
}
