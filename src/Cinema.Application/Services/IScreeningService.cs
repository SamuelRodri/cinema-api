using Cinema.Api.Contracts.Screenings;

namespace Cinema.Application.Services;

public interface IScreeningService
{
    public Task<ScheduleScreeningResponse> ScheduleScreeningAsync(ScheduleScreeningRequest request);
}