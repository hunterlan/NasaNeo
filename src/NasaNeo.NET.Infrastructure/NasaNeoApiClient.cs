using System.Text.Json;
using NasaNeo.NET.Entity.Feed;

namespace NasaNeo.NET.Infrastructure;

internal class NasaNeoApiClient(HttpClient httpClient) : INasaNeoApiClient
{
    public async Task<FeedResponse> GetFeedAsync(string apiKey, DateOnly? startDate, DateOnly? endDate)
    {
        var requestUrl = $"/feed?api_key={apiKey}";

        if (startDate is not null)
        {
            requestUrl += $"&start_date={startDate.Value.ToString("yyyy-MM-dd")}";
        }

        if (endDate is not null)
        {
            requestUrl += $"&end_date={endDate.Value.ToString("yyyy-MM-dd")}";
        }

        var response = await httpClient.GetAsync(requestUrl);
        
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        var feedResponse = JsonSerializer.Deserialize<FeedResponse>(content);
        
        return feedResponse ?? throw new InvalidOperationException("Failed to deserialize feed response.");
    }
}