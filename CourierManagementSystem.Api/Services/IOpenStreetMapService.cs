using CourierManagementSystem.Api.Models.ValueObjects;
namespace CourierManagementSystem.Api.Services;

public interface IOpenStreetMapService
{
    Task<decimal> CalculateDistanceAsync(GeoPoint start, GeoPoint end);
}
