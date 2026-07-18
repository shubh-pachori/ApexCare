using Microsoft.AspNetCore.SignalR;

namespace ApexCare.Infrastructure.Hubs;

public class ConsultationHub : Hub
{
    public async Task JoinRoom(string appointmentId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, appointmentId);
        
        // Broadcast participant joined
        var userRole = Context.User?.FindFirst("role")?.Value ?? "Patient";
        var userName = Context.User?.Identity?.Name ?? "User";
        
        await Clients.Group(appointmentId).SendAsync("ReceiveCallState", "ParticipantJoined", userName, userRole);
    }

    public async Task LeaveRoom(string appointmentId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, appointmentId);
        
        var userRole = Context.User?.FindFirst("role")?.Value ?? "Patient";
        var userName = Context.User?.Identity?.Name ?? "User";
        
        await Clients.Group(appointmentId).SendAsync("ReceiveCallState", "ParticipantLeft", userName, userRole);
    }

    public async Task SendSignal(string appointmentId, string signalData)
    {
        // Broadcast WebRTC signaling data (offer/answer/ice-candidates) to others in the room
        await Clients.OthersInGroup(appointmentId).SendAsync("ReceiveSignal", signalData);
    }
}
