namespace Cinema.Application.Exceptions;

public class ScreeningNotFoundException : Exception
{
    public ScreeningNotFoundException(int screeningId) : base($"Screening with ID {screeningId} not found.")
    {
    }
}