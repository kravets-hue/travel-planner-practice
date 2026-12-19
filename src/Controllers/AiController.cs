using Microsoft.AspNetCore.Mvc;
using src.Services;

namespace src.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly AiService _ai;

    public AiController(AiService ai)
    {
        _ai = ai;
    }

    [HttpPost("generate-route")]
    public async Task<IActionResult> GenerateRoute([FromBody] RouteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            return BadRequest("Опишіть побажання до маршруту.");

        var (success, data, error) = await _ai.GenerateRouteAsync(request.Text);

        if (!success)
            return StatusCode(503, new { error });

        return Ok(data);
    }
}

public class RouteRequest
{
    public string Text { get; set; } = string.Empty;
}