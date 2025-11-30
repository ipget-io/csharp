using System.Text.Json.Serialization;

namespace IPGet.Models.Responses;

/// <summary>
/// Time, timezone, and holiday information
/// </summary>
public class TemporalGroup
{
    [JsonPropertyName("timezone")]
    public string? Timezone { get; set; }

    [JsonPropertyName("utcOffset")]
    public string? UtcOffset { get; set; }

    [JsonPropertyName("currentTime")]
    public string? CurrentTime { get; set; }

    [JsonPropertyName("rawOffset")]
    public double? RawOffset { get; set; }

    [JsonPropertyName("dstOffset")]
    public double? DstOffset { get; set; }

    [JsonPropertyName("hasDaylightSaving")]
    public bool? HasDaylightSaving { get; set; }

    [JsonPropertyName("upcomingHolidays")]
    public List<Holiday>? UpcomingHolidays { get; set; }
}

public class Holiday
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("startDate")]
    public string? StartDate { get; set; }

    [JsonPropertyName("endDate")]
    public string? EndDate { get; set; }

    [JsonPropertyName("duration")]
    public int? Duration { get; set; }

    [JsonPropertyName("isPublic")]
    public bool? IsPublic { get; set; }

    [JsonPropertyName("isGovernment")]
    public bool? IsGovernment { get; set; }
}