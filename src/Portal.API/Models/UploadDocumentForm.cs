using Portal.Domain.Enums;

namespace Portal.API.Models;

public sealed class UploadDocumentForm
{
    public string Title { get; set; } = "";
    public DocumentType Type { get; set; }
    public Guid? PropertyId { get; set; }
    public IFormFile? File { get; set; }
}
