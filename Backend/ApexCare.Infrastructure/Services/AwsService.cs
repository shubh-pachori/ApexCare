using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Amazon.BedrockRuntime;
using Amazon.BedrockRuntime.Model;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.TranscribeService;
using Amazon.TranscribeService.Model;
using ApexCare.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace ApexCare.Infrastructure.Services;

public class AwsService : IAwsService
{
    private readonly IConfiguration _configuration;
    private readonly bool _useMock;
    private readonly string _bucketName;
    private readonly string _mockStoragePath;

    public AwsService(IConfiguration configuration)
    {
        _configuration = configuration;
        _useMock = configuration.GetValue<bool>("Aws:UseMockAws", true);
        _bucketName = configuration["Aws:S3BucketName"] ?? "apexcare-documents";
        
        // Setup local mock S3 storage path inside the workspace
        _mockStoragePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mock_s3_bucket");
        if (_useMock && !Directory.Exists(_mockStoragePath))
        {
            Directory.CreateDirectory(_mockStoragePath);
        }
    }

    public async Task<(string uploadUrl, string s3Key)> GeneratePresignedUploadUrlAsync(string fileName, string contentType)
    {
        var s3Key = $"uploads/{Guid.NewGuid()}_{fileName}";

        if (_useMock)
        {
            // Point to a local Web API endpoint that will handle mock upload
            var mockUploadUrl = $"http://localhost:5000/api/documents/mock-upload?s3Key={s3Key}";
            return (mockUploadUrl, s3Key);
        }

        using var s3Client = new AmazonS3Client();
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = s3Key,
            Verb = HttpVerb.PUT,
            ContentType = contentType,
            Expires = DateTime.UtcNow.AddMinutes(15)
        };

        var url = await s3Client.GetPreSignedURLAsync(request);
        return (url, s3Key);
    }

    public async Task<string> GeneratePresignedDownloadUrlAsync(string s3Key, string fileName)
    {
        if (_useMock)
        {
            // Point to a local Web API endpoint that will serve the file
            return $"http://localhost:5000/api/documents/mock-download?s3Key={s3Key}";
        }

        using var s3Client = new AmazonS3Client();
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = s3Key,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.AddMinutes(15),
            ResponseHeaderOverrides = new ResponseHeaderOverrides
            {
                ContentDisposition = $"attachment; filename=\"{fileName}\""
            }
        };

        return await s3Client.GetPreSignedURLAsync(request);
    }

    public async Task<string> StartTranscriptionJobAsync(string s3Key)
    {
        if (_useMock)
        {
            await Task.Delay(1500); // Simulate network lag
            return "Doctor: Hello, how can I help you today? " +
                   "Patient: I have been experiencing some mild headaches and fatigue for the past week. " +
                   "Doctor: Let's check your history. Any vision changes or nausea? " +
                   "Patient: No, just general exhaustion and feeling sluggish. " +
                   "Doctor: I recommend you get at least 8 hours of sleep, stay hydrated, and check your blood pressure. I will note down this plan. " +
                   "Patient: Thank you, Doctor.";
        }

        using var transcribeClient = new AmazonTranscribeServiceClient();
        var jobName = $"Transcribe_{Guid.NewGuid():N}";
        var audioUrl = $"s3://{_bucketName}/{s3Key}";

        var request = new StartTranscriptionJobRequest
        {
            TranscriptionJobName = jobName,
            LanguageCode = LanguageCode.EnUS,
            MediaFormat = MediaFormat.Mp3,
            Media = new Media { MediaFileUri = audioUrl }
        };

        var response = await transcribeClient.StartTranscriptionJobAsync(request);
        
        // Wait and poll for completion (in production, use Lambda event-driven triggers; this is direct synchronous polling for implementation ease)
        var status = response.TranscriptionJob.TranscriptionJobStatus;
        while (status == TranscriptionJobStatus.IN_PROGRESS)
        {
            await Task.Delay(2000);
            var checkResponse = await transcribeClient.GetTranscriptionJobAsync(new GetTranscriptionJobRequest { TranscriptionJobName = jobName });
            status = checkResponse.TranscriptionJob.TranscriptionJobStatus;
            if (status == TranscriptionJobStatus.COMPLETED)
            {
                // Retrieve transcript file
                using var httpClient = new HttpClient();
                var transcriptJson = await httpClient.GetStringAsync(checkResponse.TranscriptionJob.Transcript.TranscriptFileUri);
                var doc = JsonNode.Parse(transcriptJson);
                return doc?["results"]?["transcripts"]?[0]?["transcript"]?.ToString() ?? string.Empty;
            }
            if (status == TranscriptionJobStatus.FAILED)
            {
                throw new Exception("AWS Transcribe job failed.");
            }
        }

        return string.Empty;
    }

    public async Task<string> GenerateSoapNoteFromTranscriptAsync(string transcriptText)
    {
        if (_useMock)
        {
            await Task.Delay(1500); // Simulate network lag
            return @"[SUBJECTIVE]
Patient reports experiencing mild headaches and fatigue for the past week. Denies associated symptoms such as vision changes or nausea.

[OBJECTIVE]
Patient appears tired but oriented. Vitals were not recorded virtually, but patient reports feeling sluggish.

[ASSESSMENT]
Tension headaches and mild fatigue, likely secondary to exhaustion or lack of sleep.

[PLAN]
1. Sleep hygiene: target at least 8 hours of sleep per night.
2. Hydration: increase fluid intake.
3. Vitals: monitor blood pressure daily.
4. Follow up in 1 week if headaches persist or worsen.";
        }

        using var bedrockClient = new AmazonBedrockRuntimeClient();
        var modelId = _configuration.GetValue<string>("Aws:BedrockModelId", "anthropic.claude-3-haiku-20240307-v1:0");

        var prompt = $"System: You are an expert clinical assistant. Format the following medical transcription text into a standard clinical SOAP note template. Wrap sections in [SUBJECTIVE], [OBJECTIVE], [ASSESSMENT], and [PLAN] tags.\n\nTranscript:\n{transcriptText}";
        
        var requestBody = new
        {
            anthropic_version = "bedrock-2023-05-31",
            max_tokens = 1000,
            messages = new[]
            {
                new { role = "user", content = prompt }
            }
        };

        var request = new InvokeModelRequest
        {
            ModelId = modelId,
            ContentType = "application/json",
            Accept = "application/json",
            Body = new MemoryStream(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(requestBody)))
        };

        var response = await bedrockClient.InvokeModelAsync(request);
        using var reader = new StreamReader(response.Body);
        var responseJson = await reader.ReadToEndAsync();
        var doc = JsonNode.Parse(responseJson);
        return doc?["content"]?[0]?["text"]?.ToString() ?? string.Empty;
    }
}
