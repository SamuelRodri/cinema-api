namespace Cinema.Domain.Entities;

public class Film
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int Duration { get; set; }
    public required string Synopsis { get; set; }

}