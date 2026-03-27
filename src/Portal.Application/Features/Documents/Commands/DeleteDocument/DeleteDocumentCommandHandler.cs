using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;
using Portal.Application.Abstractions.Storage;
using Portal.Application.Common;

namespace Portal.Application.Features.Documents.Commands.DeleteDocument;

public sealed class DeleteDocumentCommandHandler : IRequestHandler<DeleteDocumentCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;
    private readonly IFileStorage _fileStorage;

    public DeleteDocumentCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUser,
        IFileStorage fileStorage)
    {
        _context = context;
        _currentUser = currentUser;
        _fileStorage = fileStorage;
    }

    public async Task<Unit> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        }

        var doc = await _context.Documents
            .FirstOrDefaultAsync(d => d.Id == request.DocumentId, cancellationToken);

        if (doc is null)
        {
            throw new NotFoundException("Documento no encontrado.");
        }

        var allowed = doc.InvestorId == userId;
        if (!allowed && doc.PropertyId is { } propertyId)
        {
            allowed = await _context.Properties
                .AsNoTracking()
                .AnyAsync(p => p.Id == propertyId && p.InvestorId == userId, cancellationToken);
        }

        if (!allowed)
        {
            throw new NotFoundException("Documento no encontrado.");
        }

        var fileRef = doc.FileUrl.Trim();
        var isExternal = fileRef.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || fileRef.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

        doc.MarkDeleted();
        await _context.SaveChangesAsync(cancellationToken);

        if (!isExternal)
        {
            try
            {
                await _fileStorage.DeleteAsync(fileRef, cancellationToken);
            }
            catch
            {
                // Borrado lógico ya aplicado; fallos de disco no revierten la operación.
            }
        }

        return Unit.Value;
    }
}
