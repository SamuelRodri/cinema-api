namespace Cinema.Application.Exceptions;

public sealed class AuditoriumNotFoundException : Exception
{
    public AuditoriumNotFoundException(int auditoriumId)
        : base($"Auditorium with ID {auditoriumId} not found.")
    {
    }
}