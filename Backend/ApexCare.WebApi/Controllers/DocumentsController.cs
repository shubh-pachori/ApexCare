using ApexCare.Application.MedicalDocuments.Commands;
using ApexCare.Application.MedicalDocuments.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApexCare.WebApi.Controllers;

public class DocumentsController : ApiControllerBase
{
    // --- Standard HIPAA Secured API Endpoints ---

    [Authorize]
    [HttpGet("patient/{patientId}")]
    public async Task<IActionResult> GetPatientDocs(Guid patientId)
    {
        var result = await Mediator.Send(new GetPatientDocumentsQuery(patientId));
        return Ok(result);
    }

    [Authorize]
    [HttpPost("upload-url")]
    public async Task<IActionResult> GetUploadUrl([FromBody] GetUploadUrlModel model)
    {
        var result = await Mediator.Send(new GetPresignedUploadUrlQuery(model.FileName, model.ContentType));
        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> ConfirmUpload([FromBody] ConfirmUploadCommand command)
    {
        var result = await Mediator.Send(command);
        return CreatedAtAction(nameof(GetPatientDocs), new { patientId = result.PatientId }, result);
    }

    [Authorize]
    [HttpGet("{id}/download-url")]
    public async Task<IActionResult> GetDownloadUrl(Guid id)
    {
        var result = await Mediator.Send(new GetPresignedDownloadUrlQuery(id));
        return Ok(new { DownloadUrl = result });
    }

    // --- Mock S3 Client Local Endpoints ---
    // These endpoints persist files locally to act as a self-contained S3 bucket in developer environments.

    [HttpPost("mock-upload")]
    [DisableRequestSizeLimit]
    public async Task<IActionResult> MockUpload([FromQuery] string s3Key)
    {
        if (Request.Form.Files.Count == 0)
        {
            return BadRequest(new { Message = "No file uploaded." });
        }

        var file = Request.Form.Files[0];
        var mockBucketPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mock_s3_bucket");
        if (!Directory.Exists(mockBucketPath))
        {
            Directory.CreateDirectory(mockBucketPath);
        }

        // Standardize key name for local filesystem safety (prevent directory traversal)
        var localFileName = s3Key.Replace("/", "_").Replace("\\", "_");
        var filePath = Path.Combine(mockBucketPath, localFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Ok(new { Message = "File uploaded to mock S3 successfully." });
    }

    [HttpGet("mock-download")]
    public IActionResult MockDownload([FromQuery] string s3Key)
    {
        var mockBucketPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "mock_s3_bucket");
        var localFileName = s3Key.Replace("/", "_").Replace("\\", "_");
        var filePath = Path.Combine(mockBucketPath, localFileName);

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound(new { Message = "File not found in mock S3." });
        }

        var fileBytes = System.IO.File.ReadAllBytes(filePath);
        // Clean original filename from key prefix
        var originalFileName = s3Key.Contains('_') ? s3Key[(s3Key.IndexOf('_') + 1)..] : "download.dat";

        return File(fileBytes, "application/octet-stream", originalFileName);
    }
}

public class GetUploadUrlModel
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
}
