using System.Text.Json.Serialization;

namespace IPGet.Models.Responses;

/// <summary>
/// Nearby airport information
/// </summary>
public class Airport
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("municipality")]
    public string? Municipality { get; set; }

    [JsonPropertyName("iataCode")]
    public string? IataCode { get; set; }

    [JsonPropertyName("icaoCode")]
    public string? IcaoCode { get; set; }

    [JsonPropertyName("latitude")]
    public double? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double? Longitude { get; set; }

    [JsonPropertyName("elevation")]
    public int? Elevation { get; set; }

    [JsonPropertyName("distance")]
    public double? Distance { get; set; }
}