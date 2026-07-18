namespace ApexCare.Domain.Entities;

public class ClinicalNote
{
    public Guid Id { get; set; }
    public Guid AppointmentId { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }

    // SOAP Structured Clinical Fields
    public string Subjective { get; set; } = string.Empty;
    public string Objective { get; set; } = string.Empty;
    public string Assessment { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;

    // Full consultation raw text transcription
    public string TranscriptText { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Appointment? Appointment { get; set; }
    public User? Patient { get; set; }
    public User? Doctor { get; set; }
}
