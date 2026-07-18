using ApexCare.Domain.Enums;

namespace ApexCare.Domain.Entities;

public class Appointment
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public DateTime ScheduledStartUtc { get; set; }
    public DateTime ScheduledEndUtc { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
    public string RoomName { get; set; } = string.Empty;
    
    // Concurrency token for Optimistic Concurrency Control (OCC)
    public int Version { get; set; } = 1;
    
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User? Patient { get; set; }
    public User? Doctor { get; set; }
    public ClinicalNote? ClinicalNote { get; set; }
}
