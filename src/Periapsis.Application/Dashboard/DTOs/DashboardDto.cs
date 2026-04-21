namespace Periapsis.Application.Dashboard.DTOs;

public class DashboardDto
{
    public long TotalObjectCount { get; init; }
    
    public int ActiveHazards { get; init; }
    
    public int Approached { get; init; }
    
    public int NewlyDiscovered { get; init; }
    
    public int OrbitUpdatesCount { get; init; }
}