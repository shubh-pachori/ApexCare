using ApexCare.Application.Common.Interfaces;
using ApexCare.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Application.ClinicalNotes.Queries;

public record GetClinicalNoteQuery(Guid AppointmentId) : IRequest<ClinicalNoteDto?>;

public class GetClinicalNoteQueryHandler : IRequestHandler<GetClinicalNoteQuery, ClinicalNoteDto?>
{
    private readonly IApplicationDbContext _context;

    public GetClinicalNoteQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ClinicalNoteDto?> Handle(GetClinicalNoteQuery request, CancellationToken cancellationToken)
    {
        var note = await _context.ClinicalNotes
            .FirstOrDefaultAsync(n => n.AppointmentId == request.AppointmentId, cancellationToken);

        if (note == null)
        {
            return null;
        }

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
