using System.Numerics;
using Periapsis.Entity.Common;

namespace Periapsis.Entity.Feed;

public record FeedResponse : ResponseBase
{
    public long ElementCount { get; init; }
    
    public required IReadOnlyDictionary<string, IReadOnlyList<FeedObjectResponse>> NearEarthObjects { get; init; }
}