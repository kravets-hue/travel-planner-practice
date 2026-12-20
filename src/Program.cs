using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.AI;
using OllamaSharp;
using src.Models;
using src.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("ollama", c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Ollama:Endpoint"]!);
    c.Timeout = Timeout.InfiniteTimeSpan;
})
.AddStandardResilienceHandler(o =>
{
    o.AttemptTimeout.Timeout = TimeSpan.FromSeconds(90);
    o.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(4);
    o.CircuitBreaker.SamplingDuration = TimeSpan.FromMinutes(3);
    o.Retry.MaxRetryAttempts = 2;
});

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddFixedWindowLimiter("ai", w =>
    {
        w.PermitLimit = 10;
        w.Window = TimeSpan.FromMinutes(1);
    });
});

builder.Services.AddSingleton<IChatClient>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    return new OllamaApiClient(factory.CreateClient("ollama"),
        builder.Configuration["Ollama:ChatModel"]!);
});

builder.Services.AddSingleton<AiService>();
builder.Services.AddSingleton<EmbeddingService>();
builder.Services.AddSingleton<VectorStore>();
builder.Services.AddScoped<AgentTools>();
builder.Services.AddScoped<AgentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRateLimiter();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapPost("/ai/agent", async (AgentRequest request, AgentService agent,
    ILogger<Program> logger) =>
{
    if (string.IsNullOrWhiteSpace(request.Text))
        return Results.BadRequest("Введіть запит.");

    if (request.Text.Length > 1000)
        return Results.BadRequest("Текст занадто довгий (максимум 1000 символів).");

    try
    {
        string instructions = System.IO.File.ReadAllText(
            Path.Combine(AppContext.BaseDirectory, "Prompts", "ai3-system.txt"));
        var result = await agent.RunAsync(instructions, request.Text);
        return Results.Ok(result);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "AI-3 failed");
        return Results.StatusCode(503);
    }
}).RequireRateLimiting("ai");

if (app.Environment.IsDevelopment())
{
    app.MapGet("/ai/eval", async (AiService ai) =>
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Eval", "ai1-cases.json");
        var json = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var cases = JsonSerializer.Deserialize<List<EvalCase>>(
            System.IO.File.ReadAllText(path), json)!;

        var report = new List<string>();
        int passed = 0;

        foreach (EvalCase c in cases)
        {
            bool ok;
            try
            {
                var (success, r, _) = await ai.GenerateRouteAsync(c.Input);
                ok = success && r != null
                    && r.Places.Count > 0
                    && r.Places.All(p =>
                        !string.IsNullOrWhiteSpace(p.Name)
                        && !string.IsNullOrWhiteSpace(p.Time));
            }
            catch (Exception)
            {
                ok = false;
            }

            if (ok) passed++;
            report.Add($"{(ok ? "PASS" : "FAIL")} {c.Name}");
        }

        report.Add($"Pass rate: {passed}/{cases.Count}");
        return report;
    }).RequireRateLimiting("ai");
}

app.Run();