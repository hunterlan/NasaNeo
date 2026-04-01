using System.Text.Json.Serialization;

namespace NasaNeo.NET.Entity.Common;

public record EstimatedDiameterUnitBase
{
    [JsonPropertyName("estimated_diameter_min")]
    public double MinimalEstimatedDiameter { get; init; }
    
    [JsonPropertyName("estimated_diameter_max")]
    public double MaximalEstimatedDiameter { get; init; }
}