using ProjectHotel.Entities;

namespace ProjectHotel.Repositories;

/// <summary>
/// Интерфейс репозитория категорий номеров.
/// </summary>
public interface IRoomCategoryRepository
{
    /// <summary>Возвращает список всех категорий номеров.</summary>
    /// <returns>Коллекция категорий номеров.</returns>
    IEnumerable<RoomCategory> ReadAll();

    /// <summary>Возвращает категорию номера по идентификатору.</summary>
    /// <param name="id">Идентификатор категории.</param>
    /// <returns>Найденная категория номера.</returns>
    RoomCategory ReadById(int id);

    /// <summary>Добавляет новую категорию номера.</summary>
    /// <param name="category">Данные категории номера.</param>
    void Create(RoomCategory category);

    /// <summary>Обновляет существующую категорию номера.</summary>
    /// <param name="category">Обновлённые данные категории номера.</param>
    void Update(RoomCategory category);

    /// <summary>Удаляет категорию номера по идентификатору.</summary>
    /// <param name="id">Идентификатор категории.</param>
    void Delete(int id);
}
