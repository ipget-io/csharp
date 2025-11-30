using System.Text.Json.Serialization;

namespace IPGet.Models.Responses;

/// <summary>
/// Current weather conditions and forecast
/// </summary>
public class WeatherGroup
{
    [JsonPropertyName("current")]
    public CurrentWeather? Current { get; set; }

    [JsonPropertyName("forecast")]
    public List<WeatherForecast>? Forecast { get; set; }
}

public class CurrentWeather
{
    [JsonPropertyName("temp")]
    public double? Temp { get; set; }

    [JsonPropertyName("feelsLike")]
    public double? FeelsLike { get; set; }

    [JsonPropertyName("conditions")]
    public string? Conditions { get; set; }

    [JsonPropertyName("humidity")]
    public int? Humidity { get; set; }

    [JsonPropertyName("visibility")]
    public double? Visibility { get; set; }

    [JsonPropertyName("precipitation")]
    public double? Precipitation { get; set; }

    [JsonPropertyName("uv")]
    public int? Uv { get; set; }

    [JsonPropertyName("wind")]
    public WindData? Wind { get; set; }

    [JsonPropertyName("aqi")]
    public AirQualityIndex? Aqi { get; set; }

    [JsonPropertyName("pollen")]
    public PollenData? Pollen { get; set; }
}

public class WindData
{
    [JsonPropertyName("speed")]
    public double? Speed { get; set; }

    [JsonPropertyName("gusts")]
    public double? Gusts { get; set; }

    [JsonPropertyName("direction")]
    public string? Direction { get; set; }
}

public class AirQualityIndex
{
    [JsonPropertyName("index")]
    public int? Index { get; set; }

    [JsonPropertyName("label")]
    public string? Label { get; set; }

    [JsonPropertyName("pm2_5")]
    public double? Pm2_5 { get; set; }

    [JsonPropertyName("pm10")]
    public double? Pm10 { get; set; }
}

public class PollenData
{
    [JsonPropertyName("total")]
    public int? Total { get; set; }

    [JsonPropertyName("tree")]
    public int? Tree { get; set; }

    [JsonPropertyName("grass")]
    public int? Grass { get; set; }

    [JsonPropertyName("weed")]
    public int? Weed { get; set; }
}

public class WeatherForecast
{
    [JsonPropertyName("date")]
    public string? Date { get; set; }

    [JsonPropertyName("high")]
    public double? High { get; set; }

    [JsonPropertyName("low")]
    public double? Low { get; set; }

    [JsonPropertyName("conditions")]
    public string? Conditions { get; set; }

    [JsonPropertyName("precipChance")]
    public int? PrecipChance { get; set; }

    [JsonPropertyName("precipAmount")]
    public double? PrecipAmount { get; set; }

    [JsonPropertyName("wind")]
    public double? Wind { get; set; }
}