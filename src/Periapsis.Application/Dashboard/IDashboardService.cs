using Periapsis.Application.Dashboard.DTOs;

namespace Periapsis.Application.Dashboard;

public interface IDashboardService
{
    public Task<DashboardDto> GetData();
}