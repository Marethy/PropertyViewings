using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyViewings.Domain.Entities;

namespace PropertyViewings.Infrastructure.Data.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.ToTable("Properties");

        builder.HasData(
            new Property { Id = 1, Name = "Sunset Villa", Address = "42 Sunset Blvd, London, SW1A 1AA" },
            new Property { Id = 2, Name = "The Old Rectory", Address = "18 Church Lane, Manchester, M1 2AB" },
            new Property { Id = 3, Name = "Harbour View", Address = "7 Docklands Way, Bristol, BS1 4RB" },
            new Property { Id = 4, Name = "Maple House", Address = "31 Maple Street, Birmingham, B1 1BB" },
            new Property { Id = 5, Name = "The Coach House", Address = "5 Stables Yard, Edinburgh, EH1 1YZ" },
            new Property { Id = 6, Name = "Riverside Loft", Address = "12 Mill Lane, Leeds, LS1 5DL" },
            new Property { Id = 7, Name = "Orchard Cottage", Address = "9 Blossom Road, Oxford, OX1 2AB" },
            new Property { Id = 8, Name = "The Mews", Address = "3 Cobblestone Court, Bath, BA1 1LZ" },
            new Property { Id = 9, Name = "Highfield Manor", Address = "88 Manor Drive, Nottingham, NG1 6HF" },
            new Property { Id = 10, Name = "The Gatehouse", Address = "1 Estate Road, York, YO1 9WX" }
        );
    }
}
