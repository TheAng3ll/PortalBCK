using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.Application.Contracts.Properties;
using Portal.Application.Features.Properties.Queries.GetProperties;
using Portal.Application.Features.Properties.Queries.GetPropertyDetail;

namespace Portal.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class PropertiesController : ControllerBase
{
    private readonly IMediator _mediator;

    public PropertiesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PropertyDto>>> GetProperties(CancellationToken cancellationToken)
    {
        var properties = await _mediator.Send(new GetPropertiesQuery(), cancellationToken);
        return Ok(properties);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PropertyDetailDto>> GetProperty(Guid id, CancellationToken cancellationToken)
    {
        var property = await _mediator.Send(new GetPropertyDetailQuery(id), cancellationToken);
        return Ok(property);
    }
}
