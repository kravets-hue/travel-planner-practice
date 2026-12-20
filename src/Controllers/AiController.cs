using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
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
    private readonly ILogger<AiController> _logger;

    public AiController(AiService ai, EmbeddingService embeddings,
        VectorStore store, ILogger<AiController> logger)
    {
        _ai = ai;
        _embeddings = embeddings;
        _store = store;
        _logger = logger;
    }

    [HttpPost("generate-route")]
    [EnableRateLimiting("ai")]
    public async Task<IActionResult> GenerateRoute([FromBody] RouteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            return BadRequest("Опишіть побажання до маршруту.");

        if (request.Text.Length > 1000)
            return BadRequest("Текст занадто довгий (максимум 1000 символів).");

        var (success, data, error) = await _ai.GenerateRouteAsync(request.Text);
        if (!success)
        {
            _logger.LogWarning("AI-1 error: {Error}", error);
            return StatusCode(503, new { error });
        }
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

    private static string LoadAi2Prompt() =>
        System.IO.File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Prompts", "ai2-system.txt"));

    [HttpPost("ask")]
    [EnableRateLimiting("ai")]
    public async Task<IActionResult> Ask([FromBody] AskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest("Введіть запитання.");

        if (request.Question.Length > 1000)
            return BadRequest("Запитання занадто довге (максимум 1000 символів).");

        try
        {
            float[] q = await _embeddings.CreateAsync(request.Question);
            List<string> found = await _store.SearchAsync(q);

            if (found.Count == 0)
                return Ok(new { answer = "У збережених нотатках немає інформації для відповіді.", sources = found });

            string context = string.Join("\n",
                found.Select((text, i) => $"[{i + 1}] {text}"));

            string message =
                PromptData.Wrap("context", context) + "\n" +
                PromptData.Wrap("question", request.Question);

            string systemPrompt = LoadAi2Prompt();
            string answer = await _ai.AskAsync(systemPrompt, message, "ai-2");

            return Ok(new { answer, sources = found });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AI-2 failed");
            return StatusCode(503, new { error = "AI-функція тимчасово недоступна, спробуйте пізніше." });
        }
    }

    public class AskRequest
    {
        public string Question { get; set; } = string.Empty;
    }
}

public class RouteRequest
{
    public string Text { get; set; } = string.Empty;
}