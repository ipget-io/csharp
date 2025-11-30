using System.Text.Json.Serialization;

namespace IPGet.Models.Responses;

/// <summary>
/// Response for /me endpoint containing requester's IP information
/// </summary>
public class MeResponse
{
    [JsonPropertyName("location")]
    public LocationGroup? Location { get; set; }

    [JsonPropertyName("network")]
    public NetworkGroup? Network { get; set; }
}