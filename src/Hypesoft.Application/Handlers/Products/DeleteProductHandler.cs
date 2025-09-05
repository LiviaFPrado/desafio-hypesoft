using MediatR;
using Hypesoft.Application.Commands.Products;
using Hypesoft.Domain.Repositories;

namespace Hypesoft.Application.Handlers.Products;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepository _repo;
    private readonly IUnitOfWork _uow;

    public DeleteProductHandler(IProductRepository repo, IUnitOfWork uow)
    {
        _repo = repo; _uow = uow;
    }

    public async Task<bool> Handle(DeleteProductCommand req, CancellationToken ct)
    {
        var existing = await _repo.GetByIdAsync(req.Id, ct);
        if (existing is null) return false;

        await _repo.DeleteAsync(req.Id, ct);
        await _uow.SaveChangesAsync(ct);
        return true;
    }
}
