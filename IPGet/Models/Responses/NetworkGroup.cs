using System.Text.Json.Serialization;

namespace IPGet.Models.Responses;

/// <summary>
/// Network and ASN information
/// </summary>
public class NetworkGroup
{
    [JsonPropertyName("ip")]
    public string? Ip { get; set; }

    [JsonPropertyName("number")]
    public string? Number { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("orgName")]
    public string? OrgName { get; set; }

    [JsonPropertyName("domain")]
    public string? Domain { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }

    [JsonPropertyName("route")]
    public string? Route { get; set; }

    [JsonPropertyName("abuse")]
    public AbuseContact? Abuse { get; set; }

    [JsonPropertyName("contact")]
    public List<TechnicalContact>? Contact { get; set; }
}

public class AbuseContact
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }
}

public class TechnicalContact
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("role")]
    public string? Role { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("fax")]
    public string? Fax { get; set; }
}