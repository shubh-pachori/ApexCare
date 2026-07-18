using ApexCare.Application.Common.Interfaces;
using ApexCare.Application.Common.Models;
using ApexCare.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Application.MedicalDocuments.Queries;

public record GetPatientDocumentsQuery(Guid PatientId) : IRequest<List<MedicalDocumentDto>>;

public class GetPatientDocumentsQueryHandler : IRequestHandler<GetPatientDocumentsQuery, List<MedicalDocumentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetPatientDocumentsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<List<MedicalDocumentDto>> Handle(GetPatientDocumentsQuery request, CancellationToken cancellationToken)
    {
        var cognitoSub = _currentUserService.UserId ?? throw new Exception("Unauthorized.");
        var user = await _context.Users.FirstOrDefaultAsync(u => u.CognitoSub == cognitoSub, cancellationToken);
        if (user == null)
        {
            throw new Exception("User profile not found.");
        }

        // Auth check: Patient can only query their own patient ID
        if (user.Role == UserRole.Patient && request.PatientId != user.Id)
        {
            throw new Exception("Unauthorized to view documents of this patient.");
        }

        var docs = await _context.MedicalDocuments
            .Where(d => d.PatientId == request.PatientId)
            .OrderByDescending(d => d.UploadedAtUtc)
            .ToListAsync(cancellationToken);

        return docs.Select(d => new MedicalDocumentDto
        {
            Id = d.Id,
            PatientId = d.PatientId,
            FileName = d.FileName,
            S3Key = d.S3Key,
            ContentType = d.ContentType,
            UploadedAtUtc = d.UploadedAtUtc
        }).ToList();
    }
}
