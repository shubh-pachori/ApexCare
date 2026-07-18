using ApexCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApexCare.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Appointment> Appointments { get; }
    DbSet<ClinicalNote> ClinicalNotes { get; }
    DbSet<MedicalDocument> MedicalDocuments { get; }

    IQueryable<ClinicalNote> SearchNotes(string searchQuery);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
