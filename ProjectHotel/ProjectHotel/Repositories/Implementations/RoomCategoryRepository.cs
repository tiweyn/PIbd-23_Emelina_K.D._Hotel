using Microsoft.EntityFrameworkCore;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий категорий номеров на базе EF Core.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
/// <param name="logger">Логгер Serilog.</param>
public class RoomCategoryRepository(DataContext context, ILogger logger)
    : RepositoryBase(context, logger), IRoomCategoryRepository
{
    /// <inheritdoc />
    public IEnumerable<RoomCategory> ReadAll()
    {
        Logger.Information("Запрос списка категорий номеров");
        return ExecuteRead(() =>
        {
            List<RoomCategory> result = Context.RoomCategories
                .AsNoTracking()
                .OrderBy(c => c.CategoryId)
                .ToList();

            Logger.Information("Получено категорий номеров: {Count}", result.Count);
            return result;
        }, "Ошибка при чтении списка категорий номеров");
    }

    /// <inheritdoc />
    public RoomCategory ReadById(int id)
    {
        EnsurePositiveId(id, nameof(id));
        Logger.Information("Запрос категории номера по Id={CategoryId}", id);

        return ExecuteRead(() =>
        {
            RoomCategory? category = Context.RoomCategories
                .AsNoTracking()
                .FirstOrDefault(c => c.CategoryId == id);

            if (category is null)
            {
                Logger.Warning("Категория номера с Id={CategoryId} не найдена", id);
                throw new KeyNotFoundException($"Категория номера с ID={id} не найдена.");
            }

            Logger.Information("Найдена категория номера: Id={CategoryId}, Name={CategoryName}", category.CategoryId, category.CategoryName);
            return category;
        }, $"Ошибка при получении категории номера Id={id}");
    }

    /// <inheritdoc />
    public void Create(RoomCategory category)
    {
        ArgumentNullException.ThrowIfNull(category);
        Logger.Information(
            "Создание категории номера: Name={CategoryName}, Capacity={Capacity}, PricePerNight={PricePerNight}, Amenities={Amenities}",
            category.CategoryName,
            category.Capacity,
            category.PricePerNight,
            category.Amenities);

        ExecuteWrite(() =>
        {
            Context.RoomCategories.Add(category);
            Context.SaveChanges();
            Logger.Information("Категория номера создана с Id={CategoryId}", category.CategoryId);
        }, "категория номера", $"Ошибка при создании категории номера {category.CategoryName}");
    }

    /// <inheritdoc />
    public void Update(RoomCategory category)
    {
        ArgumentNullException.ThrowIfNull(category);
        EnsurePositiveId(category.CategoryId, nameof(category.CategoryId));

        Logger.Information(
            "Обновление категории номера: Id={CategoryId}, Name={CategoryName}, Capacity={Capacity}, PricePerNight={PricePerNight}",
            category.CategoryId,
            category.CategoryName,
            category.Capacity,
            category.PricePerNight);

        ExecuteWrite(() =>
        {
            RoomCategory existing = Context.RoomCategories.Find(category.CategoryId)
                ?? throw new KeyNotFoundException($"Категория номера с ID={category.CategoryId} не найдена.");

            Context.Entry(existing).CurrentValues.SetValues(category);
            Context.SaveChanges();
            Logger.Information("Категория номера Id={CategoryId} успешно обновлена", category.CategoryId);
        }, "категория номера", $"Ошибка при обновлении категории номера Id={category.CategoryId}");
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        EnsurePositiveId(id, nameof(id));
        Logger.Information("Удаление категории номера Id={CategoryId}", id);

        ExecuteWrite(() =>
        {
            RoomCategory existing = Context.RoomCategories.Find(id)
                ?? throw new KeyNotFoundException($"Категория номера с ID={id} не найдена.");

            Context.RoomCategories.Remove(existing);
            Context.SaveChanges();
            Logger.Information("Категория номера Id={CategoryId} успешно удалена", id);
        }, "категория номера", $"Ошибка при удалении категории номера Id={id}");
    }
}
