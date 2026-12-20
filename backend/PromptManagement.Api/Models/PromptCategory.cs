namespace PromptManagement.Api.Models;

public class PromptCategory
{
    public Guid Id { get; private set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }

    public ICollection<Prompt> Prompts { get; private set; } = new List<Prompt>();

    private PromptCategory()
    {
    }

    public PromptCategory(
        Guid id,
        string name,
        string slug,
        string? description,
        DateTimeOffset createdAtUtc)
    {
        Id = id;
        Name = name;
        Slug = slug;
        Description = description;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;
    }
}
