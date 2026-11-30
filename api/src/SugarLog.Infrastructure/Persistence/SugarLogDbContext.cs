using Microsoft.EntityFrameworkCore;
using SugarLog.Domain.Entities;

namespace SugarLog.Infrastructure.Persistence;

public sealed class SugarLogDbContext : DbContext
{

    public SugarLogDbContext(
        DbContextOptions<SugarLogDbContext> options)
        : base(options)
    {

    }

    public DbSet<User> Users => Set<User>();
    public DbSet<GlucoseReading> Readings => Set<GlucoseReading>();
    public DbSet<UserIdentity> UserIdentities => Set<UserIdentity>();
    public DbSet<PatientProfile> PatientProfiles => Set<PatientProfile>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserIdentity>(entity =>
        {
            entity.HasKey(identity => identity.Id);

            entity.Property(identity => identity.Issuer)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(identity => identity.Subject)
                .IsRequired()
                .HasMaxLength(500);

            entity.HasIndex(identity => new
            {
                identity.Issuer,
                identity.Subject
            })
                .IsUnique();

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(identity => identity.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PatientProfile>(entity =>
        {
            entity.HasKey(profile => profile.Id);

            entity.Property(profile => profile.DisplayName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(profile => profile.DateOfBirth)
                .HasColumnType("date");

            // For the MVP, each patient account owns one patient profile.
            entity.HasIndex(profile => profile.OwnerUserId)
                .IsUnique();

            entity.HasOne<User>()
                .WithMany()
                .HasForeignKey(profile => profile.OwnerUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<GlucoseReading>(entity =>
        {
            entity.HasKey(reading => reading.Id);

            entity.HasIndex(reading => new
            {
                reading.PatientProfileId,
                reading.ClientReadingId
            })
                .IsUnique();

            entity.HasOne<PatientProfile>()
                .WithMany()
                .HasForeignKey(reading => reading.PatientProfileId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
