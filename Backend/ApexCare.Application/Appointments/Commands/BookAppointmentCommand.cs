using ApexCare.Application.Common.Interfaces;
using ApexCare.Application.Common.Models;
using ApexCare.Domain.Entities;
using ApexCare.Domain.Enums;
using ApexCare.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Application.Appointments.Commands;

public record BookAppointmentCommand(
    Guid DoctorId,
    DateTime ScheduledStartUtc,
    DateTime ScheduledEndUtc
) : IRequest<AppointmentDto>;

public class BookAppointmentCommandHandler : IRequestHandler<BookAppointmentCommand, AppointmentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public BookAppointmentCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<AppointmentDto> Handle(BookAppointmentCommand request, CancellationToken cancellationToken)
    {
        if (request.ScheduledStartUtc >= request.ScheduledEndUtc)
        {
            throw new DomainException("Start time must be before end time.");
        }

        // Get or provision the current patient
        var cognitoSub = _currentUserService.UserId ?? throw new DomainException("User is not authenticated.");
        var patient = await _context.Users.FirstOrDefaultAsync(u => u.CognitoSub == cognitoSub, cancellationToken);
        
        if (patient == null)
        {
            patient = new User
            {
                Id = Guid.NewGuid(),
                CognitoSub = cognitoSub,
                Email = _currentUserService.Email ?? "patient@example.com",
                FullName = "Test Patient",
                Role = UserRole.Patient,
                Timezone = "UTC"
            };
            _context.Users.Add(patient);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // Verify doctor exists
        var doctor = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.DoctorId && u.Role == UserRole.Doctor, cancellationToken);
        if (doctor == null)
        {
            throw new DomainException("Selected doctor was not found.");
        }

        // Check for doctor timezone conflicts / overlaps
        var hasOverlap = await _context.Appointments
            .AnyAsync(a => a.DoctorId == request.DoctorId 
                           && a.Status != AppointmentStatus.Cancelled
                           && a.ScheduledStartUtc < request.ScheduledEndUtc 
                           && a.ScheduledEndUtc > request.ScheduledStartUtc, 
                      cancellationToken);

        if (hasOverlap)
        {
            throw new AppointmentConflictException(request.ScheduledStartUtc, request.ScheduledEndUtc);
        }

        // Create appointment with version = 1
        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            PatientId = patient.Id,
            DoctorId = request.DoctorId,
            ScheduledStartUtc = request.ScheduledStartUtc,
            ScheduledEndUtc = request.ScheduledEndUtc,
            Status = AppointmentStatus.Scheduled,
            RoomName = $"room-{Guid.NewGuid():N}",
            Version = 1
        };

        // Create an empty clinical note for this appointment
        var clinicalNote = new ClinicalNote
        {
            Id = Guid.NewGuid(),
            AppointmentId = appointment.Id,
            PatientId = patient.Id,
            DoctorId = request.DoctorId,
            Subjective = string.Empty,
            Objective = string.Empty,
            Assessment = string.Empty,
            Plan = string.Empty,
            TranscriptText = string.Empty
        };

        _context.Appointments.Add(appointment);
        _context.ClinicalNotes.Add(clinicalNote);
        
        await _context.SaveChangesAsync(cancellationToken);

        return new AppointmentDto
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            DoctorId = appointment.DoctorId,
            PatientName = patient.FullName,
            DoctorName = doctor.FullName,
            ScheduledStartUtc = appointment.ScheduledStartUtc,
            ScheduledEndUtc = appointment.ScheduledEndUtc,
            Status = appointment.Status,
            RoomName = appointment.RoomName,
            Version = appointment.Version
        };
    }
}
