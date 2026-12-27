using CourierManagementSystem.Api.Models.ValueObjects;
using CourierManagementSystem.Api.Data;
using CourierManagementSystem.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourierManagementSystem.Api.Repositories;

public class DeliveryScheduleQueries
{
    private readonly ApplicationDbContext _context;

    public DeliveryScheduleQueries(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsCourierTimeConflictAsync(long courierId, DeliveryWindow window, long? excludeDeliveryId = null)
    {
        var query = _context.Deliveries
            .Where(d => d.CourierId == courierId &&
                       d.DeliveryDate == window.Date &&
                       (d.Status == DeliveryStatus.planned || d.Status == DeliveryStatus.in_progress) &&
                       ((d.TimeStart < window.EndTime && d.TimeEnd > window.StartTime)));

        if (excludeDeliveryId.HasValue)
        {
            query = query.Where(d => d.Id != excludeDeliveryId.Value);
        }

        return await query.AnyAsync();
    }

    public async Task<List<Delivery>> GetActiveByCourierAndDateAsync(long courierId, DateOnly date)
    {
        return await _context.Deliveries
            .Where(d => d.CourierId == courierId &&
                       d.DeliveryDate == date &&
                       (d.Status == DeliveryStatus.planned || d.Status == DeliveryStatus.in_progress))
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDateOrderByTimeAsync(DateOnly date)
    {
        return await _context.Deliveries
            .Where(d => d.DeliveryDate == date)
            .OrderBy(d => d.TimeStart)
            .ThenBy(d => d.TimeEnd)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDateVehicleAndOverlappingTimeAsync(DeliveryWindow window, long vehicleId, long? excludeDeliveryId = null)
    {
        var query = _context.Deliveries
            .Where(d => d.DeliveryDate == window.Date &&
                       d.VehicleId == vehicleId &&
                       (d.Status == DeliveryStatus.planned || d.Status == DeliveryStatus.in_progress) &&
                       ((d.TimeStart < window.EndTime && d.TimeEnd > window.StartTime)));

        if (excludeDeliveryId.HasValue)
        {
            query = query.Where(d => d.Id != excludeDeliveryId.Value);
        }

        return await query.ToListAsync();
    }
}
