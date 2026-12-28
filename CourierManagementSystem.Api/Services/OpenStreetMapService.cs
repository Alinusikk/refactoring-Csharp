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
        var (lat1, lon1) = start;
        var (lat2, lon2) = end;

        try
        {
            var url = $"http://router.project-osrm.org/route/v1/driving/{lon1},{lat1};{lon2},{lat2}?overview=false";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var jsonDoc = JsonDocument.Parse(content);

            if (TryReadDistance(jsonDoc.RootElement, out var distanceKm))
            {
                return distanceKm;
            }

            // Fallback to Haversine formula if API fails
            return CalculateHaversineDistance(lat1, lon1, lat2, lon2);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to calculate distance via OSRM API, falling back to Haversine formula");
            return CalculateHaversineDistance(lat1, lon1, lat2, lon2);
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

    private decimal CalculateHaversineDistance(decimal lat1, decimal lon1, decimal lat2, decimal lon2)
    {
        const double earthRadiusKilometers = 6371;

        var dLat = ToRadians((double)(lat2 - lat1));
        var dLon = ToRadians((double)(lon2 - lon1));

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians((double)lat1)) * Math.Cos(ToRadians((double)lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        var distance = earthRadiusKilometers * c;

        return (decimal)distance;
    }

    private double ToRadians(double degrees)
    {
        const double degreesPerHalfTurn = 180.0;
        return degrees * Math.PI / degreesPerHalfTurn;
    }
}
