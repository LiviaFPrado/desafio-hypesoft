using MediatR;
using AutoMapper;
using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Categories;
using Hypesoft.Domain.Repositories;

namespace Hypesoft.Application.Handlers.Categories;

public class GetCategoryByIdHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDto?>
{
    private readonly ICategoryRepository _repo;
    private readonly IMapper _mapper;

    public GetCategoryByIdHandler(ICategoryRepository repo, IMapper mapper)
    {
        _repo = repo; _mapper = mapper;
    }

    public async Task<CategoryDto?> Handle(GetCategoryByIdQuery req, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(req.Id, ct);
        return e is null ? null : _mapper.Map<CategoryDto>(e);
    }
}
