using MediatR;
using Hypesoft.Application.Commands.Categories;
using Hypesoft.Domain.Repositories;

namespace Hypesoft.Application.Handlers.Categories;

public class DeleteCategoryHandler : IRequestHandler<DeleteCategoryCommand, bool>
{
    private readonly ICategoryRepository _repo;
    private readonly IUnitOfWork _uow;

    public DeleteCategoryHandler(ICategoryRepository repo, IUnitOfWork uow)
    {
        _repo = repo; _uow = uow;
    }

    public async Task<bool> Handle(DeleteCategoryCommand req, CancellationToken ct)
    {
        var existing = await _repo.GetByIdAsync(req.Id, ct);
        if (existing is null) return false;
        await _repo.DeleteAsync(req.Id, ct);
        await _uow.SaveChangesAsync(ct);
        return true;
    }
}
