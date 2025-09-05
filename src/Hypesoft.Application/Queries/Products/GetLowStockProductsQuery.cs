using MediatR;
using Hypesoft.Application.DTOs;

namespace Hypesoft.Application.Queries.Products;

public record GetLowStockProductsQuery(int Threshold = 10) : IRequest<IReadOnlyList<ProductDto>>;
