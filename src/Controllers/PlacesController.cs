using Microsoft.AspNetCore.Mvc;
using src.Data;
using src.Models;
using src.Validation;

namespace src.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlacesController : ControllerBase
{
    //  Додати запис 
    [HttpPost]
    public IActionResult CreatePlace([FromBody] Place place)
    {
        if (!PlaceValidator.IsValid(place))
        {
            return BadRequest("Назва й місто обов'язкові для заповнення.");
        }

        PlaceStore.Places.Add(place);
        return CreatedAtAction(nameof(GetPlaces), new { id = place.Id }, place);
    }

    //Переглянути список
    [HttpGet]
    public IActionResult GetPlaces()
    {
        var sortedPlaces = PlaceStore.GetSortedPlaces();
        return Ok(sortedPlaces);
    }

    //  Редагувати запис 
    [HttpPut("{id}")]
    public IActionResult UpdatePlace(Guid id, [FromBody] Place updatedPlace)
    {
        var place = PlaceStore.Places.FirstOrDefault(p => p.Id == id);
        if (place == null) return NotFound("Місце не знайдено.");

        if (!PlaceValidator.IsValid(updatedPlace))
        {
            return BadRequest("Назва й місто обов'язкові для заповнення.");
        }

        place.Name = updatedPlace.Name;
        place.City = updatedPlace.City;
        place.Notes = updatedPlace.Notes;

        return Ok(place);
    }

    // Видалити запис
    [HttpDelete("{id}")]
    public IActionResult DeletePlace(Guid id)
    {
        var place = PlaceStore.Places.FirstOrDefault(p => p.Id == id);
        if (place == null) return NotFound("Місце не знайдено.");

        PlaceStore.Places.Remove(place);
        return NoContent();
    }
}