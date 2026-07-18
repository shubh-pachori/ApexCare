using ApexCare.Application.Common.Interfaces;
using ApexCare.Infrastructure.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace ApexCare.Infrastructure.Services;

public class SignalRService : ISignalRService
{
    private readonly IHubContext<ConsultationHub> _hubContext;

    public SignalRService(IHubContext<ConsultationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendNoteUpdateAsync(Guid appointmentId, string subjective, string objective, string assessment, string plan)
    {
        await _hubContext.Clients.Group(appointmentId.ToString())
            .SendAsync("ReceiveNoteUpdate", subjective, objective, assessment, plan);
    }

    public async Task SendCallStateAsync(Guid appointmentId, string status, string participantName, string role)
    {
        await _hubContext.Clients.Group(appointmentId.ToString())
            .SendAsync("ReceiveCallState", status, participantName, role);
    }
}
