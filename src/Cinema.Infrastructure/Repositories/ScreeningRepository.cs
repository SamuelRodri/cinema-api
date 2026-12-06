using Cinema.Domain.Entities;
using Cinema.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Infrastructure.Repositories;

public class ScreeningRepository : IScreeningRepository
{
    private readonly CinemaDbContext _context;

    public ScreeningRepository(CinemaDbContext context)
    {
        _context = context;
    }

    public async Task<Screening> AddAsync(Screening screening)
    {
        await _context.Screenings.AddAsync(screening);
        await _context.SaveChangesAsync();
        return screening;
    }

    public async Task<Screening?> GetByIdAsync(int id)
    {
        return await _context.Screenings
        .Include(screening => screening.Film)
        .Include(screening => screening.Tickets)
        .Include(screening => screening.Auditorium)
        .SingleOrDefaultAsync(screening => screening.Id == id);
    }

    public async Task<List<Screening>> GetByAuditoriumAndDateAsync(int auditoriumId, DateTime date)
    {
        return await _context.Screenings
            .Include(screening => screening.Film)
            .Where(s => s.AuditoriumId == auditoriumId && s.StartTime.Date == date.Date).ToListAsync();
    }

    public async Task SellTicketsForScreeningAsync(int screeningId, int quantity)
    {
        await _context.Tickets.AddRangeAsync(Enumerable.Range(0, quantity).Select(_ => new Ticket { ScreeningId = screeningId }));
        await _context.SaveChangesAsync();
    }

    public async Task RemoveAsync(int screeningId)
    {
        var screening = await GetByIdAsync(screeningId);
        
        if (screening != null)
        {
            _context.Screenings.Remove(screening);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateScreeningAsync(int screeningId, DateTime startTime)
    {
        var screening = await GetByIdAsync(screeningId);
        
        if (screening != null)
        {
            screening.StartTime = startTime;
            await _context.SaveChangesAsync();
        }
    }
}