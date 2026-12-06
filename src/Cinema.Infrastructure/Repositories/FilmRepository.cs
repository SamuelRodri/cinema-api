using Cinema.Domain.Entities;
using Cinema.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Infrastructure.Repositories;

public class FilmRepository : IFilmRepository
{
    private readonly CinemaDbContext _context;

    public FilmRepository(CinemaDbContext context)
    {
        _context = context;
    }

    public async Task<Film?> GetByIdAsync(int id)
    {
        return await _context.Films.Where(f => f.Id == id).FirstOrDefaultAsync();
    }
}