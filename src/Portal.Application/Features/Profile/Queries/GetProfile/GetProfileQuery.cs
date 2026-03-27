using MediatR;
using Portal.Application.Contracts.Profile;

namespace Portal.Application.Features.Profile.Queries.GetProfile;

public sealed record GetProfileQuery : IRequest<ProfileDto>;
