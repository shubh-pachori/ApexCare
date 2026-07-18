using ApexCare.Application.Common.Interfaces;
using ApexCare.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Application.MedicalDocuments.Queries;

public record GetPresignedDownloadUrlQuery(Guid DocumentId) : IRequest<string>;

public class GetPresignedDownloadUrlQueryHandler : IRequestHandler<GetPresignedDownloadUrlQuery, string>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAwsService _awsService;

    public GetPresignedDownloadUrlQueryHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IAwsService awsService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _awsService = awsService;
    }

    public async Task<string> Handle(GetPresignedDownloadUrlQuery request, CancellationToken cancellationToken)
    {
        var cognitoSub = _currentUserService.UserId ?? throw new Exception("Unauthorized.");
        var user = await _context.Users.FirstOrDefaultAsync(u => u.CognitoSub == cognitoSub, cancellationToken);
        if (user == null)
        {
            throw new Exception("User profile not found.");
        }

        var document = await _context.MedicalDocuments.FirstOrDefaultAsync(d => d.Id == request.DocumentId, cancellationToken);
        if (document == null)
        {
            throw new Exception("Document not found.");
        }

        // Authorize access: Patient can only view their own files, Doctors can view any files
        if (user.Role == UserRole.Patient && document.PatientId != user.Id)
        {
            throw new Exception("Unauthorized to view this document.");
        }

        var downloadUrl = await _awsService.GeneratePresignedDownloadUrlAsync(document.S3Key, document.FileName);
        return downloadUrl;
    }
}
