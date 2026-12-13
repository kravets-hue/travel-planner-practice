using src.Models;

namespace src.Data;

public static class PlaceStore
{
    public static List<Place> Places { get; } = new();

    public static List<Place> GetSortedPlaces()
    {
        return Places.OrderBy(p => p.City).ToList();
    }
}