using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий заказов дополнительных услуг (связь многие-ко-многим через транзакции EF Core).
/// </summary>
public class ServiceOrderRepository : IServiceOrderRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public ServiceOrderRepository(DataContext context, ILogger logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<ServiceOrder> ReadAll(DateTime? fromDate = null, DateTime? toDate = null, int? bookingId = null)
    {
        _logger.Information(
            "Запрос списка заказов услуг: FromDate={FromDate}, ToDate={ToDate}, BookingId={BookingId}",
            fromDate,
            toDate,
            bookingId);

        try
        {
            IQueryable<ServiceOrder> query = _context.ServiceOrders
                .AsNoTracking()
                .Include(o => o.Items);

            if (fromDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= fromDate.Value);
            }
            if (toDate.HasValue)
            {
                query = query.Where(o => o.OrderDate <= toDate.Value);
            }
            if (bookingId.HasValue)
            {
                query = query.Where(o => o.BookingId == bookingId.Value);
            }

            List<ServiceOrder> result = query.OrderBy(o => o.OrderId).ToList();
            _logger.Information("Получено заказов услуг: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при чтении списка заказов услуг");
            throw;
        }
    }

    public void Create(ServiceOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        if (order.BookingId <= 0)
        {
            throw new ArgumentException("Некорректный ID бронирования", nameof(order.BookingId));
        }

        List<ServiceOrderItem> rawItems = order.Items?.ToList() ?? [];
        if (rawItems.Count == 0)
        {
            throw new ArgumentException("В заказе должна быть хотя бы одна услуга", nameof(order.Items));
        }
        if (rawItems.Any(i => i.ServiceId <= 0 || i.Count <= 0))
        {
            throw new ArgumentException("Каждая позиция заказа должна содержать корректную услугу и количество больше 0", nameof(order.Items));
        }

        var groupedItems = rawItems
            .GroupBy(i => i.ServiceId)
            .Select(g => new { ServiceId = g.Key, Count = g.Sum(x => x.Count) })
            .ToList();

        _logger.Information(
            "Создание заказа услуг в транзакции: BookingId={BookingId}, Positions={Positions}",
            order.BookingId,
            groupedItems.Count);

        using IDbContextTransaction transaction = _context.Database.BeginTransaction();
        try
        {
            ServiceOrder orderEntity = ServiceOrder.CreateOperation(0, order.BookingId, []);
            orderEntity.OrderDate = order.OrderDate == default ? DateTime.Now : order.OrderDate;

            _context.ServiceOrders.Add(orderEntity);
            _context.SaveChanges();

            List<ServiceOrderItem> orderItems = groupedItems
                .Select(x => ServiceOrderItem.CreateElement(orderEntity.OrderId, x.ServiceId, x.Count))
                .ToList();

            _context.ServiceOrderItems.AddRange(orderItems);
            _context.SaveChanges();

            transaction.Commit();
            _context.ChangeTracker.Clear();

            _logger.Information(
                "Заказ услуг создан: OrderId={OrderId}, BookingId={BookingId}, ItemsCount={ItemsCount}",
                orderEntity.OrderId,
                orderEntity.BookingId,
                orderItems.Count);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при создании заказа услуг для BookingId={BookingId}; выполнен откат транзакции", order.BookingId);
            throw;
        }
    }

    public void Delete(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Некорректный ID заказа", nameof(id));
        }

        _logger.Information("Удаление заказа услуг в транзакции: Id={OrderId}", id);
        using IDbContextTransaction transaction = _context.Database.BeginTransaction();
        try
        {
            ServiceOrder order = _context.ServiceOrders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.OrderId == id)
                ?? throw new KeyNotFoundException($"Заказ услуг с ID={id} не найден");

            if (order.Items.Count > 0)
            {
                _context.ServiceOrderItems.RemoveRange(order.Items);
            }

            _context.ServiceOrders.Remove(order);
            _context.SaveChanges();

            transaction.Commit();
            _context.ChangeTracker.Clear();

            _logger.Information("Заказ услуг Id={OrderId} успешно удалён", id);
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при удалении заказа услуг Id={OrderId}; выполнен откат транзакции", id);
            throw;
        }
    }
}
