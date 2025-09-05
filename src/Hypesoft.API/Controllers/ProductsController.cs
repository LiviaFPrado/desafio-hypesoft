using MediatR;
using Microsoft.AspNetCore.Mvc;
using Hypesoft.Application.Commands.Products;
using Hypesoft.Application.Queries.Products;

namespace Hypesoft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ISender _sender;
    public ProductsController(ISender sender) => _sender = sender;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand cmd, CancellationToken ct)
    {
        var dto = await _sender.Send(cmd, ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] string id, CancellationToken ct)
    {
        var dto = await _sender.Send(new GetProductByIdQuery(id), ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20,
                                         [FromQuery] string? name = null, [FromQuery] string? categoryId = null,
                                         CancellationToken ct = default)
    {
        var list = await _sender.Send(new GetProductsQuery(page, pageSize, name, categoryId), ct);
        return Ok(list);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] string id, [FromBody] UpdateProductCommand cmd, CancellationToken ct)
    {
        if (id != cmd.Id) return BadRequest("Route id and body id must match.");
        var dto = await _sender.Send(cmd, ct);
        return Ok(dto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] string id, CancellationToken ct)
    {
        var ok = await _sender.Send(new DeleteProductCommand(id), ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpPatch("{id}/stock")]
    public async Task<IActionResult> UpdateStock([FromRoute] string id, [FromBody] int stock, CancellationToken ct)
    {
        var ok = await _sender.Send(new UpdateProductStockCommand(id, stock), ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStock([FromQuery] int threshold = 10, CancellationToken ct = default)
    {
        var list = await _sender.Send(new GetLowStockProductsQuery(threshold), ct);
        return Ok(list);
    }
}
