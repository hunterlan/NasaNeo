using Periapsis.Infrastructure;

namespace Periapsis.UI.ViewModels;

public class DailyHazardsPageViewModel
{
    private readonly IPeriapsisApiClient _apiClient;
    private readonly string _apiKey;

    public DailyHazardsPageViewModel(IPeriapsisApiClient apiClient, string apiKey)
    {
        _apiClient = apiClient;
        _apiKey = apiKey;
    }
}