using CourierManagementSystem.Api.Models.ValueObjects;
using CourierManagementSystem.Api.Models.DTOs;
using CourierManagementSystem.Api.Models.Entities;
using CourierManagementSystem.Api.Models.DTOs.Responses;

namespace CourierManagementSystem.Api.Services;

public interface ICourierService
{
    Task<List<CourierDeliveryResponse>> GetCourierDeliveriesAsync(long courierId, CourierDeliveryFilter filter);
    Task<DeliveryDto> GetCourierDeliveryByIdAsync(long courierId, long deliveryId);
}
