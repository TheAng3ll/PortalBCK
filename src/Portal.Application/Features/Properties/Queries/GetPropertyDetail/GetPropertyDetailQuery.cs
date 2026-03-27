using MediatR;
using Portal.Application.Contracts.Properties;

namespace Portal.Application.Features.Properties.Queries.GetPropertyDetail;

public record GetPropertyDetailQuery(Guid PropertyId) : IRequest<PropertyDetailDto>;
