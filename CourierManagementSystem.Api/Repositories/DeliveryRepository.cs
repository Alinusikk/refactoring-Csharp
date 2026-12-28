using CourierManagementSystem.Api.Models.ValueObjects;
using CourierManagementSystem.Api.Data;
using CourierManagementSystem.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourierManagementSystem.Api.Repositories;

public class DeliveryRepository : IDeliveryRepository
{
    private readonly ApplicationDbContext _context;
    private readonly DeliveryScheduleQueries _scheduleQueries;

    public DeliveryRepository(ApplicationDbContext context, DeliveryScheduleQueries scheduleQueries)
    {
        _context = context;
        _scheduleQueries = scheduleQueries;
    }

    public async Task<List<Delivery>> GetAllAsync()
    {
        return await _context.Deliveries.ToListAsync();
    }

    public async Task<Delivery?> GetByIdAsync(long id)
    {
        return await _context.Deliveries.FindAsync(id);
    }

    public async Task<Delivery?> GetByIdWithDetailsAsync(long id)
    {
        return await WithDetails()
            .FirstOrDefaultAsync(delivery => delivery.Id == id);
    }

    public async Task<List<Delivery>> GetByDeliveryDateAsync(DateOnly date)
    {
        return await _context.Deliveries
            .Where(delivery => delivery.DeliveryDate == date)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDeliveryDateWithDetailsAsync(DateOnly date)
    {
        return await WithDetails()
            .Where(delivery => delivery.DeliveryDate == date)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByCourierAsync(long courierId)
    {
        return await _context.Deliveries
            .Where(delivery => delivery.CourierId == courierId)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByCourierWithDetailsAsync(long courierId)
    {
        return await WithDetails()
            .Where(delivery => delivery.CourierId == courierId)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByStatusAsync(DeliveryStatus status)
    {
        return await _context.Deliveries
            .Where(delivery => delivery.Status == status)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByStatusWithDetailsAsync(DeliveryStatus status)
    {
        return await WithDetails()
            .Where(delivery => delivery.Status == status)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDeliveryDateAndCourierIdAsync(DateOnly date, long courierId)
    {
        return await _context.Deliveries
            .Where(delivery => delivery.DeliveryDate == date && delivery.CourierId == courierId)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDeliveryDateAndCourierIdWithDetailsAsync(DateOnly date, long courierId)
    {
        return await WithDetails()
            .Where(delivery => delivery.DeliveryDate == date && delivery.CourierId == courierId)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDeliveryDateAndStatusAsync(DateOnly date, DeliveryStatus status)
    {
        return await _context.Deliveries
            .Where(delivery => delivery.DeliveryDate == date && delivery.Status == status)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDeliveryDateAndStatusWithDetailsAsync(DateOnly date, DeliveryStatus status)
    {
        return await WithDetails()
            .Where(delivery => delivery.DeliveryDate == date && delivery.Status == status)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByCourierIdAndDeliveryDateBetweenAsync(long courierId, DateOnly startDate, DateOnly endDate)
    {
        return await _context.Deliveries
            .Where(delivery => delivery.CourierId == courierId &&
                       delivery.DeliveryDate >= startDate &&
                       delivery.DeliveryDate <= endDate)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByCourierIdAndDeliveryDateBetweenWithDetailsAsync(long courierId, DateOnly startDate, DateOnly endDate)
    {
        return await WithDetails()
            .Where(delivery => delivery.CourierId == courierId &&
                       delivery.DeliveryDate >= startDate &&
                       delivery.DeliveryDate <= endDate)
            .ToListAsync();
    }

    public Task<bool> ExistsCourierTimeConflictAsync(long courierId, DeliveryWindow window, long? excludeDeliveryId = null)
    {
        return _scheduleQueries.ExistsCourierTimeConflictAsync(courierId, window, excludeDeliveryId);
    }

    public Task<List<Delivery>> GetActiveByCourierAndDateAsync(long courierId, DateOnly date)
    {
        return _scheduleQueries.GetActiveByCourierAndDateAsync(courierId, date);
    }

    public async Task<List<Delivery>> GetByDateRangeAndFiltersAsync(DateOnly? dateFrom, DateOnly? dateTo, long? courierId, DeliveryStatus? status)
    {
        var query = WithDetails()
            .AsQueryable();

        if (dateFrom.HasValue)
            query = query.Where(delivery => delivery.DeliveryDate >= dateFrom.Value);

        if (dateTo.HasValue)
            query = query.Where(delivery => delivery.DeliveryDate <= dateTo.Value);

        if (courierId.HasValue)
            query = query.Where(delivery => delivery.CourierId == courierId.Value);

        if (status.HasValue)
            query = query.Where(delivery => delivery.Status == status.Value);

        return await query.ToListAsync();
    }

    public Task<List<Delivery>> GetByDateOrderByTimeAsync(DateOnly date)
    {
        return _scheduleQueries.GetByDateOrderByTimeAsync(date);
    }

    public Task<List<Delivery>> GetByDateVehicleAndOverlappingTimeAsync(DeliveryWindow window, long vehicleId, long? excludeDeliveryId = null)
    {
        return _scheduleQueries.GetByDateVehicleAndOverlappingTimeAsync(window, vehicleId, excludeDeliveryId);
    }

    public async Task<List<Delivery>> GetByProductIdAsync(long productId)
    {
        return await WithDetails()
            .Where(delivery => delivery.DeliveryPoints.Any(deliveryPoint =>
                deliveryPoint.DeliveryPointProducts.Any(deliveryPointProduct => deliveryPointProduct.ProductId == productId)))
            .ToListAsync();
    }

    private IQueryable<Delivery> WithDetails()
    {
        return _context.Deliveries
            .Include(delivery => delivery.Courier)
            .Include(delivery => delivery.Vehicle)
            .Include(delivery => delivery.CreatedBy)
            .Include(delivery => delivery.DeliveryPoints)
                .ThenInclude(deliveryPoint => deliveryPoint.DeliveryPointProducts)
                    .ThenInclude(deliveryPointProduct => deliveryPointProduct.Product);
    }

    public async Task<Delivery> CreateAsync(Delivery delivery)
    {
        _context.Deliveries.Add(delivery);
        return delivery;
    }

    public async Task<Delivery> UpdateAsync(Delivery delivery)
    {
        _context.Deliveries.Update(delivery);
        return delivery;
    }

    public async Task DeleteAsync(Delivery delivery)
    {
        _context.Deliveries.Remove(delivery);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
