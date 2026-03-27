using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.API.Models;
using Portal.Application.Abstractions.Storage;
using Portal.Application.Contracts.Documents;
using Portal.Application.Features.Documents.Commands.CreateDocument;
using Portal.Application.Features.Documents.Commands.DeleteDocument;
using Portal.Application.Features.Documents.Queries.GetDocumentDownload;
using Portal.Application.Features.Documents.Queries.GetDocuments;
using Portal.Domain.Enums;

namespace Portal.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IFileStorage _fileStorage;

    public DocumentsController(IMediator mediator, IFileStorage fileStorage)
    {
        _mediator = mediator;
        _fileStorage = fileStorage;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DocumentDto>>> GetDocuments(
        [FromQuery] DocumentType? type,
        CancellationToken cancellationToken)
    {
        var documents = await _mediator.Send(new GetDocumentsQuery(type), cancellationToken);
        return Ok(documents);
    }

    [HttpPost]
    [RequestSizeLimit(30 * 1024 * 1024)]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<Guid>> Upload(
        [FromForm] UploadDocumentForm form,
        CancellationToken cancellationToken)
    {
        if (form.File is null || form.File.Length == 0)
        {
            return BadRequest(new { message = "Se requiere un archivo." });
        }

        await using var stream = form.File.OpenReadStream();
        var id = await _mediator.Send(
            new CreateDocumentCommand(
                form.Title,
                form.Type,
                form.PropertyId,
                stream,
                form.File.FileName,
                form.File.ContentType,
                form.File.Length),
            cancellationToken);

        return CreatedAtRoute("DownloadDocument", new { id }, id);
    }

    [HttpGet("{id:guid}/download", Name = "DownloadDocument")]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var dto = await _mediator.Send(new GetDocumentDownloadQuery(id), cancellationToken);

        if (dto.UseExternalRedirect)
        {
            return Redirect(dto.ExternalUrl!);
        }

        var stream = await _fileStorage.OpenReadAsync(dto.StorageKey!, cancellationToken);
        return File(stream, dto.ContentType, dto.FileName, enableRangeProcessing: true);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteDocumentCommand(id), cancellationToken);
        return NoContent();
    }
}
