using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий заказов дополнительных услуг (связь многие-ко-многим через транзакции EF Core).
/// </summary>
/// <param name="context">Контекст базы данных.</param>
/// <param name="logger">Логгер Serilog.</param>
public class ServiceOrderRepository(DataContext context, ILogger logger)
    : RepositoryBase(context, logger), IServiceOrderRepository
{
    /// <inheritdoc />
    public IEnumerable<ServiceOrder> ReadAll(DateTime? fromDate = null, DateTime? toDate = null, int? bookingId = null)
    {
        Logger.Information(
            "Запрос списка заказов услуг: FromDate={FromDate}, ToDate={ToDate}, BookingId={BookingId}",
            fromDate,
            toDate,
            bookingId);

        return ExecuteRead(() =>
        {
            IQueryable<ServiceOrder> query = Context.ServiceOrders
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
            Logger.Information("Получено заказов услуг: {Count}", result.Count);
            return result;
        }, "Ошибка при чтении списка заказов услуг");
    }

    /// <inheritdoc />
    public void Create(ServiceOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        EnsurePositiveId(order.BookingId, nameof(order.BookingId));

        List<ServiceOrderItem> rawItems = order.Items?.ToList() ?? [];
        if (rawItems.Count == 0)
        {
            throw new ArgumentException("В заказе должна быть хотя бы одна услуга.", nameof(order));
        }
        if (rawItems.Any(i => i.ServiceId <= 0 || i.Count <= 0))
        {
            throw new ArgumentException("Каждая позиция заказа должна содержать корректную услугу и количество больше 0.", nameof(order));
        }

        var groupedItems = rawItems
            .GroupBy(i => i.ServiceId)
            .Select(g => new { ServiceId = g.Key, Count = g.Sum(x => x.Count) })
            .ToList();

        Logger.Information(
            "Создание заказа услуг в транзакции: BookingId={BookingId}, Positions={Positions}",
            order.BookingId,
            groupedItems.Count);

        using IDbContextTransaction transaction = Context.Database.BeginTransaction();
        try
        {
            ServiceOrder orderEntity = ServiceOrder.CreateOperation(0, order.BookingId, []);
            orderEntity.OrderDate = order.OrderDate == default ? DateTime.Now : order.OrderDate;

            Context.ServiceOrders.Add(orderEntity);
            Context.SaveChanges();

            List<ServiceOrderItem> orderItems = groupedItems
                .Select(x => ServiceOrderItem.CreateElement(orderEntity.OrderId, x.ServiceId, x.Count))
                .ToList();

            Context.ServiceOrderItems.AddRange(orderItems);
            Context.SaveChanges();

            transaction.Commit();
            ResetChangeTracker();

            Logger.Information(
                "Заказ услуг создан: OrderId={OrderId}, BookingId={BookingId}, ItemsCount={ItemsCount}",
                orderEntity.OrderId,
                orderEntity.BookingId,
                orderItems.Count);
        }
        catch (DbUpdateException ex)
        {
            transaction.Rollback();
            ResetChangeTracker();
            Logger.Error(ex, "Ошибка БД при создании заказа услуг для BookingId={BookingId}; выполнен откат транзакции", order.BookingId);
            throw TranslateDbUpdateException(ex, "заказ услуг");
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            ResetChangeTracker();
            Logger.Error(ex, "Ошибка при создании заказа услуг для BookingId={BookingId}; выполнен откат транзакции", order.BookingId);
            throw;
        }
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        EnsurePositiveId(id, nameof(id));
        Logger.Information("Удаление заказа услуг в транзакции: Id={OrderId}", id);

        using IDbContextTransaction transaction = Context.Database.BeginTransaction();
        try
        {
            ServiceOrder order = Context.ServiceOrders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.OrderId == id)
                ?? throw new KeyNotFoundException($"Заказ услуг с ID={id} не найден.");

            if (order.Items.Count > 0)
            {
                Context.ServiceOrderItems.RemoveRange(order.Items);
            }

            Context.ServiceOrders.Remove(order);
            Context.SaveChanges();

            transaction.Commit();
            ResetChangeTracker();

            Logger.Information("Заказ услуг Id={OrderId} успешно удалён", id);
        }
        catch (DbUpdateException ex)
        {
            transaction.Rollback();
            ResetChangeTracker();
            Logger.Error(ex, "Ошибка БД при удалении заказа услуг Id={OrderId}; выполнен откат транзакции", id);
            throw TranslateDbUpdateException(ex, "заказ услуг");
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            ResetChangeTracker();
            Logger.Error(ex, "Ошибка при удалении заказа услуг Id={OrderId}; выполнен откат транзакции", id);
            throw;
        }
    }
}
