using MediatR;
using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Dashboard;
using Hypesoft.Domain.Repositories;

namespace Hypesoft.Application.Handlers.Dashboard;

public class GetDashboardSummaryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    private readonly IProductRepository _products;

    public GetDashboardSummaryHandler(IProductRepository products) => _products = products;

    public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery r, CancellationToken ct)
    {
        var q = _products.Query();

        var total = q.Count();
        var totalValue = q.Select(p => p.Price * p.Stock).DefaultIfEmpty(0m).Sum();
        var lowStock = q.Count(p => p.Stock < r.LowStockThreshold);

        return await Task.FromResult(new DashboardSummaryDto(total, totalValue, lowStock));
    }
}
