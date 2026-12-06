using Cinema.Domain.Entities;

namespace Cinema.Infrastructure.Repositories;

public interface IAuditoriumRepository
{
    public Task<Auditorium?> GetByIdAsync(int id);
    public Task<List<Auditorium>> GetAllAsync();
}