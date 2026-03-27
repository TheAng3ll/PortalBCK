using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;
using Portal.Application.Abstractions.Storage;
using Portal.Application.Common;
using Portal.Application.Configuration;
using Portal.Domain.Entities;
using Portal.Domain.Enums;

namespace Portal.Application.Features.Documents.Commands.CreateDocument;

public sealed class CreateDocumentCommandHandler : IRequestHandler<CreateDocumentCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IFileStorage _fileStorage;
    private readonly FileStorageSettings _settings;

    public CreateDocumentCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IFileStorage fileStorage,
        IOptions<FileStorageSettings> options)
    {
        _context = context;
        _currentUser = currentUser;
        _fileStorage = fileStorage;
        _settings = options.Value;
    }

    public async Task<Guid> Handle(CreateDocumentCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        }

        var title = request.Title?.Trim() ?? "";
        if (title.Length == 0 || title.Length > 200)
        {
            throw new BadRequestException("El título es obligatorio y no puede superar 200 caracteres.");
        }

        if (request.FileSize <= 0)
        {
            throw new BadRequestException("El archivo está vacío.");
        }

        if (request.FileSize > _settings.MaxUploadBytes)
        {
            throw new BadRequestException($"El archivo supera el tamaño máximo permitido ({_settings.MaxUploadBytes / (1024 * 1024)} MB).");
        }

        var contentType = (request.ContentType ?? "").Trim();
        if (contentType.Length == 0
            || !_settings.AllowedContentTypes.Any(ct => ct.Equals(contentType, StringComparison.OrdinalIgnoreCase)))
        {
            throw new BadRequestException("Tipo de archivo no permitido.");
        }

        Guid? propertyId = request.PropertyId;
        if (propertyId is { } pid)
        {
            var ownsProperty = await _context.Properties
                .AsNoTracking()
                .AnyAsync(p => p.Id == pid && p.InvestorId == userId, cancellationToken);
            if (!ownsProperty)
            {
                throw new BadRequestException("La propiedad no existe o no pertenece al inversor.");
            }
        }

        var storageKey = await _fileStorage.SaveAsync(request.FileContent, request.FileName, cancellationToken);

        var doc = Document.Create(
            Guid.NewGuid(),
            userId,
            propertyId,
            title,
            request.Type,
            Path.GetFileName(request.FileName),
            storageKey,
            contentType,
            request.FileSize,
            DateTime.UtcNow);

        _context.Documents.Add(doc);
        await _context.SaveChangesAsync(cancellationToken);

        return doc.Id;
    }
}
