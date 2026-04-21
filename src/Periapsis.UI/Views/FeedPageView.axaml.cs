using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Periapsis.Entity.Feed;

namespace Periapsis.UI.Views;

public partial class FeedPageView : UserControl
{
    public FeedPageView()
    {
        InitializeComponent();
    }

    private void OnRowSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.AddedItems.Count > 0 && e.AddedItems[0] is FeedObjectResponse row)
            Console.WriteLine(row.NeoReferenceId);
    }
}