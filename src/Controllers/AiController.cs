using Microsoft.AspNetCore.Mvc;
using src.Data;
using src.Services;

namespace src.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AiController : ControllerBase
{
    private readonly AiService _ai;
    private readonly EmbeddingService _embeddings;
    private readonly VectorStore _store;

    public AiController(AiService ai, EmbeddingService embeddings, VectorStore store)
    {
        _ai = ai;
        _embeddings = embeddings;
        _store = store;
    }

    [HttpPost("generate-route")]
    public async Task<IActionResult> GenerateRoute([FromBody] RouteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            return BadRequest("Опишіть побажання до маршруту.");

        var (success, data, error) = await _ai.GenerateRouteAsync(request.Text);
        if (!success) return StatusCode(503, new { error });
        return Ok(data);
    }

    [HttpPost("reindex")]
    public async Task<IActionResult> Reindex()
    {
        int count = 0;
        foreach (var place in PlaceStore.Places)
        {
            string text = $"Назва: {place.Name}. Місто: {place.City}. Нотатки: {place.Notes}";
            float[] vector = await _embeddings.CreateAsync(text);
            await _store.SaveAsync(place.Id, text, vector);
            count++;
        }
        return Ok(new { indexed = count });
    }
}

public class RouteRequest
{
    public string Text { get; set; } = string.Empty;
}