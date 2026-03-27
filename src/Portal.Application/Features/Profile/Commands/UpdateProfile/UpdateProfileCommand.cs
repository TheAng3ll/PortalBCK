using MediatR;
using Portal.Application.Contracts.Profile;

namespace Portal.Application.Features.Profile.Commands.UpdateProfile;

public sealed record UpdateProfileCommand(
    string FirstName,
    string LastName,
    string PhoneNumber,
    DateTime? DateOfBirth) : IRequest<ProfileDto>;
