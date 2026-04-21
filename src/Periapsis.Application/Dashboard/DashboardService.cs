using Periapsis.Application.Dashboard.DTOs;
using Periapsis.Infrastructure;

namespace Periapsis.Application.Dashboard;

internal class DashboardService(IPeriapsisApiClient apiClient, string apiKey) : IDashboardService
{
    public async Task<DashboardDto> GetData()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        
        var data = await apiClient.GetFeedAsync(apiKey, today, today);
        
        var activeHazards = data.NearEarthObjects.Values
            .SelectMany(x => x)
            .Count(x => x.IsPotentiallyHazardousAsteroid);
        
        var approachesLessThanFiveLunarDistances = data.NearEarthObjects.Values
            .SelectMany(x => x)
            .SelectMany(x => x.CloseApproachData)
            .Count(x => x.MissDistance.Lunar < 5);

        return new DashboardDto
        {
            TotalObjectCount = data.ElementCount,
            ActiveHazards = activeHazards,
            Approached = approachesLessThanFiveLunarDistances,
            //TODO: Implement logic to calculate newly discovered objects and orbit updates count
            NewlyDiscovered = 0,
            OrbitUpdatesCount = 0
        };
    }
}