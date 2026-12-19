using System.ComponentModel;

namespace src.Models;

public class RouteResult
{
    [Description("List of route points for one day")]
    public List<RoutePlace> Places { get; set; } = new();
}

public class RoutePlace
{
    [Description("Name of the place to visit")]
    public string Name { get; set; } = string.Empty;

    [Description("Suggested time to visit, for example 10:00 or Evening")]
    public string Time { get; set; } = string.Empty;

    [Description("Short note or advice about the place")]
    public string Note { get; set; } = string.Empty;
}