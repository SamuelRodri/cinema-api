using Cinema.Application.Contracts.Films;

namespace Cinema.Application.Contracts.Screenings;

public sealed record GetScreeningResponse(
    int ScreeningId,
    int AuditoriumId,
    FilmSummaryResponse Film,
    DateTime StartTime,
    DateTime EndTime
);