using System.ComponentModel;
using src.Data;

namespace src.Services;

public class AgentTools
{
    private readonly EmbeddingService _embeddings;
    private readonly VectorStore _store;

    public List<string> Actions { get; } = new();

    public AgentTools(EmbeddingService embeddings, VectorStore store)
    {
        _embeddings = embeddings;
        _store = store;
    }

    [Description("Returns today's date in the format yyyy-MM-dd.")]
    public string GetToday()
    {
        string today = DateTime.Today.ToString("yyyy-MM-dd");
        Actions.Add($"get_today() -> {today}");
        return today;
    }
}