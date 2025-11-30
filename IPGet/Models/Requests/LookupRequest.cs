namespace IPGet.Models.Requests;

/// <summary>
/// Request for IP lookup with optional data groups
/// </summary>
public class LookupRequest
{
    /// <summary>
    /// IP address to lookup (IPv4 or IPv6)
    /// </summary>
    public string IpAddress { get; set; } = string.Empty;

    /// <summary>
    /// Optional data groups to include in response.
    /// Available: location, network, security, weather, airports, localization, temporal, compliance, demographics
    /// </summary>
    public List<string>? Groups { get; set; }

    /// <summary>
    /// Gets the groups query parameter string
    /// </summary>
    public string? GetGroupsParameter()
    {
        return Groups != null && Groups.Any() 
            ? string.Join(",", Groups) 
            : null;
    }
}

/// <summary>
/// Available data group names
/// </summary>
public static class DataGroups
{
    public const string Location = "location";
    public const string Network = "network";
    public const string Security = "security";
    public const string Weather = "weather";
    public const string Airports = "airports";
    public const string Localization = "localization";
    public const string Temporal = "temporal";
    public const string Compliance = "compliance";
    public const string Demographics = "demographics";

    public static List<string> All => new()
    {
        Location, Network, Security, Weather, Airports,
        Localization, Temporal, Compliance, Demographics
    };
}