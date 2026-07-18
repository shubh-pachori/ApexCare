using ApexCare.Application.Common.Interfaces;
using ApexCare.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Application.Search.Queries;

public record SearchHistoryQuery(string SearchQuery) : IRequest<List<ClinicalNoteDto>>;

public class SearchHistoryQueryHandler : IRequestHandler<SearchHistoryQuery, List<ClinicalNoteDto>>
{
    private readonly IApplicationDbContext _context;

    public SearchHistoryQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClinicalNoteDto>> Handle(SearchHistoryQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            return new List<ClinicalNoteDto>();
        }

        var notes = await _context.SearchNotes(request.SearchQuery)
            .ToListAsync(cancellationToken);

        return notes.Select(n => new ClinicalNoteDto
        {
            Id = n.Id,
            AppointmentId = n.AppointmentId,
            PatientId = n.PatientId,
            DoctorId = n.DoctorId,
            Subjective = n.Subjective,
            Objective = n.Objective,
            Assessment = n.Assessment,
            Plan = n.Plan,
            TranscriptText = n.TranscriptText,
            CreatedAtUtc = n.CreatedAtUtc,
            UpdatedAtUtc = n.UpdatedAtUtc
        }).ToList();
    }
}
