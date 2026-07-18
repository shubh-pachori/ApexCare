using ApexCare.Application.Common.Interfaces;
using ApexCare.Application.Common.Models;
using ApexCare.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Application.ClinicalNotes.Commands;

public record UpdateClinicalNoteCommand(
    Guid AppointmentId,
    string Subjective,
    string Objective,
    string Assessment,
    string Plan
) : IRequest<ClinicalNoteDto>;

public class UpdateClinicalNoteCommandHandler : IRequestHandler<UpdateClinicalNoteCommand, ClinicalNoteDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISignalRService _signalRService;

    public UpdateClinicalNoteCommandHandler(
        IApplicationDbContext context, 
        ICurrentUserService currentUserService,
        ISignalRService signalRService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _signalRService = signalRService;
    }

    public async Task<ClinicalNoteDto> Handle(UpdateClinicalNoteCommand request, CancellationToken cancellationToken)
    {
        var cognitoSub = _currentUserService.UserId ?? throw new Exception("Unauthorized.");
        var user = await _context.Users.FirstOrDefaultAsync(u => u.CognitoSub == cognitoSub, cancellationToken);
        
        if (user == null || user.Role != UserRole.Doctor)
        {
            throw new Exception("Only doctors can edit clinical notes.");
        }

        var note = await _context.ClinicalNotes
            .FirstOrDefaultAsync(n => n.AppointmentId == request.AppointmentId, cancellationToken);

        if (note == null)
        {
            throw new Exception("Clinical note not found.");
        }

        // Verify doctor owns this note
        if (note.DoctorId != user.Id)
        {
            throw new Exception("Unauthorized to modify this note.");
        }

        note.Subjective = request.Subjective;
        note.Objective = request.Objective;
        note.Assessment = request.Assessment;
        note.Plan = request.Plan;
        note.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Broadcast note updates to Patient (real-time collaboration)
        await _signalRService.SendNoteUpdateAsync(
            note.AppointmentId, 
            note.Subjective, 
            note.Objective, 
            note.Assessment, 
            note.Plan
        );

        return new ClinicalNoteDto
        {
            Id = note.Id,
            AppointmentId = note.AppointmentId,
            PatientId = note.PatientId,
            DoctorId = note.DoctorId,
            Subjective = note.Subjective,
            Objective = note.Objective,
            Assessment = note.Assessment,
            Plan = note.Plan,
            TranscriptText = note.TranscriptText,
            CreatedAtUtc = note.CreatedAtUtc,
            UpdatedAtUtc = note.UpdatedAtUtc
        };
    }
}
