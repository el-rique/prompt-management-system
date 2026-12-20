using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptManagement.Api.Models;

namespace PromptManagement.Api.Data.Configurations;

public class PromptCategoryConfiguration : IEntityTypeConfiguration<PromptCategory>
{
    public void Configure(EntityTypeBuilder<PromptCategory> builder)
    {
        builder.ToTable("PromptCategories");

        builder.HasKey(category => category.Id);

        builder.Property(category => category.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(category => category.Slug)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(category => category.Description)
            .HasMaxLength(500);

        builder.Property(category => category.CreatedAtUtc)
            .IsRequired();

        builder.Property(category => category.UpdatedAtUtc)
            .IsRequired();

        builder.HasIndex(category => category.Slug)
            .IsUnique();

        builder.Property<string>("NormalizedName")
            .HasComputedColumnSql("lower(btrim(\"Name\"))", stored: true);

        builder.HasIndex("NormalizedName")
            .IsUnique();

        builder.HasMany(category => category.Prompts)
            .WithOne(prompt => prompt.Category)
            .HasForeignKey(prompt => prompt.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
