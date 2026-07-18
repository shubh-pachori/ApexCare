namespace ApexCare.Domain.Entities;

public class MedicalDocument
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public Guid UploadedById { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string S3Key { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User? Patient { get; set; }
    public User? UploadedBy { get; set; }
}
