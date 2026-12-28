using CourierManagementSystem.Api.Models.ValueObjects;
using System.Text.Json;

namespace CourierManagementSystem.Api.Services;

public class OpenStreetMapService : IOpenStreetMapService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenStreetMapService> _logger;

    public OpenStreetMapService(HttpClient httpClient, ILogger<OpenStreetMapService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<decimal> CalculateDistanceAsync(GeoPoint start, GeoPoint end)
    {
        var (startLatitude, startLongitude) = start;
        var (endLatitude, endLongitude) = end;

        try
        {
            var url = $"http://router.project-osrm.org/route/v1/driving/{startLongitude},{startLatitude};{endLongitude},{endLatitude}?overview=false";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var jsonDocument = JsonDocument.Parse(content);

            if (TryReadDistance(jsonDocument.RootElement, out var distanceKm))
            {
                return distanceKm;
            }

            // Fallback to Haversine formula if API fails
            return CalculateHaversineDistance(startLatitude, startLongitude, endLatitude, endLongitude);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to calculate distance via OSRM API, falling back to Haversine formula");
            return CalculateHaversineDistance(startLatitude, startLongitude, endLatitude, endLongitude);
        }
    }

    private static bool TryReadDistance(JsonElement root, out decimal distanceKm)
    {
        distanceKm = 0m;
        if (!root.TryGetProperty("routes", out var routes) || routes.GetArrayLength() == 0)
        {
            return false;
        }

        if (!routes[0].TryGetProperty("distance", out var distance))
        {
            return false;
        }

        const decimal metersPerKilometer = 1000m;
        distanceKm = distance.GetDecimal() / metersPerKilometer;
        return true;
    }

    private decimal CalculateHaversineDistance(decimal startLatitude, decimal startLongitude, decimal endLatitude, decimal endLongitude)
    {
        const double earthRadiusKilometers = 6371;

        var latitudeDifferenceRadians = ToRadians((double)(endLatitude - startLatitude));
        var longitudeDifferenceRadians = ToRadians((double)(endLongitude - startLongitude));

        var haversine = Math.Sin(latitudeDifferenceRadians / 2) * Math.Sin(latitudeDifferenceRadians / 2) +
                Math.Cos(ToRadians((double)startLatitude)) * Math.Cos(ToRadians((double)endLatitude)) *
                Math.Sin(longitudeDifferenceRadians / 2) * Math.Sin(longitudeDifferenceRadians / 2);

        var centralAngleRadians = 2 * Math.Atan2(Math.Sqrt(haversine), Math.Sqrt(1 - haversine));
        var distance = earthRadiusKilometers * centralAngleRadians;

        return (decimal)distance;
    }

    private double ToRadians(double degrees)
    {
        const double degreesPerHalfTurn = 180.0;
        return degrees * Math.PI / degreesPerHalfTurn;
    }
}
