namespace PromptManagement.Api.Models;

public class Prompt
{
    public Guid Id { get; private set; }
    public Guid CategoryId { get; private set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
    public bool IsDeleted { get; private set; }
    public DateTimeOffset? DeletedAtUtc { get; private set; }

    public PromptCategory Category { get; private set; } = null!;
    public ICollection<PromptVersion> Versions { get; private set; } = new List<PromptVersion>();

    private Prompt()
    {
    }

    public Prompt(
        Guid id,
        Guid categoryId,
        string title,
        string? description,
        DateTimeOffset createdAtUtc)
    {
        Id = id;
        CategoryId = categoryId;
        Title = title;
        Description = description;
        CreatedAtUtc = createdAtUtc;
        UpdatedAtUtc = createdAtUtc;
        IsDeleted = false;
    }

    public void MarkAsDeleted(DateTimeOffset deletedAtUtc)
    {
        if (IsDeleted)
        {
            return;
        }

        IsDeleted = true;
        DeletedAtUtc = deletedAtUtc;
        UpdatedAtUtc = deletedAtUtc;
    }

    public void Restore(DateTimeOffset restoredAtUtc)
    {
        if (!IsDeleted)
        {
            return;
        }

        IsDeleted = false;
        DeletedAtUtc = null;
        UpdatedAtUtc = restoredAtUtc;
    }
}
