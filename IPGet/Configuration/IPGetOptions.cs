namespace IPGet.Configuration;

/// <summary>
/// Configuration options for IPGet API client
/// </summary>
public class IPGetOptions
{
    /// <summary>
    /// API base URL. Default: https://api.ipget.io
    /// </summary>
    public string BaseUrl { get; set; } = "https://api.ipget.io";

    /// <summary>
    /// API bearer token for authentication
    /// </summary>
    public string ApiToken { get; set; } = string.Empty;

    /// <summary>
    /// HTTP request timeout in seconds. Default: 30
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Enable automatic retry on transient failures. Default: true
    /// </summary>
    public bool EnableRetry { get; set; } = true;

    /// <summary>
    /// Maximum number of retry attempts. Default: 3
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>
    /// Validates the configuration options
    /// </summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(ApiToken))
        {
            throw new ArgumentException("API token is required", nameof(ApiToken));
        }

        if (string.IsNullOrWhiteSpace(BaseUrl))
        {
            throw new ArgumentException("Base URL is required", nameof(BaseUrl));
        }

        if (TimeoutSeconds <= 0)
        {
            throw new ArgumentException("Timeout must be greater than 0", nameof(TimeoutSeconds));
        }
    }
}