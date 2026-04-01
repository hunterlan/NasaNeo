namespace NasaNeo.NET.Entity.Common;

public record ObjectBase : ResponseBase
{
    public required string Id { get; init; }
    
    public required string NeoReferenceId { get; init; }
    
    public required string Name { get; init; }
    
    public required string NasaJplUrl { get; init; }
    
    public double AbsoluteMagnitude { get; init; }
    
    public required EstimatedDiameter EstimatedDiameter { get; init; }
    
    public bool IsPotentiallyHazardousAsteroid { get; init; }
    
    public required CloseApproachData[] CloseApproachData { get; init; }
    
    public bool IsSentryObject { get; init; }
}