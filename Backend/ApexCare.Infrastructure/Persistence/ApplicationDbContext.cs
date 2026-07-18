using ApexCare.Application.Common.Interfaces;
using ApexCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<ClinicalNote> ClinicalNotes => Set<ClinicalNote>();
    public DbSet<MedicalDocument> MedicalDocuments => Set<MedicalDocument>();

    public IQueryable<ClinicalNote> SearchNotes(string searchQuery)
    {
        // Leverage PostgreSQL Full-Text Search tsvector & GIN index
        return ClinicalNotes.FromSqlRaw(
            "SELECT * FROM \"ClinicalNotes\" WHERE \"SearchVector\" @@ plainto_tsquery('english', {0})", 
            searchQuery);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Appointment>())
        {
            if (entry.State == EntityState.Modified)
            {
                // Increment version token automatically on modification to enforce OCC
                entry.Entity.Version++;
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.CognitoSub).IsUnique();
        });

        // Configure Appointment
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(a => a.Id);
            
            // Set Version as the Concurrency Token
            entity.Property(a => a.Version)
                .IsConcurrencyToken();

            entity.HasOne(a => a.Patient)
                .WithMany(u => u.PatientAppointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Doctor)
                .WithMany(u => u.DoctorAppointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure ClinicalNote
        modelBuilder.Entity<ClinicalNote>(entity =>
        {
            entity.HasKey(c => c.Id);
            
            entity.HasOne(c => c.Appointment)
                .WithOne(a => a.ClinicalNote)
                .HasForeignKey<ClinicalNote>(c => c.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.Patient)
                .WithMany()
                .HasForeignKey(c => c.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Doctor)
                .WithMany()
                .HasForeignKey(c => c.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure MedicalDocument
        modelBuilder.Entity<MedicalDocument>(entity =>
        {
            entity.HasKey(d => d.Id);

            entity.HasOne(d => d.Patient)
                .WithMany()
                .HasForeignKey(d => d.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.UploadedBy)
                .WithMany(u => u.UploadedDocuments)
                .HasForeignKey(d => d.UploadedById)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
