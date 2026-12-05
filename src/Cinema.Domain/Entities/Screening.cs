namespace Cinema.Domain.Entities;

public class Screening
{
    public int Id { get; set; }
    public required DateTime StartTime { get; set; }

    public int FilmId { get; set; }
    public Film Film { get; set; } = null!;

    public int AuditoriumId { get; set; }
    public Auditorium Auditorium { get; set; } = null!;

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}