using MediatR;
using Microsoft.AspNetCore.Mvc;
using Hypesoft.Application.Commands.Categories;
using Hypesoft.Application.Queries.Categories;
using Microsoft.AspNetCore.Authorization;

namespace Hypesoft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize]
public class CategoriesController : ControllerBase
{
    private readonly ISender _sender;
    public CategoriesController(ISender sender) => _sender = sender;

    [HttpPost]
    // [Authorize(Policy = "admin")] // exige role admin
    public async Task<IActionResult> Create(CreateCategoryCommand cmd, CancellationToken ct)
    {
        var dto = await _sender.Send(cmd, ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, UpdateCategoryCommand cmd, CancellationToken ct)
    {
        if (id != cmd.Id) return BadRequest("Route id and body id must match.");
        var dto = await _sender.Send(cmd, ct);
        return Ok(dto);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        var ok = await _sender.Send(new DeleteCategoryCommand(id), ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpGet]
    // [AllowAnonymous]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var list = await _sender.Send(new GetCategoriesQuery(), ct);
        return Ok(list);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id, CancellationToken ct)
    {
        var dto = await _sender.Send(new GetCategoryByIdQuery(id), ct);
        return dto is null ? NotFound() : Ok(dto);
    }
}
