using MediatR;
using Hypesoft.Application.DTOs;

namespace Hypesoft.Application.Queries.Dashboard;

public record GetDashboardSummaryQuery(int LowStockThreshold = 10) : IRequest<DashboardSummaryDto>;
