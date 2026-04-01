using NasaNeo.NET.Entity.Feed;

namespace NasaNeo.NET.Infrastructure;

public interface INasaNeoApiClient
{
    Task<FeedResponse> GetFeedAsync(string apiKey, DateOnly? startDate, DateOnly? endDate);
}