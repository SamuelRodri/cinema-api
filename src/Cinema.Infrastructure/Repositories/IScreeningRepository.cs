using Cinema.Domain.Entities;

namespace Cinema.Infrastructure.Repositories;

public interface IScreeningRepository
{
    public Task<Screening> AddAsync(Screening screening);
    public Task<Screening?> GetByIdAsync(int id);
    public Task<List<Screening>> GetByAuditoriumAndDateAsync(int auditoriumId, DateTime date);

    public Task SellTicketsForScreeningAsync(int screeningId, int quantity);
    public Task RemoveAsync(int screeningId);
    public Task UpdateScreeningAsync(int screeningId, DateTime startTime);
}