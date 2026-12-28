using CourierManagementSystem.Api.Models.ValueObjects;
using CourierManagementSystem.Api.Models.DTOs.Requests;
using CourierManagementSystem.Api.Models.DTOs.Responses;

namespace CourierManagementSystem.Api.Services;

public class RouteService : IRouteService
{
    private readonly IOpenStreetMapService _openStreetMapService;

    public RouteService(IOpenStreetMapService openStreetMapService)
    {
        _openStreetMapService = openStreetMapService;
    }

    public async Task<RouteCalculationResponse> CalculateRouteAsync(RouteCalculationRequest request)
    {
        if (request.Points == null || request.Points.Count < 2)
        {
            return new RouteCalculationResponse
            {
                DistanceKm = 0,
                DurationMinutes = 0
            };
        }

        var totalDistance = await CalculateTotalDistanceAsync(request.Points);
        var totalDurationMinutes = CalculateDurationMinutes(totalDistance, request.Points.Count);

        const int distanceDecimalPlaces = 2;
        var response = new RouteCalculationResponse
        {
            DistanceKm = Math.Round(totalDistance, distanceDecimalPlaces),
            DurationMinutes = totalDurationMinutes
        };

        // Calculate suggested time window
        if (totalDurationMinutes > 0)
        {
            var startTime = TimeOnly.FromDateTime(DateTime.Now);
            var endTime = startTime.AddMinutes(totalDurationMinutes);

            response.SuggestedTime = new SuggestedTime
            {
                Start = startTime,
                End = endTime
            };
        }

        return response;
    }

    private async Task<decimal> CalculateTotalDistanceAsync(List<DeliveryPointRequest> points)
    {
        decimal totalDistance = 0;

        for (int i = 0; i < points.Count - 1; i++)
        {
            var startPoint = points[i];
            var endPoint = points[i + 1];

            var distance = await _openStreetMapService.CalculateDistanceAsync(
                new GeoPoint(startPoint.Latitude, startPoint.Longitude),
                new GeoPoint(endPoint.Latitude, endPoint.Longitude));

            totalDistance += distance;
        }

        return totalDistance;
    }

    private static int CalculateDurationMinutes(decimal totalDistance, int pointCount)
    {
        // Assuming average speed of 40 km/h in urban areas
        const decimal averageSpeedKmh = 40m;
        var durationHours = totalDistance / averageSpeedKmh;
        const int minutesPerHour = 60;
        var durationMinutes = (int)Math.Ceiling(durationHours * minutesPerHour);

        const int loadingMinutesPerDeliveryPoint = 5;
        var totalDurationMinutes = durationMinutes + (pointCount * loadingMinutesPerDeliveryPoint);

        return totalDurationMinutes;
    }
}
