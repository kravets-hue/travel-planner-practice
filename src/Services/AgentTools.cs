using System.ComponentModel;
using System.Text.Json;
using src.Data;
using src.Models;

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
        return PromptData.Wrap("tool_result", today);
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

        string text = result.Count == 0
            ? "No places found."
            : JsonSerializer.Serialize(result);

        return PromptData.Wrap("tool_result", text);
    }

    [Description("Creates a new place. Title and city are required.")]
    public async Task<string> CreatePlace(
        [Description("Name/title of the place")] string title,
        [Description("City where the place is located")] string city,
        [Description("Short notes about the place. Can be empty")] string notes = "")
    {
        Actions.Add($"create_place({title}, {city})");

        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(city))
            return PromptData.Wrap("tool_result", "Error: title (name) and city are required.");

        var place = new Place
        {
            Name = title,
            City = city,
            Notes = notes ?? string.Empty
        };

        PlaceStore.Places.Add(place);

        try
        {
            string text = $"Назва: {place.Name}. Місто: {place.City}. Нотатки: {place.Notes}";
            float[] vector = await _embeddings.CreateAsync(text);
            await _store.SaveAsync(place.Id, text, vector);
        }
        catch (Exception)
        {
            return PromptData.Wrap("tool_result",
                "Error: place was added to memory, but vector index is unavailable.");
        }

        return PromptData.Wrap("tool_result", $"Created place with id {place.Id}.");
    }
}