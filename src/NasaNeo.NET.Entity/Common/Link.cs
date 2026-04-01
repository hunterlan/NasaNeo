namespace NasaNeo.NET.Entity.Common;

public record Link
{
    public required string Self { get; init; }
    
    public string? Next { get; init; }
    
    public string? Previous { get; init; }
}