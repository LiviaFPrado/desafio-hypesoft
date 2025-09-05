using MediatR;
using Hypesoft.Application.Commands.Products;
using Hypesoft.Domain.Repositories;

namespace Hypesoft.Application.Handlers.Products;

public class UpdateProductStockHandler : IRequestHandler<UpdateProductStockCommand, bool>
{
    private readonly IProductRepository _repo;
    private readonly IUnitOfWork _uow;

    public UpdateProductStockHandler(IProductRepository repo, IUnitOfWork uow)
    {
        _repo = repo; _uow = uow;
    }

    public async Task<bool> Handle(UpdateProductStockCommand r, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(r.Id, ct);
        if (e is null) return false;
        e.Stock = r.Stock;
        await _repo.UpdateAsync(e, ct);
        await _uow.SaveChangesAsync(ct);
        return true;
    }
}
