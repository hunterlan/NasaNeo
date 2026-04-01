using System.Text.Json.Serialization;

namespace NasaNeo.NET.Entity.Common;

public record ResponseBase
{
    [JsonPropertyName("links")]
    public required Link Link { get; init; }
}