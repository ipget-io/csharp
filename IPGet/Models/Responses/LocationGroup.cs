using System.Text.Json.Serialization;

namespace IPGet.Models.Responses;

/// <summary>
/// Geographic location information
/// </summary>
public class LocationGroup
{
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    [JsonPropertyName("countryName")]
    public string? CountryName { get; set; }

    [JsonPropertyName("areaSqKm")]
    public int? AreaSqKm { get; set; }

    [JsonPropertyName("callingCode")]
    public string? CallingCode { get; set; }

    [JsonPropertyName("postalCodeFormat")]
    public string? PostalCodeFormat { get; set; }

    [JsonPropertyName("region")]
    public string? Region { get; set; }

    [JsonPropertyName("regionName")]
    public string? RegionName { get; set; }

    [JsonPropertyName("district")]
    public string? District { get; set; }

    [JsonPropertyName("districtName")]
    public string? DistrictName { get; set; }

    [JsonPropertyName("city")]
    public string? City { get; set; }

    [JsonPropertyName("zipCode")]
    public string? ZipCode { get; set; }

    [JsonPropertyName("latitude")]
    public double? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double? Longitude { get; set; }

    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    [JsonPropertyName("population")]
    public int? Population { get; set; }

    [JsonPropertyName("elevation")]
    public int? Elevation { get; set; }
}