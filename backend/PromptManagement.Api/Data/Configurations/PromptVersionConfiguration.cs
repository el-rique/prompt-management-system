using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PromptManagement.Api.Models;

namespace PromptManagement.Api.Data.Configurations;

public class PromptVersionConfiguration : IEntityTypeConfiguration<PromptVersion>
{
    public void Configure(EntityTypeBuilder<PromptVersion> builder)
    {
        builder.ToTable("PromptVersions");

        builder.HasKey(version => version.Id);

        builder.Property(version => version.PromptId)
            .IsRequired();

        builder.Property(version => version.VersionNumber)
            .IsRequired();

        builder.Property(version => version.Content)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(version => version.ExtractedVariables)
            .IsRequired()
            .HasField("_extractedVariables")
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnType("text[]");

        builder.Property(version => version.IsCurrent)
            .IsRequired();

        builder.Property(version => version.CreatedAtUtc)
            .IsRequired();

        builder.Property(version => version.CreatedBy)
            .HasMaxLength(100);

        builder.Property(version => version.ChangeNote)
            .HasMaxLength(500);

        builder.HasIndex(version => new { version.PromptId, version.VersionNumber })
            .IsUnique();

        builder.HasIndex(version => version.PromptId)
            .IsUnique()
            .HasFilter("\"IsCurrent\" = TRUE");

        builder.ToTable(table =>
            table.HasCheckConstraint(
                "CK_PromptVersions_VersionNumber_Positive",
                "\"VersionNumber\" > 0"));
    }
}
