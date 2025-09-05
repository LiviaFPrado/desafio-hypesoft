using MediatR;
using AutoMapper;
using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Products;
using Hypesoft.Domain.Repositories;

namespace Hypesoft.Application.Handlers.Products;

public class GetLowStockProductsHandler : IRequestHandler<GetLowStockProductsQuery, IReadOnlyList<ProductDto>>
{
    private readonly IProductRepository _repo;
    private readonly IMapper _mapper;

    public GetLowStockProductsHandler(IProductRepository repo, IMapper mapper)
    {
        _repo = repo; _mapper = mapper;
    }

    public async Task<IReadOnlyList<ProductDto>> Handle(GetLowStockProductsQuery r, CancellationToken ct)
    {
        var list = _repo.Query()
            .Where(p => p.Stock < r.Threshold)
            .OrderBy(p => p.Stock)
            .ThenBy(p => p.Name)
            .ToList();

        return await Task.FromResult(_mapper.Map<List<ProductDto>>(list));
    }
}
