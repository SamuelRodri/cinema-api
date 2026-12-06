using Cinema.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Infrastructure.Data;

public class CinemaDbContext : DbContext
{
    public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options)
    {
    }

    public DbSet<Screening> Screenings { get; set; }
    public DbSet<Film> Films { get; set; }
    public DbSet<Auditorium> Auditoriums { get; set; }
    public DbSet<Ticket> Tickets { get; set; }
}