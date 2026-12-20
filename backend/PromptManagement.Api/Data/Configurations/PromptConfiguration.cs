using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptManagement.Api.Models;

namespace PromptManagement.Api.Data.Configurations;

public class PromptConfiguration : IEntityTypeConfiguration<Prompt>
{
    public void Configure(EntityTypeBuilder<Prompt> builder)
    {
        builder.ToTable("Prompts");

        builder.HasKey(prompt => prompt.Id);

        builder.Property(prompt => prompt.CategoryId)
            .IsRequired();

        builder.Property(prompt => prompt.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(prompt => prompt.Description)
            .HasMaxLength(1000);

        builder.Property(prompt => prompt.CreatedAtUtc)
            .IsRequired();

        builder.Property(prompt => prompt.UpdatedAtUtc)
            .IsRequired();

        builder.Property(prompt => prompt.IsDeleted)
            .IsRequired();

        builder.Property(prompt => prompt.DeletedAtUtc);

        builder.HasIndex(prompt => prompt.CategoryId);

        builder.HasQueryFilter(prompt => !prompt.IsDeleted);

        builder.HasMany(prompt => prompt.Versions)
            .WithOne(version => version.Prompt)
            .HasForeignKey(version => version.PromptId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
