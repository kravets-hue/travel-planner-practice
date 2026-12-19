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

    private static string LoadAi2Prompt() =>
        System.IO.File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Prompts", "ai2-system.txt"));

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return BadRequest("Введіть запитання.");

        try
        {
            float[] q = await _embeddings.CreateAsync(request.Question);
            List<string> found = await _store.SearchAsync(q);

            if (found.Count == 0)
                return Ok(new { answer = "У збережених нотатках немає інформації для відповіді.", sources = found });

            string context = string.Join("\n",
                found.Select((text, i) => $"[{i + 1}] {text}"));
            string message = $"CONTEXT:\n{context}\n\nQUESTION: {request.Question}";

            string systemPrompt = LoadAi2Prompt();
            string answer = await _ai.AskAsync(systemPrompt, message);

            return Ok(new { answer, sources = found });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new { error = "AI-функція тимчасово недоступна (Ollama не запущена або модель не завантажена). Спробуйте пізніше." });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(503, new { error = "AI-функція не встигла відповісти вчасно. Спробуйте пізніше." });
        }
        catch (System.Text.Json.JsonException)
        {
            return StatusCode(503, new { error = "AI повернув некоректний формат відповіді. Спробуйте ще раз." });
        }
        catch (Exception)
        {
            return StatusCode(503, new { error = "Сталася помилка під час роботи AI-функції. Спробуйте пізніше." });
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