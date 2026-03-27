using MediatR;
using Portal.Application.Contracts.Documents;

namespace Portal.Application.Features.Documents.Queries.GetDocumentDownload;

public sealed record GetDocumentDownloadQuery(Guid DocumentId) : IRequest<DocumentDownloadDto>;
