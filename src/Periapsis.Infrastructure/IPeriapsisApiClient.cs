using Periapsis.Entity.Feed;

namespace Periapsis.Infrastructure;

public interface IPeriapsisApiClient
{
    Task<FeedResponse> GetFeedAsync(string apiKey, DateOnly? startDate, DateOnly? endDate);
}