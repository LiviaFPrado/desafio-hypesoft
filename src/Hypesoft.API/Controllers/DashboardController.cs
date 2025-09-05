using MediatR;
using Microsoft.AspNetCore.Mvc;
using Hypesoft.Application.Queries.Dashboard;
using Microsoft.AspNetCore.OutputCaching;

namespace Hypesoft.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly ISender _sender;
    public DashboardController(ISender sender) => _sender = sender;

    // cache leve: 30s
    [HttpGet("summary")]
    [OutputCache(PolicyName = "dash")] 
    public async Task<IActionResult> Summary([FromQuery] int threshold = 10, CancellationToken ct = default)
    {
        var dto = await _sender.Send(new GetDashboardSummaryQuery(threshold), ct);
        return Ok(dto);
    }

    [HttpGet("by-category")]
    [OutputCache(PolicyName = "dash")]
    public async Task<IActionResult> ByCategory(CancellationToken ct = default)
    {
        var list = await _sender.Send(new GetProductsByCategoryQuery(), ct);
        return Ok(list);
    }
}
