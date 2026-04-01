namespace NasaNeo.NET.Entity.Common;

public record RelativeVelocity
{
    public required string KilometersPerSecond { get; init; }
    public required string KilometersPerHour { get; init; }
    public required string MilesPerHour { get; init; }
}
