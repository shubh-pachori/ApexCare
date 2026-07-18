using ApexCare.Application.Common.Interfaces;
using ApexCare.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Application.Appointments.Commands;

public record CancelAppointmentCommand(Guid Id) : IRequest<bool>;

public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public CancelAppointmentCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<bool> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var cognitoSub = _currentUserService.UserId ?? throw new Exception("Unauthorized.");
        
        var user = await _context.Users.FirstOrDefaultAsync(u => u.CognitoSub == cognitoSub, cancellationToken);
        if (user == null)
        {
            return false;
        }

        var appointment = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);
        if (appointment == null)
        {
            return false;
        }

        // Authorize cancellation
        if (user.Role == UserRole.Patient && appointment.PatientId != user.Id)
        {
            throw new Exception("Unauthorized to cancel this appointment.");
        }
        if (user.Role == UserRole.Doctor && appointment.DoctorId != user.Id)
        {
            throw new Exception("Unauthorized to cancel this appointment.");
        }

        appointment.Status = AppointmentStatus.Cancelled;
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
