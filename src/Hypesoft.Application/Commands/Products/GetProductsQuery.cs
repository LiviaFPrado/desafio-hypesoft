using MediatR;
using Hypesoft.Application.DTOs;

namespace Hypesoft.Application.Queries.Products;

public record GetProductsQuery(int Page = 1, int PageSize = 20,
    string? Name = null, string? CategoryId = null) : IRequest<IReadOnlyList<ProductDto>>;
