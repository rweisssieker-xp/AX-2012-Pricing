using Microsoft.AspNetCore.Mvc;
using OrderManagement.API.Models;
using OrderManagement.API.Services;

namespace OrderManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SandboxController : ControllerBase
{
    private readonly SandboxService _sandbox;
    public SandboxController(SandboxService sandbox) { _sandbox = sandbox; }

    [HttpPost]
    public async Task<IActionResult> Create()
    {
        var id = await _sandbox.CreateSnapshotAsync();
        return Ok(new { sandboxId = id });
    }

    [HttpPost("{id}/price")]
    public async Task<ActionResult<PriceCalculationResult>> Price(string id, [FromBody] PriceCalculationRequest request)
    {
        var res = await _sandbox.SimulatePriceAsync(id, request);
        return Ok(res);
    }
}


