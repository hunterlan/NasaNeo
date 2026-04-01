using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NasaNeo.NET.Entity.Feed;
using NasaNeo.NET.Infrastructure;

namespace NasaNeo.NET.UI.ViewModels;

public partial class FeedPageViewModel : ViewModelBase
{
    private readonly INasaNeoApiClient _apiClient;
    private readonly string _apiKey;

    public FeedPageViewModel(INasaNeoApiClient apiClient, string apiKey)
    {
        _apiClient = apiClient;
        _apiKey = apiKey;
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SearchCommand))]
    private DateTimeOffset? _startDate;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SearchCommand))]
    private DateTimeOffset? _endDate;

    [ObservableProperty]
    private bool _isLoading;

    public ObservableCollection<FeedObjectResponse> Results { get; } = [];

    public DateTimeOffset? MaxEndDate => StartDate?.AddDays(7);

    partial void OnStartDateChanged(DateTimeOffset? value)
    {
        OnPropertyChanged(nameof(MaxEndDate));

        if (EndDate.HasValue && value.HasValue && EndDate.Value > value.Value.AddDays(7))
        {
            EndDate = null;
        }
    }

    partial void OnEndDateChanged(DateTimeOffset? value)
    {
        if (value.HasValue && StartDate.HasValue && value.Value > StartDate.Value.AddDays(7))
        {
            EndDate = StartDate.Value.AddDays(7);
        }
    }

    private bool CanSearch =>
        StartDate.HasValue &&
        EndDate.HasValue &&
        EndDate.Value <= StartDate.Value.AddDays(7);

    [RelayCommand(CanExecute = nameof(CanSearch))]
    private async Task SearchAsync()
    {
        IsLoading = true;
        Results.Clear();

        FeedResponse? response = null;

        try
        {
            var start = DateOnly.FromDateTime(StartDate!.Value.Date);
            var end = DateOnly.FromDateTime(EndDate!.Value.Date);
            response = await _apiClient.GetFeedAsync(_apiKey, start, end);
        }
        finally
        {
            IsLoading = false;
        }

        if (response is null) return;

        foreach (var neo in response.NearEarthObjects.Values.SelectMany(list => list))
        {
            Results.Add(neo);
        }
    }
}