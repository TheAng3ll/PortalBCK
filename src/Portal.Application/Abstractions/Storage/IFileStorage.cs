namespace Portal.Application.Abstractions.Storage;

public interface IFileStorage
{
    /// <summary>Guarda el contenido y devuelve la clave a persistir en Document.FileUrl.</summary>
    Task<string> SaveAsync(Stream content, string originalFileName, CancellationToken cancellationToken = default);

    Task<Stream> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default);

    Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default);
}
