using CourierManagementSystem.Api.Models.Entities;

namespace CourierManagementSystem.Api.Models.ValueObjects;

public readonly record struct CourierDeliveryFilter(DateOnly? Date, DeliveryStatus? Status, DateOnly? DateFrom, DateOnly? DateTo);
