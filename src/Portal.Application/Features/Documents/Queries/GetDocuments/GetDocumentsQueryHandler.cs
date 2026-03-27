using MediatR;
using Microsoft.EntityFrameworkCore;
using Portal.Application.Abstractions.Identity;
using Portal.Application.Abstractions.Persistence;
using Portal.Application.Contracts.Documents;

namespace Portal.Application.Features.Documents.Queries.GetDocuments;

public sealed class GetDocumentsQueryHandler : IRequestHandler<GetDocumentsQuery, IReadOnlyList<DocumentDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetDocumentsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<DocumentDto>> Handle(GetDocumentsQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is not { } userId)
        {
            throw new UnauthorizedAccessException("Usuario no autenticado.");
        }

        var query =
            from d in _context.Documents.AsNoTracking()
            join p in _context.Properties.AsNoTracking() on d.PropertyId equals p.Id into propJoin
            from p in propJoin.DefaultIfEmpty()
            where d.InvestorId == userId || (p != null && p.InvestorId == userId)
            select new { Doc = d, PropertyName = p != null ? p.Name : null };

        if (request.Type.HasValue)
        {
            var type = request.Type.Value;
            query = query.Where(x => x.Doc.Type == type);
        }

        return await query
            .OrderByDescending(x => x.Doc.UploadedAt)
            .ThenBy(x => x.Doc.Title)
            .Select(x => new DocumentDto
            {
                Id = x.Doc.Id,
                Title = x.Doc.Title,
                Type = x.Doc.Type,
                PropertyName = x.PropertyName,
                FileName = x.Doc.FileName,
                FileUrl = x.Doc.FileUrl,
                ContentType = x.Doc.ContentType,
                FileSize = x.Doc.FileSize,
                UploadedAt = x.Doc.UploadedAt,
                IsConfidential = x.Doc.IsConfidential
            })
            .ToListAsync(cancellationToken);
    }
}
