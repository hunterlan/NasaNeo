using System.Numerics;
using NasaNeo.NET.Entity.Common;

namespace NasaNeo.NET.Entity.Feed;

public record FeedResponse : ResponseBase
{
    public BigInteger ElementCount { get; init; }
    
    public required IReadOnlyDictionary<string, FeedObjectResponse> NearEarthObjects { get; init; }
}