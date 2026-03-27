using MediatR;
using Portal.Application.Contracts.Properties;

namespace Portal.Application.Features.Properties.Queries.GetProperties;

public record GetPropertiesQuery : IRequest<IReadOnlyList<PropertyDto>>;
