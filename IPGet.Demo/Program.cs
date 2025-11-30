using System.Text;
using IPGet;
using IPGet.Configuration;
using IPGet.Exceptions;
using IPGet.Models.Requests;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace IPGet.Demo;

class Program
{
    private static readonly string[] TestIpAddresses = 
    {
        "8.8.8.8",           // Google DNS
        "89.248.163.48",     // European IP
        "192.168.1.1",       // Private IP (will likely fail)
        "185.213.154.180"    // Another test IP
    };

    private static readonly StringBuilder Output = new();
    private static readonly string OutputFile = "output.txt";

    static async Task Main(string[] args)
    {
        Console.WriteLine("IPGet SDK - Comprehensive Endpoint Demonstration");
        Console.WriteLine("=================================================\n");

        // Load configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var apiToken = configuration["IPGet:ApiToken"];
        if (string.IsNullOrWhiteSpace(apiToken) || apiToken == "your-api-token-here")
        {
            Console.WriteLine("ERROR: Please set your API token in appsettings.json");
            return;
        }

        // Initialize IPGet client
        var options = new IPGetOptions 
        { 
            ApiToken = apiToken,
            TimeoutSeconds = 30
        };
        
        var httpClient = new HttpClient();
        var client = new IPGetClient(httpClient, Options.Create(options));

        Log("IPGet SDK Demonstration");
        Log("======================");
        Log($"Timestamp: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC");
        Log($"SDK Version: 1.1.0");
        Log($"Test IP Addresses: {string.Join(", ", TestIpAddresses)}");
        Log("");

        try
        {
            // Test 1: GetMeAsync - Your own IP (free endpoint)
            await TestGetMeAsync(client);

            // Test 2-14: Test all endpoints for each IP address
            foreach (var ipAddress in TestIpAddresses)
            {
                Log($"\n{'='*80}");
                Log($"TESTING IP ADDRESS: {ipAddress}");
                Log($"{'='*80}\n");

                await TestLookupAsync(client, ipAddress);
                await TestGetLocationAsync(client, ipAddress);
                await TestGetNetworkAsync(client, ipAddress);
                await TestGetSecurityAsync(client, ipAddress);
                await TestGetWeatherAsync(client, ipAddress);
                await TestGetAirportsAsync(client, ipAddress);
                await TestGetLocalizationAsync(client, ipAddress);
                await TestGetTemporalAsync(client, ipAddress);
                await TestGetComplianceAsync(client, ipAddress);
                await TestGetDemographicsAsync(client, ipAddress);
                await TestGetCoreAsync(client, ipAddress);
                await TestGetLocationAndSecurityAsync(client, ipAddress);
                await TestLookupWithSpecificGroups(client, ipAddress);
            }

            Log("\n" + "=".PadRight(80, '='));
            Log("All tests completed successfully!");
            Log("=".PadRight(80, '='));
        }
        catch (Exception ex)
        {
            Log($"\nFATAL ERROR: {ex.Message}");
            Log($"Stack Trace: {ex.StackTrace}");
        }
        finally
        {
            // Write output to file
            await File.WriteAllTextAsync(OutputFile, Output.ToString());
            Console.WriteLine($"\n\nResults written to: {OutputFile}");
        }
    }

    #region Test Methods

    static async Task TestGetMeAsync(IIPGetClient client)
    {
        Log("\n[TEST] GetMeAsync - Get Your Own IP Information (Free Endpoint)");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var me = await client.GetMeAsync();
            
            Log("✓ Success!");
            Log($"  Your IP: {me.Network?.Ip}");
            Log($"  Location: {me.Location?.City}, {me.Location?.RegionName}, {me.Location?.CountryName}");
            Log($"  Coordinates: {me.Location?.Latitude}, {me.Location?.Longitude}");
            Log($"  ISP: {me.Network?.OrgName}");
            Log($"  ASN: {me.Network?.Number} ({me.Network?.Name})");
        }
        catch (Exception ex)
        {
            LogError("GetMeAsync", ex);
        }
    }

    static async Task TestLookupAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] LookupAsync - Full Lookup (All Data Groups)");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var result = await client.LookupAsync(ipAddress);
            
            Log("✓ Success!");
            LogLocationData(result.Location);
            LogNetworkData(result.Network);
            LogSecurityData(result.Security);
            LogWeatherData(result.Weather);
            LogAirportsData(result.Airports);
            LogLocalizationData(result.Localization);
            LogTemporalData(result.Temporal);
            LogComplianceData(result.Compliance);
            LogDemographicsData(result.Demographics);
        }
        catch (Exception ex)
        {
            LogError($"LookupAsync({ipAddress})", ex);
        }
    }

    static async Task TestGetLocationAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] GetLocationAsync - Geographic Location Only");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var location = await client.GetLocationAsync(ipAddress);
            
            Log("✓ Success!");
            LogLocationData(location);
        }
        catch (Exception ex)
        {
            LogError($"GetLocationAsync({ipAddress})", ex);
        }
    }

    static async Task TestGetNetworkAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] GetNetworkAsync - Network and ASN Information");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var network = await client.GetNetworkAsync(ipAddress);
            
            Log("✓ Success!");
            LogNetworkData(network);
        }
        catch (Exception ex)
        {
            LogError($"GetNetworkAsync({ipAddress})", ex);
        }
    }

    static async Task TestGetSecurityAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] GetSecurityAsync - Threat Intelligence");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var security = await client.GetSecurityAsync(ipAddress);
            
            Log("✓ Success!");
            LogSecurityData(security);
        }
        catch (Exception ex)
        {
            LogError($"GetSecurityAsync({ipAddress})", ex);
        }
    }

    static async Task TestGetWeatherAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] GetWeatherAsync - Weather Data");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var weather = await client.GetWeatherAsync(ipAddress);
            
            Log("✓ Success!");
            LogWeatherData(weather);
        }
        catch (Exception ex)
        {
            LogError($"GetWeatherAsync({ipAddress})", ex);
        }
    }

    static async Task TestGetAirportsAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] GetAirportsAsync - Nearby Airports");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var airports = await client.GetAirportsAsync(ipAddress);
            
            Log("✓ Success!");
            LogAirportsData(airports);
        }
        catch (Exception ex)
        {
            LogError($"GetAirportsAsync({ipAddress})", ex);
        }
    }

    static async Task TestGetLocalizationAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] GetLocalizationAsync - Currency and Language");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var localization = await client.GetLocalizationAsync(ipAddress);
            
            Log("✓ Success!");
            LogLocalizationData(localization);
        }
        catch (Exception ex)
        {
            LogError($"GetLocalizationAsync({ipAddress})", ex);
        }
    }

    static async Task TestGetTemporalAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] GetTemporalAsync - Timezone and Holidays");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var temporal = await client.GetTemporalAsync(ipAddress);
            
            Log("✓ Success!");
            LogTemporalData(temporal);
        }
        catch (Exception ex)
        {
            LogError($"GetTemporalAsync({ipAddress})", ex);
        }
    }

    static async Task TestGetComplianceAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] GetComplianceAsync - Legal Compliance");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var compliance = await client.GetComplianceAsync(ipAddress);
            
            Log("✓ Success!");
            LogComplianceData(compliance);
        }
        catch (Exception ex)
        {
            LogError($"GetComplianceAsync({ipAddress})", ex);
        }
    }

    static async Task TestGetDemographicsAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] GetDemographicsAsync - Population Statistics");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var demographics = await client.GetDemographicsAsync(ipAddress);
            
            Log("✓ Success!");
            LogDemographicsData(demographics);
        }
        catch (Exception ex)
        {
            LogError($"GetDemographicsAsync({ipAddress})", ex);
        }
    }

    static async Task TestGetCoreAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] GetCoreAsync - Core Intelligence (Location + Network + Security)");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var core = await client.GetCoreAsync(ipAddress);
            
            Log("✓ Success!");
            Log("  Core data includes:");
            if (core.Location != null) Log("    • Location ✓");
            if (core.Network != null) Log("    • Network ✓");
            if (core.Security != null) Log("    • Security ✓");
        }
        catch (Exception ex)
        {
            LogError($"GetCoreAsync({ipAddress})", ex);
        }
    }

    static async Task TestGetLocationAndSecurityAsync(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] GetLocationAndSecurityAsync - Location + Security Combined");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var result = await client.GetLocationAndSecurityAsync(ipAddress);
            
            Log("✓ Success!");
            Log("  Combined data includes:");
            if (result.Location != null) Log("    • Location ✓");
            if (result.Security != null) Log("    • Security ✓");
        }
        catch (Exception ex)
        {
            LogError($"GetLocationAndSecurityAsync({ipAddress})", ex);
        }
    }

    static async Task TestLookupWithSpecificGroups(IIPGetClient client, string ipAddress)
    {
        Log("\n[TEST] LookupAsync with Specific Groups - Custom Data Selection");
        Log("-".PadRight(80, '-'));
        
        try
        {
            var request = new LookupRequest
            {
                IpAddress = ipAddress,
                Groups = new List<string>
                {
                    DataGroups.Location,
                    DataGroups.Security,
                    DataGroups.Demographics
                }
            };

            var result = await client.LookupAsync(request);
            
            Log("✓ Success!");
            Log($"  Requested groups: {string.Join(", ", request.Groups)}");
            Log("  Received data:");
            if (result.Location != null) Log("    • Location ✓");
            if (result.Security != null) Log("    • Security ✓");
            if (result.Demographics != null) Log("    • Demographics ✓");
        }
        catch (Exception ex)
        {
            LogError($"LookupAsync with groups ({ipAddress})", ex);
        }
    }

    #endregion

    #region Logging Helper Methods

    static void LogLocationData(IPGet.Models.Responses.LocationGroup? location)
    {
        if (location == null) return;
        
        Log("  [Location Data]");
        Log($"    Country: {location.CountryName} ({location.Country})");
        Log($"    Region: {location.RegionName} ({location.Region})");
        if (!string.IsNullOrEmpty(location.District))
            Log($"    District: {location.DistrictName} ({location.District})");
        Log($"    City: {location.City}");
        Log($"    ZIP Code: {location.ZipCode}");
        Log($"    Coordinates: {location.Latitude}, {location.Longitude}");
        Log($"    Timezone: {location.Timezone}");
        if (location.Population.HasValue)
            Log($"    Population: {location.Population:N0}");
        if (location.Elevation.HasValue)
            Log($"    Elevation: {location.Elevation}m");
        if (location.AreaSqKm.HasValue)
            Log($"    Area: {location.AreaSqKm:N0} km²");
    }

    static void LogNetworkData(IPGet.Models.Responses.NetworkGroup? network)
    {
        if (network == null) return;
        
        Log("  [Network Data]");
        Log($"    IP: {network.Ip}");
        Log($"    ASN: {network.Number} - {network.Name}");
        Log($"    Organization: {network.OrgName}");
        Log($"    Domain: {network.Domain}");
        Log($"    Route: {network.Route}");
        if (network.Abuse != null)
        {
            Log($"    Abuse Contact: {network.Abuse.Email}");
        }
    }

    static void LogSecurityData(IPGet.Models.Responses.SecurityGroup? security)
    {
        if (security == null) return;
        
        Log("  [Security Data]");
        Log($"    IP: {security.Ip}");
        Log($"    Threat Level: {security.ThreatLevel}");
        Log($"    Confidence: {security.Confidence}");
        Log($"    Recommended Action: {security.RecommendedAction}");
        Log($"    Should Block: {security.ShouldBlock}");
        Log($"    Has Threat: {security.HasThreat}");
        Log("    Threat Indicators:");
        Log($"      • Malware: {security.IsMalware}");
        Log($"      • Botnet: {security.IsBotnet}");
        Log($"      • Spam: {security.IsSpam}");
        Log($"      • Scanner: {security.IsScanner}");
        Log($"      • Brute Force: {security.IsBruteForce}");
        Log($"      • Compromised: {security.IsCompromised}");
        Log($"      • Web Attacker: {security.IsWebAttacker}");
        Log("    Network Type:");
        Log($"      • Datacenter: {security.IsDatacenter}");
        Log($"      • Proxy: {security.IsProxy}");
        Log($"      • Tor: {security.IsTor}");
        Log($"      • Anonymizer: {security.IsAnonymizer}");
        Log($"      • Government: {security.IsGov}");
        Log($"      • Education: {security.IsEdu}");
    }

    static void LogWeatherData(IPGet.Models.Responses.WeatherGroup? weather)
    {
        if (weather == null) return;
        
        Log("  [Weather Data]");
        if (weather.Current != null)
        {
            Log("    Current Conditions:");
            Log($"      Temperature: {weather.Current.Temp}°F (Feels like: {weather.Current.FeelsLike}°F)");
            Log($"      Conditions: {weather.Current.Conditions}");
            Log($"      Humidity: {weather.Current.Humidity}%");
            Log($"      Visibility: {weather.Current.Visibility} mi");
            Log($"      UV Index: {weather.Current.Uv}");
            
            if (weather.Current.Wind != null)
            {
                Log($"      Wind: {weather.Current.Wind.Speed} mph {weather.Current.Wind.Direction}");
                if (weather.Current.Wind.Gusts.HasValue)
                    Log($"      Gusts: {weather.Current.Wind.Gusts} mph");
            }
            
            if (weather.Current.Aqi != null)
            {
                Log($"      Air Quality: {weather.Current.Aqi.Label} (Index: {weather.Current.Aqi.Index})");
            }
        }
        
        if (weather.Forecast != null && weather.Forecast.Any())
        {
            Log($"    Forecast ({weather.Forecast.Count} days):");
            foreach (var day in weather.Forecast.Take(3))
            {
                Log($"      {day.Date}: {day.Conditions}, High: {day.High}°F, Low: {day.Low}°F, Precip: {day.PrecipChance}%");
            }
        }
    }

    static void LogAirportsData(List<IPGet.Models.Responses.Airport>? airports)
    {
        if (airports == null || !airports.Any()) 
        {
            Log("  [Airports Data] No airports found");
            return;
        }
        
        Log($"  [Airports Data] {airports.Count} nearby airport(s):");
        foreach (var airport in airports.Take(5))
        {
            Log($"    • {airport.Name} ({airport.IataCode})");
            Log($"      Type: {airport.Type}, Distance: {airport.Distance:F1} km");
            Log($"      Location: {airport.Municipality}, Elevation: {airport.Elevation}ft");
        }
    }

    static void LogLocalizationData(IPGet.Models.Responses.LocalizationGroup? localization)
    {
        if (localization == null) return;
        
        Log("  [Localization Data]");
        Log($"    Currency: {localization.CurrencyName} ({localization.Currency}) {localization.CurrencySymbol}");
        Log($"    Measurement System: {localization.MeasurementSystem}");
        Log($"    Domain Code: {localization.DomainCode}");
        if (localization.PrimaryLanguage != null)
        {
            Log($"    Primary Language: {localization.PrimaryLanguage.Name} ({localization.PrimaryLanguage.Code})");
        }
        if (localization.Languages != null && localization.Languages.Any())
        {
            Log($"    All Languages: {string.Join(", ", localization.Languages.Select(l => l.Name))}");
        }
    }

    static void LogTemporalData(IPGet.Models.Responses.TemporalGroup? temporal)
    {
        if (temporal == null) return;
        
        Log("  [Temporal Data]");
        Log($"    Timezone: {temporal.Timezone}");
        Log($"    UTC Offset: {temporal.UtcOffset}");
        Log($"    Current Time: {temporal.CurrentTime}");
        Log($"    Daylight Saving: {temporal.HasDaylightSaving}");
        
        if (temporal.UpcomingHolidays != null && temporal.UpcomingHolidays.Any())
        {
            Log($"    Upcoming Holidays ({temporal.UpcomingHolidays.Count}):");
            foreach (var holiday in temporal.UpcomingHolidays.Take(5))
            {
                Log($"      • {holiday.Name} ({holiday.StartDate})");
            }
        }
    }

    static void LogComplianceData(IPGet.Models.Responses.ComplianceGroup? compliance)
    {
        if (compliance == null) return;
        
        Log("  [Compliance Data]");
        Log($"    Entity: {compliance.EntityName} ({compliance.EntityCode})");
        Log($"    High Risk: {compliance.IsHighRisk}");
        Log($"    Sanctioned: {compliance.IsSanctioned}");
        Log("    Privacy Regulations:");
        Log($"      • GDPR Applies: {compliance.GdprApplies}");
        Log($"      • CCPA Applies: {compliance.CcpaApplies}");
        Log($"      • Privacy Law: {compliance.PrivacyLaw}");
        Log($"      • Cookie Consent Required: {compliance.CookieConsentRequired}");
        Log($"      • Age Verification Required: {compliance.AgeVerificationRequired}");
        
        if (compliance.TaxRates != null)
        {
            Log("    Tax Rates:");
            Log($"      ZIP: {compliance.TaxRates.ZipCode}, Region: {compliance.TaxRates.Region}");
            Log($"      Combined Rate: {compliance.TaxRates.CombinedRate:P2}");
            Log($"      (State: {compliance.TaxRates.StateRate:P2}, County: {compliance.TaxRates.CountyRate:P2}, City: {compliance.TaxRates.CityRate:P2})");
        }
        
        if (compliance.TravelAdvisory != null)
        {
            Log($"    Travel Advisory: Level {compliance.TravelAdvisory.Level} - {compliance.TravelAdvisory.LevelText}");
        }
    }

    static void LogDemographicsData(IPGet.Models.Responses.DemographicsGroup? demographics)
    {
        if (demographics == null) return;
        
        Log("  [Demographics Data]");
        Log($"    City: {demographics.CityName} (GeoName ID: {demographics.Geonameid})");
        if (demographics.MetroPopulation.HasValue)
            Log($"    Metro Population: {demographics.MetroPopulation:N0}");
        if (demographics.AverageAge.HasValue)
            Log($"    Average Age: {demographics.AverageAge:F1} years");
        if (demographics.PercentCollegeGrad.HasValue)
            Log($"    College Graduates: {demographics.PercentCollegeGrad:P1}");
        if (demographics.MedianHouseholdIncome.HasValue)
            Log($"    Median Household Income: ${demographics.MedianHouseholdIncome:N0}");
        
        if (demographics.PrimaryIndustries != null && demographics.PrimaryIndustries.Any())
        {
            Log($"    Primary Industries: {string.Join(", ", demographics.PrimaryIndustries)}");
        }
        
        if (demographics.CostOfLiving != null)
        {
            Log("    Cost of Living Indices:");
            Log($"      • Groceries: {demographics.CostOfLiving.GroceriesIndex:F1}");
            Log($"      • Restaurant: {demographics.CostOfLiving.RestaurantIndex:F1}");
            Log($"      • Rent: {demographics.CostOfLiving.RentIndex:F1}");
            Log($"      • Transportation: {demographics.CostOfLiving.TransportationIndex:F1}");
            Log($"      • Healthcare: {demographics.CostOfLiving.HealthcareIndex:F1}");
            Log($"      • Purchasing Power: {demographics.CostOfLiving.PurchasingPowerIndex:F1}");
        }
    }

    static void LogError(string endpoint, Exception ex)
    {
        Log($"✗ Error in {endpoint}");
        
        switch (ex)
        {
            case IPGetAuthenticationException authEx:
                Log($"  Authentication Error: {authEx.Message}");
                Log($"  Error Code: {authEx.ErrorCode}");
                break;
            case IPGetInsufficientCreditsException creditsEx:
                Log($"  Insufficient Credits: {creditsEx.Message}");
                break;
            case IPGetValidationException validationEx:
                Log($"  Validation Error: {validationEx.Message}");
                Log($"  Error Code: {validationEx.ErrorCode}");
                break;
            case IPGetRateLimitException rateLimitEx:
                Log($"  Rate Limit Exceeded: {rateLimitEx.Message}");
                break;
            case IPGetException ipGetEx:
                Log($"  IPGet Error: {ipGetEx.Message}");
                Log($"  Error Code: {ipGetEx.ErrorCode}");
                Log($"  Status Code: {ipGetEx.StatusCode}");
                break;
            default:
                Log($"  Unexpected Error: {ex.Message}");
                break;
        }
    }

    static void Log(string message)
    {
        Console.WriteLine(message);
        Output.AppendLine(message);
    }

    #endregion
}
