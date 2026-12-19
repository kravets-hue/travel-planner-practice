using Microsoft.AspNetCore.Mvc;
using src.Data;
using src.Models;
using src.Services;
using src.Validation;

namespace src.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlacesController : ControllerBase
{
    private readonly EmbeddingService _embeddings;
    private readonly VectorStore _store;

    public PlacesController(EmbeddingService embeddings, VectorStore store)
    {
        _embeddings = embeddings;
        _store = store;
    }

    private static string BuildFragment(Place place) =>
        $"Назва: {place.Name}. Місто: {place.City}. Нотатки: {place.Notes}";

    [HttpPost]
    public async Task<IActionResult> CreatePlace([FromBody] Place place)
    {
        if (!PlaceValidator.IsValid(place))
            return BadRequest("Назва й місто обов'язкові для заповнення.");

        PlaceStore.Places.Add(place);

        string text = BuildFragment(place);
        float[] vector = await _embeddings.CreateAsync(text);
        await _store.SaveAsync(place.Id, text, vector);

        return CreatedAtAction(nameof(GetPlaces), new { id = place.Id }, place);
    }

    [HttpGet]
    public IActionResult GetPlaces()
    {
        var sortedPlaces = PlaceStore.GetSortedPlaces();
        return Ok(sortedPlaces);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePlace(Guid id, [FromBody] Place updatedPlace)
    {
        var place = PlaceStore.Places.FirstOrDefault(p => p.Id == id);
        if (place == null) return NotFound("Місце не знайдено.");

        if (!PlaceValidator.IsValid(updatedPlace))
            return BadRequest("Назва й місто обов'язкові для заповнення.");

        place.Name = updatedPlace.Name;
        place.City = updatedPlace.City;
        place.Notes = updatedPlace.Notes;

        string text = BuildFragment(place);
        float[] vector = await _embeddings.CreateAsync(text);
        await _store.SaveAsync(place.Id, text, vector);

        return Ok(place);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlace(Guid id)
    {
        var place = PlaceStore.Places.FirstOrDefault(p => p.Id == id);
        if (place == null) return NotFound("Місце не знайдено.");

        PlaceStore.Places.Remove(place);
        await _store.DeleteAsync(id);

        return NoContent();
    }
}