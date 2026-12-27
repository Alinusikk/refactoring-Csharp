using CourierManagementSystem.Api.Models.Entities;

namespace CourierManagementSystem.Api.Models.ValueObjects;

public readonly record struct GeoPoint(decimal Latitude, decimal Longitude);
