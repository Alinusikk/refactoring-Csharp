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
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<List<Delivery>> GetByDeliveryDateAsync(DateOnly date)
    {
        return await _context.Deliveries
            .Where(d => d.DeliveryDate == date)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDeliveryDateWithDetailsAsync(DateOnly date)
    {
        return await WithDetails()
            .Where(d => d.DeliveryDate == date)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByCourierAsync(long courierId)
    {
        return await _context.Deliveries
            .Where(d => d.CourierId == courierId)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByCourierWithDetailsAsync(long courierId)
    {
        return await WithDetails()
            .Where(d => d.CourierId == courierId)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByStatusAsync(DeliveryStatus status)
    {
        return await _context.Deliveries
            .Where(d => d.Status == status)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByStatusWithDetailsAsync(DeliveryStatus status)
    {
        return await WithDetails()
            .Where(d => d.Status == status)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDeliveryDateAndCourierIdAsync(DateOnly date, long courierId)
    {
        return await _context.Deliveries
            .Where(d => d.DeliveryDate == date && d.CourierId == courierId)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDeliveryDateAndCourierIdWithDetailsAsync(DateOnly date, long courierId)
    {
        return await WithDetails()
            .Where(d => d.DeliveryDate == date && d.CourierId == courierId)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDeliveryDateAndStatusAsync(DateOnly date, DeliveryStatus status)
    {
        return await _context.Deliveries
            .Where(d => d.DeliveryDate == date && d.Status == status)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByDeliveryDateAndStatusWithDetailsAsync(DateOnly date, DeliveryStatus status)
    {
        return await WithDetails()
            .Where(d => d.DeliveryDate == date && d.Status == status)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByCourierIdAndDeliveryDateBetweenAsync(long courierId, DateOnly startDate, DateOnly endDate)
    {
        return await _context.Deliveries
            .Where(d => d.CourierId == courierId &&
                       d.DeliveryDate >= startDate &&
                       d.DeliveryDate <= endDate)
            .ToListAsync();
    }

    public async Task<List<Delivery>> GetByCourierIdAndDeliveryDateBetweenWithDetailsAsync(long courierId, DateOnly startDate, DateOnly endDate)
    {
        return await WithDetails()
            .Where(d => d.CourierId == courierId &&
                       d.DeliveryDate >= startDate &&
                       d.DeliveryDate <= endDate)
            .ToListAsync();
    }

    public Task<bool> ExistsCourierTimeConflictAsync(long courierId, DateOnly date, TimeOnly startTime, TimeOnly endTime, long? excludeDeliveryId = null)
    {
        return _scheduleQueries.ExistsCourierTimeConflictAsync(courierId, date, startTime, endTime, excludeDeliveryId);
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
            query = query.Where(d => d.DeliveryDate >= dateFrom.Value);

        if (dateTo.HasValue)
            query = query.Where(d => d.DeliveryDate <= dateTo.Value);

        if (courierId.HasValue)
            query = query.Where(d => d.CourierId == courierId.Value);

        if (status.HasValue)
            query = query.Where(d => d.Status == status.Value);

        return await query.ToListAsync();
    }

    public Task<List<Delivery>> GetByDateOrderByTimeAsync(DateOnly date)
    {
        return _scheduleQueries.GetByDateOrderByTimeAsync(date);
    }

    public Task<List<Delivery>> GetByDateVehicleAndOverlappingTimeAsync(DateOnly date, long vehicleId, TimeOnly startTime, TimeOnly endTime, long? excludeDeliveryId = null)
    {
        return _scheduleQueries.GetByDateVehicleAndOverlappingTimeAsync(date, vehicleId, startTime, endTime, excludeDeliveryId);
    }

    public async Task<List<Delivery>> GetByProductIdAsync(long productId)
    {
        return await WithDetails()
            .Where(d => d.DeliveryPoints.Any(dp =>
                dp.DeliveryPointProducts.Any(dpp => dpp.ProductId == productId)))
            .ToListAsync();
    }

    private IQueryable<Delivery> WithDetails()
    {
        return _context.Deliveries
            .Include(d => d.Courier)
            .Include(d => d.Vehicle)
            .Include(d => d.CreatedBy)
            .Include(d => d.DeliveryPoints)
                .ThenInclude(dp => dp.DeliveryPointProducts)
                    .ThenInclude(dpp => dpp.Product);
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
