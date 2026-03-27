using MediatR;

namespace Portal.Application.Features.Documents.Commands.DeleteDocument;

public sealed record DeleteDocumentCommand(Guid DocumentId) : IRequest<Unit>;
