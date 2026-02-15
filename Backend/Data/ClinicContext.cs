using Microsoft.EntityFrameworkCore;
using Backend.Models;
using Backend.Services;

namespace Backend.Data;

public class ClinicContext(DbContextOptions<ClinicContext> options, ICurrentContext context) : DbContext(options)
{
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Global Query Filters: mandatory data isolation
        mb.Entity<Patient>().HasQueryFilter(p => p.TenantId == context.TenantId);
        mb.Entity<Branch>().HasQueryFilter(b => b.TenantId == context.TenantId);
        mb.Entity<Appointment>().HasQueryFilter(a => a.TenantId == context.TenantId);

        mb.Entity<Patient>().HasIndex(p => new { p.TenantId, p.Phone }).IsUnique();
               
        mb.Entity<Appointment>()
            .HasIndex(a => new { a.TenantId, a.PatientId, a.BranchId, a.StartAt })
            .IsUnique();
    }
}