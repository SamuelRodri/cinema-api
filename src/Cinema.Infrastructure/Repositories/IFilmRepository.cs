using Cinema.Domain.Entities;

namespace Cinema.Infrastructure.Repositories;

public interface IFilmRepository
{
    public Task<Film?> GetByIdAsync(int id);
}