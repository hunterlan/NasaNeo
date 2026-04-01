namespace NasaNeo.NET.Entity.Common;

public class EstimatedDiameter
{
    public required EstimatedDiameterUnitBase Kilometers { get; init; }
    
    public required EstimatedDiameterUnitBase Meters { get; init; }
    
    public required EstimatedDiameterUnitBase Miles { get; init; }
    
    public required EstimatedDiameterUnitBase Feet { get; init; }
}