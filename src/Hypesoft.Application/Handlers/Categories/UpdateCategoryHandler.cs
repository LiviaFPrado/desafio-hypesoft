using MediatR;
using AutoMapper;
using Hypesoft.Application.Commands.Categories;
using Hypesoft.Application.DTOs;
using Hypesoft.Domain.Repositories;

namespace Hypesoft.Application.Handlers.Categories;

public class UpdateCategoryHandler : IRequestHandler<UpdateCategoryCommand, CategoryDto>
{
    private readonly ICategoryRepository _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateCategoryHandler(ICategoryRepository repo, IUnitOfWork uow, IMapper mapper)
    {
        _repo = repo; _uow = uow; _mapper = mapper;
    }

    public async Task<CategoryDto> Handle(UpdateCategoryCommand r, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(r.Id, ct) 
                     ?? throw new KeyNotFoundException($"Category {r.Id} not found");
        entity.Name = r.Name.Trim();
        await _repo.UpdateAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return _mapper.Map<CategoryDto>(entity);
    }
}
