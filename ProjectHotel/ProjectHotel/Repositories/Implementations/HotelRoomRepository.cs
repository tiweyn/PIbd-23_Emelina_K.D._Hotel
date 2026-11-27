using Microsoft.EntityFrameworkCore;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий гостиничных номеров на базе EF Core.
/// </summary>
public class HotelRoomRepository : IHotelRoomRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public HotelRoomRepository(DataContext context, ILogger logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<HotelRoom> ReadAll()
    {
        _logger.Information("Запрос списка номеров гостиницы");
        try
        {
            List<HotelRoom> result = _context.HotelRooms
                .AsNoTracking()
                .OrderBy(r => r.RoomId)
                .ToList();

            _logger.Information("Получено номеров гостиницы: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при чтении списка номеров гостиницы");
            throw;
        }
    }

    public HotelRoom ReadById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Некорректный ID номера", nameof(id));
        }

        _logger.Information("Запрос номера гостиницы по Id={RoomId}", id);
        try
        {
            HotelRoom? room = _context.HotelRooms
                .AsNoTracking()
                .FirstOrDefault(r => r.RoomId == id);

            if (room is null)
            {
                _logger.Warning("Номер гостиницы с Id={RoomId} не найден", id);
                throw new KeyNotFoundException($"Номер с ID={id} не найден");
            }

            _logger.Information("Найден номер гостиницы: Id={RoomId}, RoomNumber={RoomNumber}", room.RoomId, room.RoomNumber);
            return room;
        }
        catch (Exception ex) when (ex is not KeyNotFoundException)
        {
            _logger.Error(ex, "Ошибка при получении номера гостиницы Id={RoomId}", id);
            throw;
        }
    }

    public void Create(HotelRoom room)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (room.CategoryId <= 0)
        {
            throw new ArgumentException("Некорректный ID категории", nameof(room.CategoryId));
        }

        _logger.Information(
            "Создание номера гостиницы: RoomNumber={RoomNumber}, Floor={Floor}, CategoryId={CategoryId}",
            room.RoomNumber,
            room.Floor,
            room.CategoryId);

        try
        {
            _context.HotelRooms.Add(room);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Номер гостиницы создан с Id={RoomId}", room.RoomId);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при создании номера гостиницы {RoomNumber}", room.RoomNumber);
            throw;
        }
    }

    public void Update(HotelRoom room)
    {
        ArgumentNullException.ThrowIfNull(room);
        if (room.RoomId <= 0)
        {
            throw new ArgumentException("Некорректный ID номера", nameof(room.RoomId));
        }

        _logger.Information(
            "Обновление номера гостиницы: Id={RoomId}, RoomNumber={RoomNumber}, Floor={Floor}, CategoryId={CategoryId}",
            room.RoomId,
            room.RoomNumber,
            room.Floor,
            room.CategoryId);

        try
        {
            HotelRoom existing = _context.HotelRooms.Find(room.RoomId)
                ?? throw new KeyNotFoundException($"Номер с ID={room.RoomId} не найден");

            _context.Entry(existing).CurrentValues.SetValues(room);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Номер гостиницы Id={RoomId} успешно обновлён", room.RoomId);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при обновлении номера гостиницы Id={RoomId}", room.RoomId);
            throw;
        }
    }

    public void Delete(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Некорректный ID номера", nameof(id));
        }

        _logger.Information("Удаление номера гостиницы Id={RoomId}", id);
        try
        {
            HotelRoom existing = _context.HotelRooms.Find(id)
                ?? throw new KeyNotFoundException($"Номер с ID={id} не найден");

            _context.HotelRooms.Remove(existing);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Номер гостиницы Id={RoomId} успешно удалён", id);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при удалении номера гостиницы Id={RoomId}", id);
            throw;
        }
    }
}
