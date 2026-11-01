using G_NET_84_EF03.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET_84_EF03.Configurations;

public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.FullName)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(i => i.Email)
               .IsRequired()
               .HasMaxLength(200);

        builder.HasIndex(i => i.Email).IsUnique();

        builder.Property(i => i.Bio)
               .IsRequired(false)
               .HasMaxLength(1000);

        builder.Property(i => i.JoinedDate)
               .IsRequired();

        // Seed data (the primary key must be set manually)
        builder.HasData(
            new Instructor
            {
                Id = 1,
                FullName = "Ahmed Hassan",
                Email = "ahmed.hassan@learn.com",
                Bio = "Senior .NET developer with 10 years of experience.",
                JoinedDate = new DateTime(2024, 1, 15)
            },
            new Instructor
            {
                Id = 2,
                FullName = "Mona Ibrahim",
                Email = "mona.ibrahim@learn.com",
                Bio = "Front-end engineer and JavaScript trainer.",
                JoinedDate = new DateTime(2024, 6, 1)
            },
            new Instructor
            {
                Id = 3,
                FullName = "Omar Khaled",
                Email = "omar.khaled@learn.com",
                Bio = null,
                JoinedDate = new DateTime(2025, 3, 10)
            });
    }
}