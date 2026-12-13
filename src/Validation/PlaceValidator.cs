using src.Models;

namespace src.Validation;

public static class PlaceValidator
{
    public static bool IsValid(Place place)
    {
        return !string.IsNullOrWhiteSpace(place.Name) && 
               !string.IsNullOrWhiteSpace(place.City);
    }
}