using ApexCare.Application.Common.Interfaces;
using ApexCare.Application.Common.Models;
using ApexCare.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Application.MedicalDocuments.Commands;

public record ConfirmUploadCommand(
    Guid PatientId,
    string FileName,
    string S3Key,
    string ContentType
) : IRequest<MedicalDocumentDto>;

public class ConfirmUploadCommandHandler : IRequestHandler<ConfirmUploadCommand, MedicalDocumentDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public ConfirmUploadCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<MedicalDocumentDto> Handle(ConfirmUploadCommand request, CancellationToken cancellationToken)
    {
        var cognitoSub = _currentUserService.UserId ?? throw new Exception("Unauthorized.");
        var uploader = await _context.Users.FirstOrDefaultAsync(u => u.CognitoSub == cognitoSub, cancellationToken);
        if (uploader == null)
        {
            throw new Exception("Uploader profile not found.");
        }

        var document = new MedicalDocument
        {
            Id = Guid.NewGuid(),
            PatientId = request.PatientId,
            UploadedById = uploader.Id,
            FileName = request.FileName,
            S3Key = request.S3Key,
            ContentType = request.ContentType,
            UploadedAtUtc = DateTime.UtcNow
        };

        _context.MedicalDocuments.Add(document);
        await _context.SaveChangesAsync(cancellationToken);

        return new MedicalDocumentDto
        {
            Id = document.Id,
            PatientId = document.PatientId,
            FileName = document.FileName,
            S3Key = document.S3Key,
            ContentType = document.ContentType,
            UploadedAtUtc = document.UploadedAtUtc
        };
    }
}
