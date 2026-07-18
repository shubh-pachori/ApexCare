using ApexCare.Application.Common.Interfaces;
using ApexCare.Application.Common.Models;
using ApexCare.Domain.Entities;
using ApexCare.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Application.Appointments.Queries;

public record GetAppointmentsQuery : IRequest<List<AppointmentDto>>;

public class GetAppointmentsQueryHandler : IRequestHandler<GetAppointmentsQuery, List<AppointmentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetAppointmentsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<List<AppointmentDto>> Handle(GetAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var cognitoSub = _currentUserService.UserId ?? throw new Exception("Unauthorized.");
        
        var user = await _context.Users.FirstOrDefaultAsync(u => u.CognitoSub == cognitoSub, cancellationToken);
        if (user == null)
        {
            return new List<AppointmentDto>();
        }

        IQueryable<Appointment> query = _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor);

        if (user.Role == UserRole.Doctor)
        {
            query = query.Where(a => a.DoctorId == user.Id);
        }
        else
        {
            query = query.Where(a => a.PatientId == user.Id);
        }

        var appointments = await query
            .OrderBy(a => a.ScheduledStartUtc)
            .ToListAsync(cancellationToken);

        return appointments.Select(a => new AppointmentDto
        {
            Id = a.Id,
            PatientId = a.PatientId,
            DoctorId = a.DoctorId,
            PatientName = a.Patient?.FullName ?? "Unknown Patient",
            DoctorName = a.Doctor?.FullName ?? "Unknown Doctor",
            ScheduledStartUtc = a.ScheduledStartUtc,
            ScheduledEndUtc = a.ScheduledEndUtc,
            Status = a.Status,
            RoomName = a.RoomName,
            Version = a.Version
        }).ToList();
    }
}
