using Microsoft.Extensions.AI;
using OllamaSharp;
using src.Services;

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

app.MapGet("/ai/agent-test", async (AgentService agent) =>
    await agent.RunAsync("Answer in Ukrainian.",
        "What date is it today?")); // tymchasovo

app.Run();