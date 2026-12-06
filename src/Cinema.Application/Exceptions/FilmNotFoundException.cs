namespace Cinema.Application.Exceptions;

public sealed class FilmNotFoundException : Exception
{
    public FilmNotFoundException(int filmId) : base($"Film with ID {filmId} not found.")
    {
    }
}