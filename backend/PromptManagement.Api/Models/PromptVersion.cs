namespace PromptManagement.Api.Models;

public class PromptVersion
{
    private string[] _extractedVariables = Array.Empty<string>();

    public Guid Id { get; private set; }
    public Guid PromptId { get; private set; }
    public int VersionNumber { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public string[] ExtractedVariables
    {
        get => (string[])_extractedVariables.Clone();
        private set => _extractedVariables =
            value is null ? Array.Empty<string>() : (string[])value.Clone();
    }

    public bool IsCurrent { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public string? CreatedBy { get; private set; }
    public string? ChangeNote { get; private set; }

    public Prompt Prompt { get; private set; } = null!;

    private PromptVersion()
    {
    }

    public PromptVersion(
        Guid id,
        Guid promptId,
        int versionNumber,
        string content,
        string[] extractedVariables,
        bool isCurrent,
        DateTimeOffset createdAtUtc,
        string? createdBy,
        string? changeNote)
    {
        Id = id;
        PromptId = promptId;
        VersionNumber = versionNumber;
        Content = content;
        ExtractedVariables = extractedVariables;
        IsCurrent = isCurrent;
        CreatedAtUtc = createdAtUtc;
        CreatedBy = createdBy;
        ChangeNote = changeNote;
    }

    public void SetIsCurrent(bool isCurrent)
    {
        IsCurrent = isCurrent;
    }
}
