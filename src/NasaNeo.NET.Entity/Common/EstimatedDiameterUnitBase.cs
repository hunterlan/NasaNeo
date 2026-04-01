namespace NasaNeo.NET.Entity.Common;

public record EstimatedDiameterUnitBase
{
    //TODO: JSON object name is "estimated_diameter_min"
    public double MinimalEstimatedDiameter { get; init; }
    
    //TODO: JSON object name is "estimated_diameter_max"
    public double MaximalEstimatedDiameter { get; init; }
}