using System.Text.Json.Serialization;

namespace IPGet.Models.Responses;

/// <summary>
/// Threat intelligence and security classification data
/// </summary>
public class SecurityGroup
{
    [JsonPropertyName("ip")]
    public string Ip { get; set; } = string.Empty;

    [JsonPropertyName("threatLevel")]
    public string? ThreatLevel { get; set; }

    [JsonPropertyName("confidence")]
    public string? Confidence { get; set; }

    [JsonPropertyName("recommendedAction")]
    public string? RecommendedAction { get; set; }

    [JsonPropertyName("isMalware")]
    public bool IsMalware { get; set; }

    [JsonPropertyName("isBotnet")]
    public bool IsBotnet { get; set; }

    [JsonPropertyName("isSpam")]
    public bool IsSpam { get; set; }

    [JsonPropertyName("isScanner")]
    public bool IsScanner { get; set; }

    [JsonPropertyName("isBruteForce")]
    public bool IsBruteForce { get; set; }

    [JsonPropertyName("isCompromised")]
    public bool IsCompromised { get; set; }

    [JsonPropertyName("isWebAttacker")]
    public bool IsWebAttacker { get; set; }

    [JsonPropertyName("isDatacenter")]
    public bool IsDatacenter { get; set; }

    [JsonPropertyName("isProxy")]
    public bool IsProxy { get; set; }

    [JsonPropertyName("isTor")]
    public bool IsTor { get; set; }

    [JsonPropertyName("isAnonymizer")]
    public bool IsAnonymizer { get; set; }

    [JsonPropertyName("isBogon")]
    public bool IsBogon { get; set; }

    [JsonPropertyName("isGov")]
    public bool IsGov { get; set; }

    [JsonPropertyName("isEdu")]
    public bool IsEdu { get; set; }

    /// <summary>
    /// Checks if the IP has any threat indicators
    /// </summary>
    public bool HasThreat => IsMalware || IsBotnet || IsSpam || IsScanner || 
                             IsBruteForce || IsCompromised || IsWebAttacker;

    /// <summary>
    /// Checks if blocking is recommended
    /// </summary>
    public bool ShouldBlock => RecommendedAction?.ToLower() == "block";
}