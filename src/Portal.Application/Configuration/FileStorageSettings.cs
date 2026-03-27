namespace Portal.Application.Configuration;

public sealed class FileStorageSettings
{
    public const string SectionName = "FileStorage";

    public string RootPath { get; set; } = "";

    public long MaxUploadBytes { get; set; } = 25 * 1024 * 1024;

    public string[] AllowedContentTypes { get; set; } =
    {
        "application/pdf",
        "image/jpeg",
        "image/png",
        "image/heic",
        "image/webp"
    };
}
