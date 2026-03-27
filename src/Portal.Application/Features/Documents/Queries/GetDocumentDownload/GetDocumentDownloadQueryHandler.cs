using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;
using Portal.Application.Common;
using Portal.Application.Contracts.Documents;

namespace Portal.Application.Features.Documents.Queries.GetDocumentDownload;

public sealed class GetDocumentDownloadQueryHandler : IRequestHandler<GetDocumentDownloadQuery, DocumentDownloadDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetDocumentDownloadQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<DocumentDownloadDto> Handle(GetDocumentDownloadQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        }

        var doc = await _context.Documents
            .AsNoTracking()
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

        var url = doc.FileUrl.Trim();
        var isExternal = url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);

        if (isExternal)
        {
            return new DocumentDownloadDto
            {
                FileName = doc.FileName,
                ContentType = doc.ContentType,
                ExternalUrl = url
            };
        }

        return new DocumentDownloadDto
        {
            FileName = doc.FileName,
            ContentType = doc.ContentType,
            StorageKey = url
        };
    }
}
