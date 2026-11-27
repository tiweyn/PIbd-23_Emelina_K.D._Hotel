using ProjectHotel.Entities;

namespace ProjectHotel.Repositories;

/// <summary>
/// Интерфейс репозитория гостей гостиницы.
/// </summary>
public interface IGuestRepository
{
    /// <summary>Возвращает список всех гостей.</summary>
    /// <returns>Коллекция гостей.</returns>
    IEnumerable<Guest> ReadAll();

    /// <summary>Возвращает гостя по идентификатору.</summary>
    /// <param name="id">Идентификатор гостя.</param>
    /// <returns>Найденный гость.</returns>
    Guest ReadById(int id);

    /// <summary>Добавляет нового гостя.</summary>
    /// <param name="guest">Данные гостя.</param>
    void Create(Guest guest);

    /// <summary>Обновляет данные существующего гостя.</summary>
    /// <param name="guest">Обновлённые данные гостя.</param>
    void Update(Guest guest);

    /// <summary>Удаляет гостя по идентификатору.</summary>
    /// <param name="id">Идентификатор гостя.</param>
    void Delete(int id);
}
