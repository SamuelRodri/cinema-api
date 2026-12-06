using Cinema.Api.Contracts.Screenings;
using Cinema.Application.Contracts.Films;
using Cinema.Application.Contracts.Screenings;
using Cinema.Application.Exceptions;
using Cinema.Domain.Entities;
using Cinema.Infrastructure.Repositories;

namespace Cinema.Application.Services;

public class ScreeningService : IScreeningService
{
    private readonly IAuditoriumRepository _auditoriumRepository;
    private readonly IFilmRepository _filmRepository;
    private readonly IScreeningRepository _screeningRepository;

    public ScreeningService(IAuditoriumRepository auditoriumRepository, IFilmRepository filmRepository, IScreeningRepository screeningRepository)
    {
        _auditoriumRepository = auditoriumRepository;
        _filmRepository = filmRepository;
        _screeningRepository = screeningRepository;
    }

    public async Task<ScheduleScreeningResponse> ScheduleScreeningAsync(ScheduleScreeningRequest request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        // Implementation for scheduling a screening
        var auditorium = await _auditoriumRepository.GetByIdAsync(request.AuditoriumId);

        if (auditorium == null)
        {
            throw new AuditoriumNotFoundException(request.AuditoriumId);
        }

        var film = await _filmRepository.GetByIdAsync(request.FilmId);

        if (film == null)
        {
            throw new FilmNotFoundException(request.FilmId);
        }

        var screenings = await _screeningRepository.GetByAuditoriumAndDateAsync(request.AuditoriumId, request.StartTime);

        foreach (var screening in screenings)
        {
            var screeningEndTime = screening.StartTime.AddMinutes(screening.Film.Duration);
            var requestedEndTime = request.StartTime.AddMinutes(film.Duration);

            if (request.StartTime < screeningEndTime && requestedEndTime > screening.StartTime)
            {
                throw new ScreeningOverlapException(request.AuditoriumId, request.StartTime, requestedEndTime);
            }
        }

        var newScreening = await _screeningRepository.AddAsync(new Screening()
        {
            AuditoriumId = request.AuditoriumId,
            FilmId = request.FilmId,
            StartTime = request.StartTime
        });

        return new ScheduleScreeningResponse(newScreening.Id, request.AuditoriumId, new FilmSummaryResponse(request.FilmId, film.Title), request.StartTime, request.StartTime.AddMinutes(film.Duration));
    }


    public async Task<IEnumerable<GetScreeningResponse>> GetScreeningsAsync(int auditoriumId, DateTime dateTime)
    {
        if (auditoriumId <= 0)
        {
            throw new ArgumentException("Auditorium ID must be a positive integer.", nameof(auditoriumId));
        }

        var auditorium = await _auditoriumRepository.GetByIdAsync(auditoriumId);

        if (auditorium == null)
        {
            throw new AuditoriumNotFoundException(auditoriumId);
        }

        var screenings = await _screeningRepository.GetByAuditoriumAndDateAsync(auditoriumId, dateTime);

        return screenings.Select(s => new GetScreeningResponse(
            s.Id,
            s.AuditoriumId,
            new FilmSummaryResponse(s.FilmId, s.Film.Title),
            s.StartTime,
            s.StartTime.AddMinutes(s.Film.Duration)
        ));
    }

    public async Task<GetScreeningResponse> GetScreeningAsync(int screeningId)
    {
        if (screeningId <= 0)
        {
            throw new ArgumentException("Screening ID must be a positive integer.", nameof(screeningId));
        }

        var screening = await _screeningRepository.GetByIdAsync(screeningId);

        if (screening == null)
        {
            throw new ScreeningNotFoundException(screeningId);
        }

        return new GetScreeningResponse(
            screening.Id,
            screening.AuditoriumId,
            new FilmSummaryResponse(screening.FilmId, screening.Film.Title),
            screening.StartTime,
            screening.StartTime.AddMinutes(screening.Film.Duration)
        );
    }

    public async Task CancelScreeningAsync(int screeningId)
    {
        if (screeningId <= 0)
        {
            throw new ArgumentException("Screening ID must be a positive integer.", nameof(screeningId));
        }

        var screening = await _screeningRepository.GetByIdAsync(screeningId);

        if (screening == null)
        {
            throw new ScreeningNotFoundException(screeningId);
        }

        if (screening.StartTime <= DateTime.Now || screening.Tickets.Any())
        {
            throw new InvalidOperationException("Cannot cancel a screening that has already started or has sold tickets.");
        }

        await _screeningRepository.RemoveAsync(screeningId);
    }

    public async Task SellTickets(int screeningId, int quantity)
    {
        if (screeningId <= 0)
        {
            throw new ArgumentException("Screening ID must be a positive integer.", nameof(screeningId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be a positive integer.", nameof(quantity));
        }

        var screening = await _screeningRepository.GetByIdAsync(screeningId);

        if (screening == null)
        {
            throw new ScreeningNotFoundException(screeningId);
        }

        if (screening.StartTime <= DateTime.Now)
        {
            throw new InvalidOperationException("Cannot sell tickets for a screening that has already started.");
        }

        if (screening.Tickets.Count + quantity > screening.Auditorium.Capacity)
        {
            throw new InvalidOperationException("Not enough available seats for the requested quantity of tickets.");
        }

        await _screeningRepository.SellTicketsForScreeningAsync(screeningId, quantity);
    }

    public async Task<UpdateScreeningResponse> UpdateScreeningAsync(int screeningId, UpdateScreeningRequest request)
    {
        if (screeningId <= 0)
        {
            throw new ArgumentException("Screening ID must be a positive integer.", nameof(screeningId));
        }

        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        var screening = _screeningRepository.GetByIdAsync(screeningId).Result;

        if (screening == null)
        {
            throw new ScreeningNotFoundException(screeningId);
        }

        if (screening.StartTime <= DateTime.Now)
        {
            throw new InvalidOperationException("Cannot update a screening that has already started.");
        }

        if (screening.Tickets.Any())
        {
            throw new InvalidOperationException("Cannot update a screening that has sold tickets.");
        }

        var screenings = _screeningRepository.GetByAuditoriumAndDateAsync(screening.AuditoriumId, request.StartTime).Result;

        foreach (var otherScreening in screenings)
        {
            if (otherScreening.Id == screeningId)
            {
                continue; // Skip the current screening being updated
            }
            
            var otherScreeningEndTime = otherScreening.StartTime.AddMinutes(otherScreening.Film.Duration);
            var requestedEndTime = request.StartTime.AddMinutes(screening.Film.Duration);
            
            if (request.StartTime < otherScreeningEndTime && requestedEndTime > otherScreening.StartTime)
            {
                throw new ScreeningOverlapException(screening.AuditoriumId, request.StartTime, requestedEndTime);
            }
        }

        await _screeningRepository.UpdateScreeningAsync(screeningId, request.StartTime);

        return new UpdateScreeningResponse(
            screening.Id,
            screening.AuditoriumId,
            new FilmSummaryResponse(screening.FilmId, screening.Film.Title),
            request.StartTime,
            request.StartTime.AddMinutes(screening.Film.Duration)
        );
    }
}