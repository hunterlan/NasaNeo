namespace NasaNeo.NET.Entity.Common;

public record ResponseBase
{
    //TODO: JSON object name is "links"
    public required Link Link { get; init; }
}