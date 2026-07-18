using ApexCare.Domain.Entities;
using ApexCare.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Infrastructure.Persistence;

public static class ApplicationDbContextSeed
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        // 1. Ensure the database is created and schema created fresh
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        // 2. Setup PostgreSQL Full-Text Search column and GIN index if they do not exist
        // Note: EF Core Migrations don't natively generate the GIN tsvector stored columns nicely, so we run SQL commands.
        await context.Database.ExecuteSqlRawAsync(@"
            ALTER TABLE ""ClinicalNotes"" 
            ADD COLUMN IF NOT EXISTS ""SearchVector"" tsvector 
            GENERATED ALWAYS AS (
                to_tsvector('english', 
                    coalesce(""Subjective"", '') || ' ' || 
                    coalesce(""Objective"", '') || ' ' || 
                    coalesce(""Assessment"", '') || ' ' || 
                    coalesce(""Plan"", '')
                )
            ) STORED;
        ");

        await context.Database.ExecuteSqlRawAsync(@"
            CREATE INDEX IF NOT EXISTS ""IX_ClinicalNotes_SearchVector"" 
            ON ""ClinicalNotes"" USING GIN (""SearchVector"");
        ");

        // 3. Seed Users
        if (!await context.Users.AnyAsync())
        {
            var doctor = new User
            {
                Id = Guid.Parse("d0c00000-0000-0000-0000-000000000001"),
                CognitoSub = "doctor-1",
                Email = "doctor@apexcare.com",
                FullName = "Dr. Jane Smith",
                Role = UserRole.Doctor,
                Timezone = "America/New_York",
                CreatedAtUtc = DateTime.UtcNow
            };

            var patient = new User
            {
                Id = Guid.Parse("fa000000-0000-0000-0000-000000000001"),
                CognitoSub = "patient-1",
                Email = "patient@apexcare.com",
                FullName = "John Doe",
                Role = UserRole.Patient,
                Timezone = "America/New_York",
                CreatedAtUtc = DateTime.UtcNow
            };

            context.Users.AddRange(doctor, patient);
            await context.SaveChangesAsync();

            // Seed a sample past appointment with historical clinical notes to test full-text search
            var appointment = new Appointment
            {
                Id = Guid.Parse("a0000000-0000-0000-0000-000000000001"),
                PatientId = patient.Id,
                DoctorId = doctor.Id,
                ScheduledStartUtc = DateTime.UtcNow.AddDays(-2),
                ScheduledEndUtc = DateTime.UtcNow.AddDays(-2).AddMinutes(30),
                Status = AppointmentStatus.Completed,
                RoomName = "room-seed-1",
                Version = 1
            };

            var clinicalNote = new ClinicalNote
            {
                Id = Guid.NewGuid(),
                AppointmentId = appointment.Id,
                PatientId = patient.Id,
                DoctorId = doctor.Id,
                Subjective = "Patient reports mild chest congestion and dry cough for 3 days. Denies shortness of breath.",
                Objective = "Lungs: clear to auscultation. Temperature: 98.6 F. Heart rate: 72 bpm.",
                Assessment = "Acute bronchitis. Congestion is resolving, symptoms are mild.",
                Plan = "Drink plenty of fluids. Take over-the-counter cough suppressant. Rest. Follow up if symptoms worsen.",
                TranscriptText = "Patient: Hello Doctor. Doctor: Hello, how can I help? Patient: I have had a dry cough. Doctor: Let me listen to your breathing. Lungs sound clear. Rest and drink fluids."
            };

            context.Appointments.Add(appointment);
            context.ClinicalNotes.Add(clinicalNote);
            await context.SaveChangesAsync();
        }
    }
}
