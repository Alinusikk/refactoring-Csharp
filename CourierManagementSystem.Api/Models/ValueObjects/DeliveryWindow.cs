using CourierManagementSystem.Api.Models.Entities;

namespace CourierManagementSystem.Api.Models.ValueObjects;

public readonly record struct DeliveryWindow(DateOnly Date, TimeOnly StartTime, TimeOnly EndTime);
