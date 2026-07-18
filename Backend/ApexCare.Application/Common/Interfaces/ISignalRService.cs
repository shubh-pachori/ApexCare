namespace ApexCare.Application.Common.Interfaces;

public interface ISignalRService
{
    Task SendNoteUpdateAsync(Guid appointmentId, string subjective, string objective, string assessment, string plan);
    Task SendCallStateAsync(Guid appointmentId, string status, string participantName, string role);
}
