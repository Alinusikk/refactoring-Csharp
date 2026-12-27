using CourierManagementSystem.Api.Models.DTOs.Requests;
using CourierManagementSystem.Api.Models.Entities;
using CourierManagementSystem.Api.Repositories;

namespace CourierManagementSystem.Api.Services;

public class DeliveryPointWriter
{
    private readonly IDeliveryPointRepository _deliveryPointRepository;
    private readonly IDeliveryPointProductRepository _deliveryPointProductRepository;

    public DeliveryPointWriter(IDeliveryPointRepository deliveryPointRepository,
        IDeliveryPointProductRepository deliveryPointProductRepository)
    {
        _deliveryPointRepository = deliveryPointRepository;
        _deliveryPointProductRepository = deliveryPointProductRepository;
    }

    public async Task ReplaceAsync(long deliveryId, List<DeliveryPointRequest> points)
    {
        await _deliveryPointRepository.DeleteByDeliveryIdAsync(deliveryId);
        await _deliveryPointRepository.SaveChangesAsync();
        await CreateAsync(deliveryId, points);
    }

    public async Task CreateAsync(long deliveryId, List<DeliveryPointRequest> points)
    {
        var nextSequence = 1;

        foreach (var pointRequest in points)
        {
            var sequence = pointRequest.Sequence ?? nextSequence;
            nextSequence = sequence + 1;

            var deliveryPoint = new DeliveryPoint
            {
                DeliveryId = deliveryId,
                Sequence = sequence,
                Latitude = pointRequest.Latitude,
                Longitude = pointRequest.Longitude
            };

            await _deliveryPointRepository.CreateAsync(deliveryPoint);
            await _deliveryPointRepository.SaveChangesAsync();

            if (pointRequest.Products.Any())
            {
                foreach (var productRequest in pointRequest.Products)
                {
                    var deliveryPointProduct = new DeliveryPointProduct
                    {
                        DeliveryPointId = deliveryPoint.Id,
                        ProductId = productRequest.ProductId,
                        Quantity = productRequest.Quantity
                    };

                    await _deliveryPointProductRepository.CreateAsync(deliveryPointProduct);
                }

                await _deliveryPointProductRepository.SaveChangesAsync();
            }
        }
    }
}
