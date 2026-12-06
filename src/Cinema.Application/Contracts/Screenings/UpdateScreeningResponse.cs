using Cinema.Application.Contracts.Films;

namespace Cinema.Application.Contracts.Screenings;

public sealed record UpdateScreeningResponse(
    int ScreeningId,
    int AuditoriumId,
    FilmSummaryResponse Film,
    DateTime StartTime,
    DateTime EndTime
);