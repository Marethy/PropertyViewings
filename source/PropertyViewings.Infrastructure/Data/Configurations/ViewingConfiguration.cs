using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyViewings.Domain.Entities;

namespace PropertyViewings.Infrastructure.Data.Configurations;

public class ViewingConfiguration : IEntityTypeConfiguration<Viewing>
{
    public void Configure(EntityTypeBuilder<Viewing> builder)
    {
        builder.HasKey(v => v.Id);

        builder.Property(v => v.UserId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(v => v.StartTime).IsRequired();
        builder.Property(v => v.EndTime).IsRequired();
        builder.Property(v => v.CreatedDate).IsRequired();

        builder.HasOne(v => v.Property)
            .WithMany()
            .HasForeignKey(v => v.PropertyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(v => new { v.PropertyId, v.StartTime })
            .IsUnique()
            .HasDatabaseName("IX_Viewings_PropertyId_StartTime");

        builder.ToTable("Viewings");

        builder.HasData(
            new Viewing { Id = 1,  PropertyId = 1,  UserId = "user-001", StartTime = new DateTime(2025, 6, 2,  9,  0, 0, DateTimeKind.Utc), EndTime = new DateTime(2025, 6, 2,  9, 30, 0, DateTimeKind.Utc), CreatedDate = new DateTime(2025, 5, 20, 10, 0, 0, DateTimeKind.Utc) },
            new Viewing { Id = 2,  PropertyId = 1,  UserId = "user-002", StartTime = new DateTime(2025, 6, 2, 11,  0, 0, DateTimeKind.Utc), EndTime = new DateTime(2025, 6, 2, 11, 30, 0, DateTimeKind.Utc), CreatedDate = new DateTime(2025, 5, 21,  9, 0, 0, DateTimeKind.Utc) },
            new Viewing { Id = 3,  PropertyId = 2,  UserId = "user-003", StartTime = new DateTime(2025, 6, 3, 10,  0, 0, DateTimeKind.Utc), EndTime = new DateTime(2025, 6, 3, 10, 30, 0, DateTimeKind.Utc), CreatedDate = new DateTime(2025, 5, 22, 11, 0, 0, DateTimeKind.Utc) },
            new Viewing { Id = 4,  PropertyId = 2,  UserId = "user-004", StartTime = new DateTime(2025, 6, 3, 14, 30, 0, DateTimeKind.Utc), EndTime = new DateTime(2025, 6, 3, 15,  0, 0, DateTimeKind.Utc), CreatedDate = new DateTime(2025, 5, 22, 14, 0, 0, DateTimeKind.Utc) },
            new Viewing { Id = 5,  PropertyId = 3,  UserId = "user-005", StartTime = new DateTime(2025, 6, 4, 13,  0, 0, DateTimeKind.Utc), EndTime = new DateTime(2025, 6, 4, 13, 30, 0, DateTimeKind.Utc), CreatedDate = new DateTime(2025, 5, 23,  8, 0, 0, DateTimeKind.Utc) },
            new Viewing { Id = 6,  PropertyId = 4,  UserId = "user-006", StartTime = new DateTime(2025, 6, 5, 15, 30, 0, DateTimeKind.Utc), EndTime = new DateTime(2025, 6, 5, 16,  0, 0, DateTimeKind.Utc), CreatedDate = new DateTime(2025, 5, 24, 12, 0, 0, DateTimeKind.Utc) },
            new Viewing { Id = 7,  PropertyId = 5,  UserId = "user-007", StartTime = new DateTime(2025, 6, 6,  9, 30, 0, DateTimeKind.Utc), EndTime = new DateTime(2025, 6, 6, 10,  0, 0, DateTimeKind.Utc), CreatedDate = new DateTime(2025, 5, 25, 15, 0, 0, DateTimeKind.Utc) },
            new Viewing { Id = 8,  PropertyId = 6,  UserId = "user-008", StartTime = new DateTime(2025, 6, 9, 12,  0, 0, DateTimeKind.Utc), EndTime = new DateTime(2025, 6, 9, 12, 30, 0, DateTimeKind.Utc), CreatedDate = new DateTime(2025, 5, 26, 16, 0, 0, DateTimeKind.Utc) },
            new Viewing { Id = 9,  PropertyId = 8,  UserId = "user-009", StartTime = new DateTime(2025, 6, 10, 16,  0, 0, DateTimeKind.Utc), EndTime = new DateTime(2025, 6, 10, 16, 30, 0, DateTimeKind.Utc), CreatedDate = new DateTime(2025, 5, 27, 10, 0, 0, DateTimeKind.Utc) },
            new Viewing { Id = 10, PropertyId = 10, UserId = "user-010", StartTime = new DateTime(2025, 6, 11, 19, 30, 0, DateTimeKind.Utc), EndTime = new DateTime(2025, 6, 11, 20,  0, 0, DateTimeKind.Utc), CreatedDate = new DateTime(2025, 5, 28,  9, 0, 0, DateTimeKind.Utc) }
        );
    }
}
