using Cinema.Api.Contracts.Screenings;
using Cinema.Application.Contracts.Screenings;

namespace Cinema.Application.Services;

public interface IScreeningService
{
    public Task<ScheduleScreeningResponse> ScheduleScreeningAsync(ScheduleScreeningRequest request);
    public Task<IEnumerable<GetScreeningResponse>> GetScreeningsAsync(int auditoriumId, DateTime dateTime);
    public Task<GetScreeningResponse> GetScreeningAsync(int screeningId);

    public Task CancelScreeningAsync(int screeningId);

    public Task SellTickets(int screeningId, int quantity);
    public Task<UpdateScreeningResponse> UpdateScreeningAsync(int screeningId, UpdateScreeningRequest request);
}