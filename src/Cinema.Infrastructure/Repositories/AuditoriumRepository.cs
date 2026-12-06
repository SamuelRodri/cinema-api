using Cinema.Domain.Entities;
using Cinema.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Infrastructure.Repositories;

public class AuditoriumRepository : IAuditoriumRepository
{
    private readonly CinemaDbContext _context;

    public AuditoriumRepository(CinemaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Auditorium>> GetAllAsync()
    {
        return await _context.Auditoriums.ToListAsync();
    }

    public async Task<Auditorium?> GetByIdAsync(int id)
    {
        return await _context.Auditoriums.Where(a => a.Id == id).FirstOrDefaultAsync();
    }
}