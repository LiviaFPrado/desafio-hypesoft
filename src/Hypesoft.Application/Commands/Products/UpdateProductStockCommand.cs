using MediatR;

namespace Hypesoft.Application.Commands.Products;

public record UpdateProductStockCommand(string Id, int Stock) : IRequest<bool>;
