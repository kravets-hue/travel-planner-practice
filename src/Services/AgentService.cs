using System.Diagnostics;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace src.Services;

public record AgentResult(string Answer, List<string> Actions);

public class AgentService
{
    private readonly IChatClient _chat;
    private readonly AgentTools _tools;
    private readonly ILogger<AgentService> _logger;

    public AgentService(IChatClient chat, AgentTools tools, ILogger<AgentService> logger)
    {
        _chat = chat.AsBuilder()
            .UseFunctionInvocation(configure: f =>
                f.MaximumIterationsPerRequest = 5)
            .Build();
        _tools = tools;
        _logger = logger;
    }

    public async Task<AgentResult> RunAsync(string instructions, string userText)
    {
        AIAgent agent = new ChatClientAgent(_chat, new ChatClientAgentOptions
        {
            ChatOptions = new ChatOptions
            {
                Instructions = instructions,
                MaxOutputTokens = 500,
                Tools =
                [
                    AIFunctionFactory.Create(_tools.GetToday, "get_today"),
                    AIFunctionFactory.Create(_tools.ListPlaces, "list_places"),
                    AIFunctionFactory.Create(_tools.CreatePlace, "create_place")
                ]
            }
        });

        string wrapped = PromptData.Wrap("user_request", userText);
        var timer = Stopwatch.StartNew();
        AgentResponse response = await agent.RunAsync(wrapped);

        _logger.LogInformation(
            "AI ai-3: {Ms} ms, input {In} tokens, output {Out} tokens",
            timer.ElapsedMilliseconds,
            response.Usage?.InputTokenCount,
            response.Usage?.OutputTokenCount);

        return new AgentResult(response.Text, _tools.Actions);
    }
}