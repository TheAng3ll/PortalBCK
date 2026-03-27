using MediatR;
using Portal.Application.Contracts.Dashboard;

namespace Portal.Application.Features.Dashboard.Queries.GetDashboard;

public record GetDashboardQuery : IRequest<DashboardDto>;
