using Portal.Domain.Common;
using Portal.Domain.Enums;

namespace Portal.Domain.Entities;

public class Document : AuditableEntity
{
    private Document()
    {
    }

    public static Document Create(
        Guid id,
        Guid? investorId,
        Guid? propertyId,
        string title,
        DocumentType type,
        string fileName,
        string fileUrl,
        string contentType,
        long fileSize,
        DateTime? uploadedAt,
        bool isConfidential = false)
    {
        return new Document
        {
            Id = id,
            InvestorId = investorId,
            PropertyId = propertyId,
            Title = title,
            Type = type,
            FileName = fileName,
            FileUrl = fileUrl,
            ContentType = contentType,
            FileSize = fileSize,
            UploadedAt = uploadedAt,
            IsConfidential = isConfidential,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void MarkDeleted()
    {
        if (IsDeleted)
        {
            return;
        }

        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid? InvestorId { get; private set; }
    public Guid? PropertyId { get; private set; }
    public string Title { get; private set; } = null!;
    public DocumentType Type { get; private set; }
    public string FileName { get; private set; } = null!;
    public string FileUrl { get; private set; } = null!;
    public string ContentType { get; private set; } = null!;
    public long FileSize { get; private set; }
    public DateTime? UploadedAt { get; private set; }
    public bool IsConfidential { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public Investor? Investor { get; private set; }
    public Property? Property { get; private set; }
}
