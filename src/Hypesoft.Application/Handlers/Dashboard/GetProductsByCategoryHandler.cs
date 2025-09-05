using MediatR;
using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Dashboard;
using Hypesoft.Domain.Repositories;

namespace Hypesoft.Application.Handlers.Dashboard;

public class GetProductsByCategoryHandler : IRequestHandler<GetProductsByCategoryQuery, IReadOnlyList<ProductsByCategoryDto>>
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;

    public GetProductsByCategoryHandler(IProductRepository products, ICategoryRepository categories)
    {
        _products = products; _categories = categories;
    }

    public async Task<IReadOnlyList<ProductsByCategoryDto>> Handle(GetProductsByCategoryQuery r, CancellationToken ct)
    {
        // join simples em memória (ok p/ MVP)
        var cats = _categories.Query().ToList();
        var grouped = _products.Query()
            .GroupBy(p => p.CategoryId)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToList();

        var result = grouped.Select(g =>
        {
            var name = cats.FirstOrDefault(c => c.Id == g.CategoryId)?.Name ?? "(sem categoria)";
            return new ProductsByCategoryDto(g.CategoryId, name, g.Count);
        }).OrderByDescending(x => x.Count).ToList();

        return await Task.FromResult(result);
    }
}
