namespace Periapsis.Entity.Common;

public record MissDistance
{
    public required double Astronomical { get; init; }
    public required double Lunar { get; init; }
    public required double Kilometers { get; init; }
    public required double Miles { get; init; }
}
