namespace Cinema.Domain.Entities;

public class Auditorium
{
    public int Id { get; set; }
    public int Number { get; set; }
    public int Capacity { get; set; }

    public ICollection<Screening> Screenings { get; set; } = new List<Screening>();
}