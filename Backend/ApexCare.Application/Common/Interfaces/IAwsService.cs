namespace ApexCare.Application.Common.Interfaces;

public interface IAwsService
{
    Task<(string uploadUrl, string s3Key)> GeneratePresignedUploadUrlAsync(string fileName, string contentType);
    Task<string> GeneratePresignedDownloadUrlAsync(string s3Key, string fileName);
    Task<string> StartTranscriptionJobAsync(string s3Key);
    Task<string> GenerateSoapNoteFromTranscriptAsync(string transcriptText);
}
