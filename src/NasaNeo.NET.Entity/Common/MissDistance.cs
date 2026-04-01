namespace NasaNeo.NET.Entity.Common;

public record MissDistance
{
    public required string Astronomical { get; init; }
    public required string Lunar { get; init; }
    public required string Kilometers { get; init; }
    public required string Miles { get; init; }
}
