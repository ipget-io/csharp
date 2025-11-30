using System.Text.Json.Serialization;

namespace IPGet.Models.Responses;

/// <summary>
/// Complete IP lookup response containing all requested data groups
/// </summary>
public class IPLookupResponse
{
    [JsonPropertyName("location")]
    public LocationGroup? Location { get; set; }

    [JsonPropertyName("network")]
    public NetworkGroup? Network { get; set; }

    [JsonPropertyName("localization")]
    public LocalizationGroup? Localization { get; set; }

    [JsonPropertyName("temporal")]
    public TemporalGroup? Temporal { get; set; }

    [JsonPropertyName("weather")]
    public WeatherGroup? Weather { get; set; }

    [JsonPropertyName("airports")]
    public List<Airport>? Airports { get; set; }

    [JsonPropertyName("security")]
    public SecurityGroup? Security { get; set; }

    [JsonPropertyName("compliance")]
    public ComplianceGroup? Compliance { get; set; }

    [JsonPropertyName("demographics")]
    public DemographicsGroup? Demographics { get; set; }
}