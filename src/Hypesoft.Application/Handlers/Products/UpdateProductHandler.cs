using MediatR;
using AutoMapper;
using Hypesoft.Application.Commands.Products;
using Hypesoft.Application.DTOs;
using Hypesoft.Domain.Repositories;

namespace Hypesoft.Application.Handlers.Products;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, ProductDto>
{
    private readonly IProductRepository _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateProductHandler(IProductRepository repo, IUnitOfWork uow, IMapper mapper)
    {
        _repo = repo; _uow = uow; _mapper = mapper;
    }

    public async Task<ProductDto> Handle(UpdateProductCommand r, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(r.Id, ct) 
                     ?? throw new KeyNotFoundException($"Product {r.Id} not found");

        entity.Name = r.Name.Trim();
        entity.Description = string.IsNullOrWhiteSpace(r.Description) ? null : r.Description.Trim();
        entity.Price = r.Price;
        entity.CategoryId = r.CategoryId;
        entity.Stock = r.Stock;

        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return _mapper.Map<ProductDto>(entity);
    }
}
