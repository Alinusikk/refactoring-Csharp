using CourierManagementSystem.Api.Models.Entities;

namespace CourierManagementSystem.Api.Models.ValueObjects;

public readonly record struct DeliveryFilter(DateOnly? Date, long? CourierId, DeliveryStatus? Status);
