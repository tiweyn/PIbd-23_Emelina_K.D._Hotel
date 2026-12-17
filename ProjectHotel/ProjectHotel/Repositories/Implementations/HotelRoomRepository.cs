using Microsoft.EntityFrameworkCore;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий гостиничных номеров на базе EF Core.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
/// <param name="logger">Логгер Serilog.</param>
public class HotelRoomRepository(DataContext context, ILogger logger)
    : RepositoryBase(context, logger), IHotelRoomRepository
{
    /// <inheritdoc />
    public IEnumerable<HotelRoom> ReadAll()
    {
        Logger.Information("Запрос списка номеров гостиницы");
        return ExecuteRead(() =>
        {
            List<HotelRoom> result = Context.HotelRooms
                .AsNoTracking()
                .OrderBy(r => r.RoomId)
                .ToList();

            Logger.Information("Получено номеров гостиницы: {Count}", result.Count);
            return result;
        }, "Ошибка при чтении списка номеров гостиницы");
    }

    /// <inheritdoc />
    public HotelRoom ReadById(int id)
    {
        EnsurePositiveId(id, nameof(id));
        Logger.Information("Запрос номера гостиницы по Id={RoomId}", id);

        return ExecuteRead(() =>
        {
            HotelRoom? room = Context.HotelRooms
                .AsNoTracking()
                .FirstOrDefault(r => r.RoomId == id);

            if (room is null)
            {
                Logger.Warning("Номер гостиницы с Id={RoomId} не найден", id);
                throw new KeyNotFoundException($"Номер с ID={id} не найден.");
            }

            Logger.Information("Найден номер гостиницы: Id={RoomId}, RoomNumber={RoomNumber}", room.RoomId, room.RoomNumber);
            return room;
        }, $"Ошибка при получении номера гостиницы Id={id}");
    }

    /// <inheritdoc />
    public void Create(HotelRoom room)
    {
        ArgumentNullException.ThrowIfNull(room);
        EnsurePositiveId(room.CategoryId, nameof(room.CategoryId));

        Logger.Information(
            "Создание номера гостиницы: RoomNumber={RoomNumber}, Floor={Floor}, CategoryId={CategoryId}",
            room.RoomNumber,
            room.Floor,
            room.CategoryId);

        ExecuteWrite(() =>
        {
            Context.HotelRooms.Add(room);
            Context.SaveChanges();
            Logger.Information("Номер гостиницы создан с Id={RoomId}", room.RoomId);
        }, "номер гостиницы", $"Ошибка при создании номера гостиницы {room.RoomNumber}");
    }

    /// <inheritdoc />
    public void Update(HotelRoom room)
    {
        ArgumentNullException.ThrowIfNull(room);
        EnsurePositiveId(room.RoomId, nameof(room.RoomId));
        EnsurePositiveId(room.CategoryId, nameof(room.CategoryId));

        Logger.Information(
            "Обновление номера гостиницы: Id={RoomId}, RoomNumber={RoomNumber}, Floor={Floor}, CategoryId={CategoryId}",
            room.RoomId,
            room.RoomNumber,
            room.Floor,
            room.CategoryId);

        ExecuteWrite(() =>
        {
            HotelRoom existing = Context.HotelRooms.Find(room.RoomId)
                ?? throw new KeyNotFoundException($"Номер с ID={room.RoomId} не найден.");

            Context.Entry(existing).CurrentValues.SetValues(room);
            Context.SaveChanges();
            Logger.Information("Номер гостиницы Id={RoomId} успешно обновлён", room.RoomId);
        }, "номер гостиницы", $"Ошибка при обновлении номера гостиницы Id={room.RoomId}");
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        EnsurePositiveId(id, nameof(id));
        Logger.Information("Удаление номера гостиницы Id={RoomId}", id);

        ExecuteWrite(() =>
        {
            HotelRoom existing = Context.HotelRooms.Find(id)
                ?? throw new KeyNotFoundException($"Номер с ID={id} не найден.");

            Context.HotelRooms.Remove(existing);
            Context.SaveChanges();
            Logger.Information("Номер гостиницы Id={RoomId} успешно удалён", id);
        }, "номер гостиницы", $"Ошибка при удалении номера гостиницы Id={id}");
    }
}
