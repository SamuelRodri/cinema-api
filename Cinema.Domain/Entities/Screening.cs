namespace Cinema.Domain.Entities;

public class Screening
{
    public int Id { get; set; }
    public required DateTime StartTime { get; set; }
}