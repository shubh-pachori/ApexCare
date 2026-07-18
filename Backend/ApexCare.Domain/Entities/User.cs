using ApexCare.Domain.Enums;

namespace ApexCare.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string CognitoSub { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string Timezone { get; set; } = "UTC";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Appointment> PatientAppointments { get; set; } = new List<Appointment>();
    public ICollection<Appointment> DoctorAppointments { get; set; } = new List<Appointment>();
    public ICollection<MedicalDocument> UploadedDocuments { get; set; } = new List<MedicalDocument>();
}
