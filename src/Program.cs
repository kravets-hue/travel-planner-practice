using Microsoft.Extensions.AI;
using OllamaSharp;
using src.Services;
using src.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IChatClient>(_ =>
{
    var http = new HttpClient
    {
        BaseAddress = new Uri(builder.Configuration["Ollama:Endpoint"]!),
        Timeout = TimeSpan.FromMinutes(5)
    };
    return new OllamaApiClient(http, builder.Configuration["Ollama:ChatModel"]!);
});

builder.Services.AddSingleton<EmbeddingService>(_ =>
{
    var http = new HttpClient
    {
        BaseAddress = new Uri(builder.Configuration["Ollama:Endpoint"]!),
        Timeout = TimeSpan.FromMinutes(5)
    };
    return new EmbeddingService(builder.Configuration, http);
});

builder.Services.AddSingleton<AiService>();
builder.Services.AddSingleton<VectorStore>();
builder.Services.AddScoped<AgentTools>();
builder.Services.AddScoped<AgentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapPost("/ai/agent", async (AgentRequest request, AgentService agent) =>
{
    string instructions = File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "Prompts", "ai3-system.txt"));
    try
    {
        var result = await agent.RunAsync(instructions, request.Text);
        return Results.Ok(result);
    }
    catch (Exception)
    {
        return Results.Problem("AI service is not available.");
    }
});


app.Run();