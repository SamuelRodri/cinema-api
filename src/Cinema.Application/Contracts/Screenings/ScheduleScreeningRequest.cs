namespace Cinema.Api.Contracts.Screenings;

public sealed record ScheduleScreeningRequest(
    int FilmId,
    int AuditoriumId,
    DateTime StartTime
);