using G_NET_84_EF03.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_NET_84_EF03.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(c => c.Description)
               .IsRequired(false)
               .HasMaxLength(500);

        builder.HasOne(c => c.ParentCategory)
               .WithMany(c => c.SubCategories)
               .HasForeignKey(c => c.ParentCategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            // Level 1 (top-level, no parent)
            new Category { Id = 1, Name = "Programming", Description = "All programming courses", ParentCategoryId = null },
            new Category { Id = 5, Name = "Design", Description = "Design and creativity", ParentCategoryId = null },

            // Level 2
            new Category { Id = 2, Name = "Backend", Description = "Server-side development", ParentCategoryId = 1 },
            new Category { Id = 4, Name = "Frontend", Description = "Client-side development", ParentCategoryId = 1 },

            // Level 3
            new Category { Id = 3, Name = "ASP.NET", Description = "Web development with ASP.NET", ParentCategoryId = 2 });
    }
}