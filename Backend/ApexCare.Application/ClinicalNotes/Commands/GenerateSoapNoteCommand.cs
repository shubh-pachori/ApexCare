using ApexCare.Application.Common.Interfaces;
using ApexCare.Application.Common.Models;
using ApexCare.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Application.ClinicalNotes.Commands;

public record GenerateSoapNoteCommand(
    Guid AppointmentId,
    string AudioS3Key
) : IRequest<ClinicalNoteDto>;

public class GenerateSoapNoteCommandHandler : IRequestHandler<GenerateSoapNoteCommand, ClinicalNoteDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAwsService _awsService;
    private readonly ISignalRService _signalRService;

    public GenerateSoapNoteCommandHandler(
        IApplicationDbContext context, 
        ICurrentUserService currentUserService,
        IAwsService awsService,
        ISignalRService signalRService)
    {
        _context = context;
        _currentUserService = currentUserService;
        _awsService = awsService;
        _signalRService = signalRService;
    }

    public async Task<ClinicalNoteDto> Handle(GenerateSoapNoteCommand request, CancellationToken cancellationToken)
    {
        var cognitoSub = _currentUserService.UserId ?? throw new Exception("Unauthorized.");
        var user = await _context.Users.FirstOrDefaultAsync(u => u.CognitoSub == cognitoSub, cancellationToken);
        
        if (user == null || user.Role != UserRole.Doctor)
        {
            throw new Exception("Only doctors can trigger AI summarizations.");
        }

        var note = await _context.ClinicalNotes
            .FirstOrDefaultAsync(n => n.AppointmentId == request.AppointmentId, cancellationToken);

        if (note == null)
        {
            throw new Exception("Clinical note record not found.");
        }

        // 1. Get raw text transcript via AWS Transcribe
        var transcript = await _awsService.StartTranscriptionJobAsync(request.AudioS3Key);

        // 2. Format a clinical note structure using AWS Bedrock
        var soapContent = await _awsService.GenerateSoapNoteFromTranscriptAsync(transcript);

        // 3. Parse SOAP Content (Simple marker parser)
        note.TranscriptText = transcript;
        note.Subjective = ParseSection(soapContent, "SUBJECTIVE");
        note.Objective = ParseSection(soapContent, "OBJECTIVE");
        note.Assessment = ParseSection(soapContent, "ASSESSMENT");
        note.Plan = ParseSection(soapContent, "PLAN");
        note.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // 4. Broadcast note updates to the room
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

    private string ParseSection(string content, string sectionName)
    {
        var tagStart = $"[{sectionName}]";
        var startIndex = content.IndexOf(tagStart, StringComparison.OrdinalIgnoreCase);
        if (startIndex == -1) return string.Empty;

        startIndex += tagStart.Length;
        
        // Find next tag start
        var nextIndex = content.IndexOf("[", startIndex, StringComparison.Ordinal);
        if (nextIndex == -1)
        {
            return content[startIndex..].Trim();
        }
        
        return content[startIndex..nextIndex].Trim();
    }
}
