using System.Text.Json.Serialization;

namespace IPGet.Models.Responses;

/// <summary>
/// Currency, language, and cultural localization data
/// </summary>
public class LocalizationGroup
{
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    [JsonPropertyName("currencyName")]
    public string? CurrencyName { get; set; }

    [JsonPropertyName("currencySymbol")]
    public string? CurrencySymbol { get; set; }

    [JsonPropertyName("measurementSystem")]
    public string? MeasurementSystem { get; set; }

    [JsonPropertyName("domainCode")]
    public string? DomainCode { get; set; }

    [JsonPropertyName("primaryLanguage")]
    public Language? PrimaryLanguage { get; set; }

    [JsonPropertyName("languages")]
    public List<Language>? Languages { get; set; }
}

public class Language
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}