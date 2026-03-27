using MediatR;
using Portal.Application.Contracts.Documents;
using Portal.Domain.Enums;

namespace Portal.Application.Features.Documents.Queries.GetDocuments;

public sealed record GetDocumentsQuery(DocumentType? Type = null) : IRequest<IReadOnlyList<DocumentDto>>;
