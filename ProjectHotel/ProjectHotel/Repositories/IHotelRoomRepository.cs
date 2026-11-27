using ProjectHotel.Entities;

namespace ProjectHotel.Repositories;

/// <summary>
/// Интерфейс репозитория гостиничных номеров.
/// </summary>
public interface IHotelRoomRepository
{
    /// <summary>Возвращает список всех гостиничных номеров.</summary>
    /// <returns>Коллекция гостиничных номеров.</returns>
    IEnumerable<HotelRoom> ReadAll();

    /// <summary>Возвращает гостиничный номер по идентификатору.</summary>
    /// <param name="id">Идентификатор номера.</param>
    /// <returns>Найденный гостиничный номер.</returns>
    HotelRoom ReadById(int id);

    /// <summary>Добавляет новый гостиничный номер.</summary>
    /// <param name="room">Данные гостиничного номера.</param>
    void Create(HotelRoom room);

    /// <summary>Обновляет существующий гостиничный номер.</summary>
    /// <param name="room">Обновлённые данные гостиничного номера.</param>
    void Update(HotelRoom room);

    /// <summary>Удаляет гостиничный номер по идентификатору.</summary>
    /// <param name="id">Идентификатор номера.</param>
    void Delete(int id);
}
