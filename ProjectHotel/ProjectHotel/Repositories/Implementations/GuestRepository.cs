using Microsoft.EntityFrameworkCore;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий гостей гостиницы на базе EF Core.
/// </summary>
public class GuestRepository : IGuestRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public GuestRepository(DataContext context, ILogger logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<Guest> ReadAll()
    {
        _logger.Information("Запрос списка гостей");
        try
        {
            List<Guest> result = _context.Guests
                .AsNoTracking()
                .OrderBy(g => g.GuestId)
                .ToList();

            _logger.Information("Получено гостей: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при чтении списка гостей");
            throw;
        }
    }

    public Guest ReadById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Некорректный ID гостя", nameof(id));
        }

        _logger.Information("Запрос гостя по Id={GuestId}", id);
        try
        {
            Guest? guest = _context.Guests
                .AsNoTracking()
                .FirstOrDefault(g => g.GuestId == id);

            if (guest is null)
            {
                _logger.Warning("Гость с Id={GuestId} не найден", id);
                throw new KeyNotFoundException($"Гость с ID={id} не найден");
            }

            _logger.Information("Найден гость: Id={GuestId}, FullName={FullName}", guest.GuestId, guest.FullName);
            return guest;
        }
        catch (Exception ex) when (ex is not KeyNotFoundException)
        {
            _logger.Error(ex, "Ошибка при получении гостя Id={GuestId}", id);
            throw;
        }
    }

    public void Create(Guest guest)
    {
        ArgumentNullException.ThrowIfNull(guest);
        _logger.Information("Создание записи гостя: FullName={FullName}, Phone={Phone}", guest.FullName, guest.Phone);

        try
        {
            _context.Guests.Add(guest);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Гость создан с Id={GuestId}", guest.GuestId);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при создании гостя {FullName}", guest.FullName);
            throw;
        }
    }

    public void Update(Guest guest)
    {
        ArgumentNullException.ThrowIfNull(guest);
        if (guest.GuestId <= 0)
        {
            throw new ArgumentException("Некорректный ID гостя", nameof(guest.GuestId));
        }

        _logger.Information("Обновление записи гостя: Id={GuestId}, FullName={FullName}", guest.GuestId, guest.FullName);

        try
        {
            Guest existing = _context.Guests.Find(guest.GuestId)
                ?? throw new KeyNotFoundException($"Гость с ID={guest.GuestId} не найден");

            _context.Entry(existing).CurrentValues.SetValues(guest);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Гость Id={GuestId} успешно обновлён", guest.GuestId);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при обновлении гостя Id={GuestId}", guest.GuestId);
            throw;
        }
    }

    public void Delete(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Некорректный ID гостя", nameof(id));
        }

        _logger.Information("Удаление гостя Id={GuestId}", id);
        try
        {
            Guest existing = _context.Guests.Find(id)
                ?? throw new KeyNotFoundException($"Гость с ID={id} не найден");

            _context.Guests.Remove(existing);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Гость Id={GuestId} успешно удалён", id);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при удалении гостя Id={GuestId}", id);
            throw;
        }
    }
}
