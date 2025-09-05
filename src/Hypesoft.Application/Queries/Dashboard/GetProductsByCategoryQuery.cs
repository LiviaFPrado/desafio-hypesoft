using MediatR;
using Hypesoft.Application.DTOs;

namespace Hypesoft.Application.Queries.Dashboard;

public record GetProductsByCategoryQuery() : IRequest<IReadOnlyList<ProductsByCategoryDto>>;
