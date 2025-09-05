using MediatR;
using AutoMapper;
using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Products;
using Hypesoft.Domain.Repositories;

namespace Hypesoft.Application.Handlers.Products;

public class GetProductsHandler : IRequestHandler<GetProductsQuery, IReadOnlyList<ProductDto>>
{
    private readonly IProductRepository _repo;
    private readonly IMapper _mapper;

    public GetProductsHandler(IProductRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ProductDto>> Handle(GetProductsQuery req, CancellationToken ct)
    {
        // 1) Paginação segura
        var page     = Math.Max(1, req.Page);
        var pageSize = Math.Clamp(req.PageSize, 1, 100);

        var query = _repo.Query();

        // 2) Normalização das entradas
        var name = req.Name?.Trim();
        var categoryId = req.CategoryId?.Trim();

        if (!string.IsNullOrWhiteSpace(name))
        {
            var nameLower = name.ToLowerInvariant();
            query = query.Where(p => p.Name.ToLower().Contains(nameLower));
            // Obs.: Usamos ToLower em ambos os lados para busca case-insensitive
            // sem depender de extensões específicas do EF aqui no Application.
        }

        if (!string.IsNullOrWhiteSpace(categoryId))
            query = query.Where(p => p.CategoryId == categoryId);

        var list = query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList(); // síncrono no Application (sem EF async aqui)

        return await Task.FromResult(_mapper.Map<List<ProductDto>>(list));
    }
}
