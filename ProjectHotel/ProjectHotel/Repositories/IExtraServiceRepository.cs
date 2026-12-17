using ProjectHotel.Entities;

namespace ProjectHotel.Repositories;

/// <summary>
/// Интерфейс репозитория дополнительных платных услуг.
/// </summary>
public interface IExtraServiceRepository
{
    /// <summary>Возвращает список всех дополнительных услуг.</summary>
    /// <returns>Коллекция дополнительных услуг.</returns>
    IEnumerable<ExtraService> ReadAll();

    /// <summary>Возвращает дополнительную услугу по идентификатору.</summary>
    /// <param name="id">Идентификатор услуги.</param>
    /// <returns>Найденная дополнительная услуга.</returns>
    ExtraService ReadById(int id);

    /// <summary>Добавляет новую дополнительную услугу.</summary>
    /// <param name="service">Данные услуги.</param>
    void Create(ExtraService service);

    /// <summary>Обновляет существующую дополнительную услугу.</summary>
    /// <param name="service">Обновлённые данные услуги.</param>
    void Update(ExtraService service);

    /// <summary>Удаляет дополнительную услугу по идентификатору.</summary>
    /// <param name="id">Идентификатор услуги.</param>
    void Delete(int id);
}
