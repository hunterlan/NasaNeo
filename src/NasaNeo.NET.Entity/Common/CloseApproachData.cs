namespace NasaNeo.NET.Entity.Common;

public record CloseApproachData
{
    public required string CloseApproachDate { get; init; }
    public required string CloseApproachDateFull { get; init; }
    public long EpochDateCloseApproach { get; init; }
    public required RelativeVelocity RelativeVelocity { get; init; }
    public required MissDistance MissDistance { get; init; }
    public required string OrbitingBody { get; init; }
}