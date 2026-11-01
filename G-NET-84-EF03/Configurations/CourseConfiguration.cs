using G_NET_84_EF03.Entities;
using G_NET_84_EF03.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET_84_EF03.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(c => c.Description)
               .IsRequired(false)
               .HasMaxLength(2000);

        builder.Property(c => c.Price)
               .IsRequired()
               .HasPrecision(10, 2);

        builder.Property(c => c.Level)
               .IsRequired()
               .HasConversion<string>()
               .HasMaxLength(20);

        builder.Property(c => c.IsPublished)
               .IsRequired();

        builder.Property(c => c.PublishedDate)
               .IsRequired(false);

        // One-to-Many: Instructor -> Courses
        builder.HasOne(c => c.Instructor)
               .WithMany(i => i.Courses)
               .HasForeignKey(c => c.InstructorId)
               .OnDelete(DeleteBehavior.Restrict);

        // One-to-Many: Category -> Courses
        builder.HasOne(c => c.Category)
               .WithMany(cat => cat.Courses)
               .HasForeignKey(c => c.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        // Seed data: 6 courses (mixed published / unpublished)
        builder.HasData(
            new Course
            {
                Id = 1,
                Title = "ASP.NET Core Fundamentals",
                Description = "Build your first web app with ASP.NET Core.",
                Price = 49.99m,
                Level = CourseLevel.Beginner,
                IsPublished = true,
                PublishedDate = new DateTime(2026, 1, 10),
                InstructorId = 1,
                CategoryId = 3
            },
            new Course
            {
                Id = 2,
                Title = "Advanced EF Core",
                Description = "Deep dive into EF Core, performance and design.",
                Price = 79.99m,
                Level = CourseLevel.Advanced,
                IsPublished = true,
                PublishedDate = new DateTime(2026, 2, 15),
                InstructorId = 1,
                CategoryId = 3
            },
            new Course
            {
                Id = 3,
                Title = "Modern JavaScript",
                Description = "ES6+ features and best practices.",
                Price = 59.99m,
                Level = CourseLevel.Intermediate,
                IsPublished = true,
                PublishedDate = new DateTime(2026, 3, 1),
                InstructorId = 2,
                CategoryId = 4
            },
            new Course
            {
                Id = 4,
                Title = "React for Beginners",
                Description = "Start building UIs with React.",
                Price = 39.99m,
                Level = CourseLevel.Beginner,
                IsPublished = false,
                PublishedDate = null,
                InstructorId = 2,
                CategoryId = 4
            },
            new Course
            {
                Id = 5,
                Title = "UI/UX Design Basics",
                Description = "Learn the principles of good design.",
                Price = 29.99m,
                Level = CourseLevel.Beginner,
                IsPublished = true,
                PublishedDate = new DateTime(2026, 4, 20),
                InstructorId = 3,
                CategoryId = 5
            },
            new Course
            {
                Id = 6,
                Title = "Building REST APIs",
                Description = "Design and build clean REST APIs.",
                Price = 69.99m,
                Level = CourseLevel.Intermediate,
                IsPublished = false,
                PublishedDate = null,
                InstructorId = 3,
                CategoryId = 2
            });
    }
}