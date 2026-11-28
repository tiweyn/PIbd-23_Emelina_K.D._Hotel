using ProjectHotel.Entities;

namespace ProjectHotel.Repositories;

/// <summary>
/// Интерфейс репозитория заказов дополнительных услуг.
/// </summary>
public interface IServiceOrderRepository
{
    /// <summary>Возвращает список заказов дополнительных услуг с необязательной фильтрацией.</summary>
    /// <param name="fromDate">Начальная дата заказа.</param>
    /// <param name="toDate">Конечная дата заказа.</param>
    /// <param name="bookingId">Фильтр по идентификатору бронирования.</param>
    /// <returns>Коллекция заказов с позициями.</returns>
    IEnumerable<ServiceOrder> ReadAll(DateTime? fromDate = null, DateTime? toDate = null, int? bookingId = null);

    /// <summary>Создаёт заказ дополнительных услуг вместе с его позициями.</summary>
    /// <param name="order">Данные заказа и список позиций.</param>
    void Create(ServiceOrder order);

    /// <summary>Удаляет заказ дополнительных услуг по идентификатору.</summary>
    /// <param name="id">Идентификатор заказа.</param>
    void Delete(int id);
}
