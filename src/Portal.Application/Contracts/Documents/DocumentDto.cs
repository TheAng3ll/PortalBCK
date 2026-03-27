using Portal.Domain.Enums;

namespace Portal.Application.Contracts.Documents;

public sealed class DocumentDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = null!;
    public DocumentType Type { get; init; }
    public string? PropertyName { get; init; }
    public string FileName { get; init; } = null!;
    public string FileUrl { get; init; } = null!;
    public string ContentType { get; init; } = null!;
    public long FileSize { get; init; }
    public DateTime? UploadedAt { get; init; }
    public bool IsConfidential { get; init; }
}
