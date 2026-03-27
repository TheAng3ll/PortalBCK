using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portal.API.Models;
using Portal.Application.Contracts.Profile;
using Portal.Application.Features.Profile.Commands.UpdateProfile;
using Portal.Application.Features.Profile.Queries.GetProfile;

namespace Portal.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProfileController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<ProfileDto>> Get(CancellationToken cancellationToken)
    {
        var profile = await _mediator.Send(new GetProfileQuery(), cancellationToken);
        return Ok(profile);
    }

    [HttpPut]
    public async Task<ActionResult<ProfileDto>> Put(
        [FromBody] UpdateProfileRequest body,
        CancellationToken cancellationToken)
    {
        var profile = await _mediator.Send(
            new UpdateProfileCommand(body.FirstName, body.LastName, body.PhoneNumber, body.DateOfBirth),
            cancellationToken);
        return Ok(profile);
    }
}
