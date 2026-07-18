using ApexCare.Application.Common.Interfaces;
using MediatR;

namespace ApexCare.Application.MedicalDocuments.Queries;

public record GetPresignedUploadUrlQuery(
    string FileName,
    string ContentType
) : IRequest<PresignedUploadResponse>;

public record PresignedUploadResponse(
    string UploadUrl,
    string S3Key
);

public class GetPresignedUploadUrlQueryHandler : IRequestHandler<GetPresignedUploadUrlQuery, PresignedUploadResponse>
{
    private readonly IAwsService _awsService;

    public GetPresignedUploadUrlQueryHandler(IAwsService awsService)
    {
        _awsService = awsService;
    }

    public async Task<PresignedUploadResponse> Handle(GetPresignedUploadUrlQuery request, CancellationToken cancellationToken)
    {
        var (uploadUrl, s3Key) = await _awsService.GeneratePresignedUploadUrlAsync(request.FileName, request.ContentType);
        return new PresignedUploadResponse(uploadUrl, s3Key);
    }
}
