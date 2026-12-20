using System.ComponentModel;
using src.Data;
using src.Models;
using System.Text.Json;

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
     [Description("Lists saved places. If city is not empty, returns only places in that city.")]
    public string ListPlaces(
        [Description("City name to filter by, or empty for all places")] string city)
    {
        Actions.Add($"list_places({city})");

        IEnumerable<Place> places = PlaceStore.Places;
        if (!string.IsNullOrWhiteSpace(city))
        {
            places = places.Where(p =>
                p.City.Contains(city, StringComparison.OrdinalIgnoreCase));
        }

        var result = places
            .OrderBy(p => p.City)
            .Select(p => new { id = p.Id, name = p.Name, city = p.City, notes = p.Notes })
            .ToList();

        return result.Count == 0
            ? "No places found."
            : JsonSerializer.Serialize(result);
    }
}