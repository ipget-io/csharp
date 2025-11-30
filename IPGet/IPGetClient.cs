using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using IPGet.Configuration;
using IPGet.Exceptions;
using IPGet.Models.Errors;
using IPGet.Models.Requests;
using IPGet.Models.Responses;
using Microsoft.Extensions.Options;

namespace IPGet;

/// <summary>
/// IPGet API client for IP geolocation and intelligence
/// </summary>
public interface IIPGetClient
{
    // Self endpoint
    Task<MeResponse> GetMeAsync(CancellationToken cancellationToken = default);

    // Primary lookup methods
    Task<IPLookupResponse> LookupAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<IPLookupResponse> LookupAsync(LookupRequest request, CancellationToken cancellationToken = default);

    // Simplified endpoint methods
    Task<LocationGroup> GetLocationAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<NetworkGroup> GetNetworkAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<SecurityGroup> GetSecurityAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<WeatherGroup> GetWeatherAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<List<Airport>> GetAirportsAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<LocalizationGroup> GetLocalizationAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<TemporalGroup> GetTemporalAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<ComplianceGroup> GetComplianceAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<DemographicsGroup> GetDemographicsAsync(string ipAddress, CancellationToken cancellationToken = default);

    // Composite endpoints
    Task<IPLookupResponse> GetCoreAsync(string ipAddress, CancellationToken cancellationToken = default);
    Task<IPLookupResponse> GetLocationAndSecurityAsync(string ipAddress, CancellationToken cancellationToken = default);
}

/// <summary>
/// IPGet API client implementation
/// </summary>
public class IPGetClient : IIPGetClient
{
    private readonly HttpClient _httpClient;
    private readonly IPGetOptions _options;
    private readonly JsonSerializerOptions _jsonOptions;

    public IPGetClient(HttpClient httpClient, IOptions<IPGetOptions> options)
    {
        _options = options.Value;
        _options.Validate();

        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
        _httpClient.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", _options.ApiToken);
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
    }

    #region Primary Lookup Methods

    /// <summary>
    /// Lookup IP information with all available data groups
    /// </summary>
    public async Task<IPLookupResponse> LookupAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        return await LookupAsync(new LookupRequest { IpAddress = ipAddress }, cancellationToken);
    }

    /// <summary>
    /// Lookup IP information with specified data groups
    /// </summary>
    public async Task<IPLookupResponse> LookupAsync(LookupRequest request, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(request.IpAddress);

        var url = $"/lookup/{request.IpAddress}";
        var groupsParam = request.GetGroupsParameter();
        if (!string.IsNullOrEmpty(groupsParam))
        {
            url += $"?groups={groupsParam}";
        }

        return await ExecuteRequestAsync<IPLookupResponse>(url, cancellationToken);
    }

    #endregion

    #region Simplified Endpoint Methods

    /// <summary>
    /// Get location data for an IP address
    /// </summary>
    public async Task<LocationGroup> GetLocationAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(ipAddress);
        var response = await ExecuteRequestAsync<LocationResponse>(
            $"/lookup/{ipAddress}/location", cancellationToken);
        return response.Location ?? new LocationGroup();
    }

    /// <summary>
    /// Get network data for an IP address
    /// </summary>
    public async Task<NetworkGroup> GetNetworkAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(ipAddress);
        var response = await ExecuteRequestAsync<NetworkResponse>(
            $"/lookup/{ipAddress}/network", cancellationToken);
        return response.Network ?? new NetworkGroup();
    }

    /// <summary>
    /// Get security intelligence for an IP address
    /// </summary>
    public async Task<SecurityGroup> GetSecurityAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(ipAddress);
        var response = await ExecuteRequestAsync<SecurityResponse>(
            $"/lookup/{ipAddress}/security", cancellationToken);
        return response.Security ?? new SecurityGroup();
    }

    /// <summary>
    /// Get weather data for an IP address
    /// </summary>
    public async Task<WeatherGroup> GetWeatherAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(ipAddress);
        var response = await ExecuteRequestAsync<WeatherResponse>(
            $"/lookup/{ipAddress}/weather", cancellationToken);
        return response.Weather ?? new WeatherGroup();
    }

    /// <summary>
    /// Get nearby airports for an IP address
    /// </summary>
    public async Task<List<Airport>> GetAirportsAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(ipAddress);
        var response = await ExecuteRequestAsync<AirportsResponse>(
            $"/lookup/{ipAddress}/airports", cancellationToken);
        return response.Airports ?? new List<Airport>();
    }

    /// <summary>
    /// Get localization data for an IP address
    /// </summary>
    public async Task<LocalizationGroup> GetLocalizationAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(ipAddress);
        var response = await ExecuteRequestAsync<LocalizationResponse>(
            $"/lookup/{ipAddress}/localization", cancellationToken);
        return response.Localization ?? new LocalizationGroup();
    }

    /// <summary>
    /// Get temporal data for an IP address
    /// </summary>
    public async Task<TemporalGroup> GetTemporalAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(ipAddress);
        var response = await ExecuteRequestAsync<TemporalResponse>(
            $"/lookup/{ipAddress}/temporal", cancellationToken);
        return response.Temporal ?? new TemporalGroup();
    }

    /// <summary>
    /// Get compliance data for an IP address
    /// </summary>
    public async Task<ComplianceGroup> GetComplianceAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(ipAddress);
        var response = await ExecuteRequestAsync<ComplianceResponse>(
            $"/lookup/{ipAddress}/compliance", cancellationToken);
        return response.Compliance ?? new ComplianceGroup();
    }

    /// <summary>
    /// Get demographics data for an IP address
    /// </summary>
    public async Task<DemographicsGroup> GetDemographicsAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(ipAddress);
        var response = await ExecuteRequestAsync<DemographicsResponse>(
            $"/lookup/{ipAddress}/demographics", cancellationToken);
        return response.Demographics ?? new DemographicsGroup();
    }

    #endregion

    #region Composite Endpoints

    /// <summary>
    /// Get core intelligence data (location, network, security)
    /// </summary>
    public async Task<IPLookupResponse> GetCoreAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(ipAddress);
        return await ExecuteRequestAsync<IPLookupResponse>(
            $"/lookup/{ipAddress}/core", cancellationToken);
    }

    /// <summary>
    /// Get location and security data combined
    /// </summary>
    public async Task<IPLookupResponse> GetLocationAndSecurityAsync(string ipAddress, CancellationToken cancellationToken = default)
    {
        ValidateIpAddress(ipAddress);
        return await ExecuteRequestAsync<IPLookupResponse>(
            $"/lookup/{ipAddress}/location_security", cancellationToken);
    }

    #endregion

    #region Self Endpoint

    /// <summary>
    /// Get your own IP information (does not count against API credits)
    /// </summary>
    public async Task<MeResponse> GetMeAsync(CancellationToken cancellationToken = default)
    {
        return await ExecuteRequestAsync<MeResponse>("/me", cancellationToken);
    }

    #endregion

    #region Helper Methods

    private async Task<T> ExecuteRequestAsync<T>(string url, CancellationToken cancellationToken)
    {
        try
        {
            var response = await _httpClient.GetAsync(url, cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<T>(_jsonOptions, cancellationToken);
                return result ?? throw new IPGetException("Received null response from API");
            }

            await HandleErrorResponseAsync(response, cancellationToken);
            throw new IPGetException("Unexpected error occurred");
        }
        catch (HttpRequestException ex)
        {
            throw new IPGetException("Network error occurred while calling IPGet API", ex);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            throw new IPGetException("Request timed out", ex);
        }
        catch (IPGetException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new IPGetException("Unexpected error occurred", ex);
        }
    }

    private async Task HandleErrorResponseAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        ErrorResponse? errorResponse = null;
        
        try
        {
            errorResponse = await response.Content.ReadFromJsonAsync<ErrorResponse>(_jsonOptions, cancellationToken);
        }
        catch
        {
            // If we can't parse the error response, we'll use default message
        }

        var errorMessage = errorResponse?.Message ?? "Unknown error occurred";
        var errorCode = errorResponse?.ErrorCode ?? "UNKNOWN_ERROR";

        throw response.StatusCode switch
        {
            HttpStatusCode.BadRequest => new IPGetValidationException(errorMessage, errorCode),
            HttpStatusCode.Unauthorized => new IPGetAuthenticationException(errorMessage, errorCode),
            HttpStatusCode.PaymentRequired => new IPGetInsufficientCreditsException(errorMessage),
            HttpStatusCode.Forbidden => new IPGetException(errorMessage, errorCode, 403),
            HttpStatusCode.TooManyRequests => new IPGetRateLimitException(errorMessage),
            HttpStatusCode.RequestTimeout => new IPGetException(errorMessage, errorCode, 408),
            HttpStatusCode.InternalServerError => new IPGetException(errorMessage, errorCode, 500),
            HttpStatusCode.ServiceUnavailable => new IPGetException(errorMessage, errorCode, 503),
            _ => new IPGetException(errorMessage, errorCode, (int)response.StatusCode)
        };
    }

    private static void ValidateIpAddress(string ipAddress)
    {
        if (string.IsNullOrWhiteSpace(ipAddress))
        {
            throw new ArgumentException("IP address cannot be null or empty", nameof(ipAddress));
        }

        if (!System.Net.IPAddress.TryParse(ipAddress, out _))
        {
            throw new ArgumentException($"Invalid IP address format: {ipAddress}", nameof(ipAddress));
        }
    }

    #endregion

    #region Response Wrapper Classes

    private class LocationResponse { public LocationGroup? Location { get; set; } }
    private class NetworkResponse { public NetworkGroup? Network { get; set; } }
    private class SecurityResponse { public SecurityGroup? Security { get; set; } }
    private class WeatherResponse { public WeatherGroup? Weather { get; set; } }
    private class AirportsResponse { public List<Airport>? Airports { get; set; } }
    private class LocalizationResponse { public LocalizationGroup? Localization { get; set; } }
    private class TemporalResponse { public TemporalGroup? Temporal { get; set; } }
    private class ComplianceResponse { public ComplianceGroup? Compliance { get; set; } }
    private class DemographicsResponse { public DemographicsGroup? Demographics { get; set; } }

    #endregion
}