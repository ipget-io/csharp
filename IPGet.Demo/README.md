# IPGet SDK Demonstration

This console application demonstrates all endpoints of the IPGet .NET SDK.

## Setup

1. **Configure your API token:**
```bash
   cd IPGet.Demo
   cp appsettings.json.example appsettings.json
```
   
2. **Edit `appsettings.json` and add your API token:**
```json
   {
     "IPGet": {
       "ApiToken": "your-actual-api-token-here"
     }
   }
```

## Running the Demo
```bash
# From the solution root directory
dotnet run --project IPGet.Demo/IPGet.Demo.csproj
```

Or:
```bash
# From the IPGet.Demo directory
cd IPGet.Demo
dotnet run
```

## What It Tests

The demo tests ALL IPGet SDK endpoints with 4 different IP addresses:
- **8.8.8.8** - Google DNS (US)
- **89.248.163.48** - HIGH RISK IP
- **192.168.1.1** - Private IP (expected to fail/show special behavior)
- **185.213.154.180** - Test IP

### Tested Endpoints:
1. `GetMeAsync()` - Your own IP information (free)
2. `LookupAsync()` - Full lookup with all data groups
3. `GetLocationAsync()` - Geographic location
4. `GetNetworkAsync()` - Network and ASN information
5. `GetSecurityAsync()` - Threat intelligence
6. `GetWeatherAsync()` - Weather data
7. `GetAirportsAsync()` - Nearby airports
8. `GetLocalizationAsync()` - Currency and language
9. `GetTemporalAsync()` - Timezone and holidays
10. `GetComplianceAsync()` - Legal compliance
11. `GetDemographicsAsync()` - Population statistics
12. `GetCoreAsync()` - Combined location, network, security
13. `GetLocationAndSecurityAsync()` - Combined location and security
14. `LookupAsync(request)` - Custom data group selection

## Output

All results are logged to **`output.txt`** in the same directory, including:
- Success/failure status for each endpoint
- Detailed response data
- Error messages and codes
- Execution timestamp

## Project Structure
```
IPGet.Demo/
├── IPGet.Demo.csproj      # Project file with local IPGet reference
├── Program.cs              # Main demonstration code
├── appsettings.json        # Configuration (API token)
└── README.md              # This file
```

## Notes

- The private IP (192.168.1.1) will likely return errors or limited data
- Some endpoints may return null data depending on the IP address
- The demo includes comprehensive error handling for all exception types
- All console output is also written to `output.txt`
```

