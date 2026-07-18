namespace ApexCare.Domain.Exceptions;

public class AppointmentConflictException : DomainException
{
    public AppointmentConflictException(string message) : base(message)
    {
    }

    public AppointmentConflictException(DateTime start, DateTime end) 
        : base($"The appointment slot from {start:yyyy-MM-dd HH:mm:ss} UTC to {end:yyyy-MM-dd HH:mm:ss} UTC conflicts with an existing booking.")
    {
    }
}
