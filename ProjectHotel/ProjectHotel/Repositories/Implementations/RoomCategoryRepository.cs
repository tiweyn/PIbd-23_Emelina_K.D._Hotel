using Microsoft.EntityFrameworkCore;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий категорий номеров на базе EF Core.
/// </summary>
public class RoomCategoryRepository : IRoomCategoryRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public RoomCategoryRepository(DataContext context, ILogger logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<RoomCategory> ReadAll()
    {
        _logger.Information("Запрос списка категорий номеров");
        try
        {
            List<RoomCategory> result = _context.RoomCategories
                .AsNoTracking()
                .OrderBy(c => c.CategoryId)
                .ToList();

            _logger.Information("Получено категорий номеров: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при чтении списка категорий номеров");
            throw;
        }
    }

    public RoomCategory ReadById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Некорректный ID категории", nameof(id));
        }

        _logger.Information("Запрос категории номера по Id={CategoryId}", id);
        try
        {
            RoomCategory? category = _context.RoomCategories
                .AsNoTracking()
                .FirstOrDefault(c => c.CategoryId == id);

            if (category is null)
            {
                _logger.Warning("Категория номера с Id={CategoryId} не найдена", id);
                throw new KeyNotFoundException($"Категория номера с ID={id} не найдена");
            }

            _logger.Information("Найдена категория номера: Id={CategoryId}, Name={CategoryName}", category.CategoryId, category.CategoryName);
            return category;
        }
        catch (Exception ex) when (ex is not KeyNotFoundException)
        {
            _logger.Error(ex, "Ошибка при получении категории номера Id={CategoryId}", id);
            throw;
        }
    }

    public void Create(RoomCategory category)
    {
        ArgumentNullException.ThrowIfNull(category);
        _logger.Information(
            "Создание категории номера: Name={CategoryName}, Capacity={Capacity}, PricePerNight={PricePerNight}, Amenities={Amenities}",
            category.CategoryName,
            category.Capacity,
            category.PricePerNight,
            category.Amenities);

        try
        {
            _context.RoomCategories.Add(category);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Категория номера создана с Id={CategoryId}", category.CategoryId);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при создании категории номера {CategoryName}", category.CategoryName);
            throw;
        }
    }

    public void Update(RoomCategory category)
    {
        ArgumentNullException.ThrowIfNull(category);
        if (category.CategoryId <= 0)
        {
            throw new ArgumentException("Некорректный ID категории", nameof(category.CategoryId));
        }

        _logger.Information(
            "Обновление категории номера: Id={CategoryId}, Name={CategoryName}, Capacity={Capacity}, PricePerNight={PricePerNight}",
            category.CategoryId,
            category.CategoryName,
            category.Capacity,
            category.PricePerNight);

        try
        {
            RoomCategory existing = _context.RoomCategories.Find(category.CategoryId)
                ?? throw new KeyNotFoundException($"Категория номера с ID={category.CategoryId} не найдена");

            _context.Entry(existing).CurrentValues.SetValues(category);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Категория номера Id={CategoryId} успешно обновлена", category.CategoryId);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при обновлении категории номера Id={CategoryId}", category.CategoryId);
            throw;
        }
    }

    public void Delete(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Некорректный ID категории", nameof(id));
        }

        _logger.Information("Удаление категории номера Id={CategoryId}", id);
        try
        {
            RoomCategory existing = _context.RoomCategories.Find(id)
                ?? throw new KeyNotFoundException($"Категория номера с ID={id} не найдена");

            _context.RoomCategories.Remove(existing);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Категория номера Id={CategoryId} успешно удалена", id);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при удалении категории номера Id={CategoryId}", id);
            throw;
        }
    }
}
