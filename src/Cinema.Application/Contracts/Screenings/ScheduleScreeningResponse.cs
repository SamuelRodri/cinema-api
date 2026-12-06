using Cinema.Application.Contracts.Films;

namespace Cinema.Api.Contracts.Screenings;


public record ScheduleScreeningResponse(
    int ScreeningId,
    int AuditoriumId,
    FilmSummaryResponse Film,
    DateTime StartTime,
    DateTime EndTime
);