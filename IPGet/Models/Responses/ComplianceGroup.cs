using System.Text.Json.Serialization;

namespace IPGet.Models.Responses;

/// <summary>
/// Legal compliance and regulatory information
/// </summary>
public class ComplianceGroup
{
    [JsonPropertyName("entityCode")]
    public string? EntityCode { get; set; }

    [JsonPropertyName("entityName")]
    public string? EntityName { get; set; }

    [JsonPropertyName("isHighRisk")]
    public bool? IsHighRisk { get; set; }

    [JsonPropertyName("isSanctioned")]
    public bool? IsSanctioned { get; set; }

    [JsonPropertyName("gdprApplies")]
    public bool? GdprApplies { get; set; }

    [JsonPropertyName("ccpaApplies")]
    public bool? CcpaApplies { get; set; }

    [JsonPropertyName("privacyLaw")]
    public string? PrivacyLaw { get; set; }

    [JsonPropertyName("cookieConsentRequired")]
    public bool? CookieConsentRequired { get; set; }

    [JsonPropertyName("ageVerificationRequired")]
    public bool? AgeVerificationRequired { get; set; }

    [JsonPropertyName("taxRates")]
    public TaxRates? TaxRates { get; set; }

    [JsonPropertyName("travelAdvisory")]
    public TravelAdvisory? TravelAdvisory { get; set; }
}

public class TaxRates
{
    [JsonPropertyName("zipCode")]
    public string? ZipCode { get; set; }

    [JsonPropertyName("region")]
    public string? Region { get; set; }

    [JsonPropertyName("stateRate")]
    public double? StateRate { get; set; }

    [JsonPropertyName("countyRate")]
    public double? CountyRate { get; set; }

    [JsonPropertyName("cityRate")]
    public double? CityRate { get; set; }

    [JsonPropertyName("specialRate")]
    public double? SpecialRate { get; set; }

    [JsonPropertyName("combinedRate")]
    public double? CombinedRate { get; set; }
}

public class TravelAdvisory
{
    [JsonPropertyName("level")]
    public int? Level { get; set; }

    [JsonPropertyName("levelText")]
    public string? LevelText { get; set; }

    [JsonPropertyName("dateIssued")]
    public string? DateIssued { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("risks")]
    public List<TravelRisk>? Risks { get; set; }
}

public class TravelRisk
{
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}