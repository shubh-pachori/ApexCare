using ApexCare.Domain.Enums;

namespace ApexCare.Application.Common.Models;

public class AppointmentDto
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public Guid DoctorId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime ScheduledStartUtc { get; set; }
    public DateTime ScheduledEndUtc { get; set; }
    public AppointmentStatus Status { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public int Version { get; set; }
}
