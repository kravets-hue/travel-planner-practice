using System.Diagnostics;
using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using src.Models;

namespace src.Services;

public class AiService
{
    private readonly IChatClient _chat;
    private readonly ILogger<AiService> _logger;
    private readonly string _ai1Prompt;

    public AiService(IChatClient chat, ILogger<AiService> logger)
    {
        _chat = chat;
        _logger = logger;
        _ai1Prompt = File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Prompts", "ai1-system.txt"));
    }

    public async Task<string> AskAsync(string instructions, string userText,
        string feature = "ai")
    {
        var agent = new ChatClientAgent(_chat, new ChatClientAgentOptions
        {
            ChatOptions = new ChatOptions
            {
                Instructions = instructions,
                MaxOutputTokens = 500
            }
        });

        var timer = Stopwatch.StartNew();
        AgentResponse response = await agent.RunAsync(userText);

        _logger.LogInformation(
            "AI {Feature}: {Ms} ms, input {In} tokens, output {Out} tokens",
            feature, timer.ElapsedMilliseconds,
            response.Usage?.InputTokenCount,
            response.Usage?.OutputTokenCount);

        return response.Text;
    }

    public async Task<(bool Success, RouteResult? Data, string? Error)> GenerateRouteAsync(string userText)
    {
        try
        {
            var agent = new ChatClientAgent(_chat, new ChatClientAgentOptions
            {
                Name = "TravelRoutePlanner",
                ChatOptions = new ChatOptions
                {
                    Instructions = _ai1Prompt,
                    Temperature = 0.2f,
                    MaxOutputTokens = 500
                }
            });

            string wrapped = PromptData.Wrap("user_text", userText);
            var timer = Stopwatch.StartNew();
            AgentResponse<RouteResult> response =
                await agent.RunAsync<RouteResult>(wrapped);

            _logger.LogInformation(
                "AI ai-1: {Ms} ms, input {In} tokens, output {Out} tokens",
                timer.ElapsedMilliseconds,
                response.Usage?.InputTokenCount,
                response.Usage?.OutputTokenCount);

            var result = response.Result;

            if (result == null || result.Places == null || result.Places.Count == 0)
                return (false, null, "AI не зміг сформувати маршрут. Опишіть побажання детальніше.");

            foreach (var p in result.Places)
            {
                if (string.IsNullOrWhiteSpace(p.Name) || string.IsNullOrWhiteSpace(p.Time))
                    return (false, null, "AI повернув неповні дані маршруту. Спробуйте ще раз.");
            }

            return (true, result, null);
        }
        catch (HttpRequestException)
        {
            return (false, null, "AI-функція тимчасово недоступна (Ollama не запущена або модель не завантажена). Спробуйте пізніше.");
        }
        catch (TaskCanceledException)
        {
            return (false, null, "AI-функція не встигла відповісти вчасно. Спробуйте пізніше.");
        }
        catch (JsonException)
        {
            return (false, null, "AI повернув некоректний формат відповіді. Спробуйте ще раз.");
        }
        catch (Exception)
        {
            return (false, null, "Сталася помилка під час роботи AI-функції. Спробуйте пізніше.");
        }
    }
}