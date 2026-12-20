using Microsoft.EntityFrameworkCore;
using PromptManagement.Api.Models;

namespace PromptManagement.Api.Data;

public class PromptManagementDbContext : DbContext
{
    public PromptManagementDbContext(DbContextOptions<PromptManagementDbContext> options)
        : base(options)
    {
    }

    public DbSet<PromptCategory> PromptCategories => Set<PromptCategory>();
    public DbSet<Prompt> Prompts => Set<Prompt>();
    public DbSet<PromptVersion> PromptVersions => Set<PromptVersion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PromptManagementDbContext).Assembly);
    }
}
