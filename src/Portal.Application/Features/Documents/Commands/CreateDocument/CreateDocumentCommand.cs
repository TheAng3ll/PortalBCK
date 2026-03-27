using MediatR;
using Portal.Domain.Enums;

namespace Portal.Application.Features.Documents.Commands.CreateDocument;

public sealed record CreateDocumentCommand(
    string Title,
    DocumentType Type,
    Guid? PropertyId,
    Stream FileContent,
    string FileName,
    string ContentType,
    long FileSize) : IRequest<Guid>;
