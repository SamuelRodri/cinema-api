namespace Cinema.Application.Exceptions;

public class ScreeningOverlapException : Exception
{
    public ScreeningOverlapException(int auditoriumId, DateTime startTime, DateTime endTime)
        : base($"Screening in auditorium {auditoriumId} overlaps with an existing screening between {startTime} and {endTime}.")
    {
    }
}