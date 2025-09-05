using MediatR;
using AutoMapper;
using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Products;
using Hypesoft.Domain.Repositories;

namespace Hypesoft.Application.Handlers.Products;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IProductRepository _repo;
    private readonly IMapper _mapper;

    public GetProductByIdHandler(IProductRepository repo, IMapper mapper)
    {
        _repo = repo; _mapper = mapper;
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery req, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(req.Id, ct);
        return entity is null ? null : _mapper.Map<ProductDto>(entity);
    }
}
