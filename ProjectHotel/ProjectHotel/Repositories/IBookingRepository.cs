using ProjectHotel.Entities;

namespace ProjectHotel.Repositories;

/// <summary>
/// Интерфейс репозитория бронирований и проживания гостей.
/// </summary>
public interface IBookingRepository
{
    /// <summary>Возвращает список бронирований с необязательной фильтрацией.</summary>
    /// <param name="fromDate">Начальная дата заезда.</param>
    /// <param name="toDate">Конечная дата выезда.</param>
    /// <param name="guestId">Фильтр по идентификатору гостя.</param>
    /// <param name="roomId">Фильтр по идентификатору номера.</param>
    /// <returns>Коллекция бронирований.</returns>
    IEnumerable<Booking> ReadAll(DateTime? fromDate = null, DateTime? toDate = null, int? guestId = null, int? roomId = null);

    /// <summary>Создаёт новое бронирование.</summary>
    /// <param name="booking">Данные бронирования.</param>
    void Create(Booking booking);
}
