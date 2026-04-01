using System.Numerics;
using NasaNeo.NET.Entity.Common;

namespace NasaNeo.NET.Entity.Feed;

public record FeedResponse : ResponseBase
{
    public long ElementCount { get; init; }
    
    public required IReadOnlyDictionary<string, IReadOnlyList<FeedObjectResponse>> NearEarthObjects { get; init; }
}