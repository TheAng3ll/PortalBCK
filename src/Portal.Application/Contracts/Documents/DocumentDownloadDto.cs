namespace Portal.Application.Contracts.Documents;

public sealed class DocumentDownloadDto
{
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
    public string? StorageKey { get; init; }
    public string? ExternalUrl { get; init; }

    public bool UseExternalRedirect => !string.IsNullOrEmpty(ExternalUrl);
}
