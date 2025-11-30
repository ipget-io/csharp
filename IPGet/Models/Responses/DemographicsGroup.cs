using System.Text.Json.Serialization;

namespace IPGet.Models.Responses;

/// <summary>
/// Population statistics and economic indicators
/// </summary>
public class DemographicsGroup
{
    [JsonPropertyName("geonameid")]
    public int? Geonameid { get; set; }

    [JsonPropertyName("cityName")]
    public string? CityName { get; set; }

    [JsonPropertyName("admin1Name")]
    public string? Admin1Name { get; set; }

    [JsonPropertyName("admin2Name")]
    public string? Admin2Name { get; set; }

    [JsonPropertyName("metroPopulation")]
    public int? MetroPopulation { get; set; }

    [JsonPropertyName("averageAge")]
    public double? AverageAge { get; set; }

    [JsonPropertyName("percentCollegeGrad")]
    public double? PercentCollegeGrad { get; set; }

    [JsonPropertyName("medianHouseholdIncome")]
    public double? MedianHouseholdIncome { get; set; }

    [JsonPropertyName("primaryIndustries")]
    public List<string>? PrimaryIndustries { get; set; }

    [JsonPropertyName("costOfLiving")]
    public CostOfLiving? CostOfLiving { get; set; }
}

public class CostOfLiving
{
    [JsonPropertyName("groceriesIndex")]
    public double? GroceriesIndex { get; set; }

    [JsonPropertyName("restaurantIndex")]
    public double? RestaurantIndex { get; set; }

    [JsonPropertyName("rentIndex")]
    public double? RentIndex { get; set; }

    [JsonPropertyName("transportationIndex")]
    public double? TransportationIndex { get; set; }

    [JsonPropertyName("utilitiesServicesIndex")]
    public double? UtilitiesServicesIndex { get; set; }

    [JsonPropertyName("healthcareIndex")]
    public double? HealthcareIndex { get; set; }

    [JsonPropertyName("personalCareIndex")]
    public double? PersonalCareIndex { get; set; }

    [JsonPropertyName("clothingIndex")]
    public double? ClothingIndex { get; set; }

    [JsonPropertyName("entertainmentIndex")]
    public double? EntertainmentIndex { get; set; }

    [JsonPropertyName("childcareEducationIndex")]
    public double? ChildcareEducationIndex { get; set; }

    [JsonPropertyName("purchasingPowerIndex")]
    public double? PurchasingPowerIndex { get; set; }
}