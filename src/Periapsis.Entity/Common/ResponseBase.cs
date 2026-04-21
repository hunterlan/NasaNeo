using System.Text.Json.Serialization;

namespace Periapsis.Entity.Common;

public record ResponseBase
{
    [JsonPropertyName("links")]
    public required Link Link { get; init; }
}