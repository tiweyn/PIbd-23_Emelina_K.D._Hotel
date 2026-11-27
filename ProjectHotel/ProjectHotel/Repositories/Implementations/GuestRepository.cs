using Microsoft.EntityFrameworkCore;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий гостей гостиницы на базе EF Core.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
/// <param name="logger">Логгер Serilog.</param>
public class GuestRepository(DataContext context, ILogger logger)
    : RepositoryBase(context, logger), IGuestRepository
{
    /// <inheritdoc />
    public IEnumerable<Guest> ReadAll()
    {
        Logger.Information("Запрос списка гостей");
        return ExecuteRead(() =>
        {
            List<Guest> result = Context.Guests
                .AsNoTracking()
                .OrderBy(g => g.GuestId)
                .ToList();

            Logger.Information("Получено гостей: {Count}", result.Count);
            return result;
        }, "Ошибка при чтении списка гостей");
    }

    /// <inheritdoc />
    public Guest ReadById(int id)
    {
        EnsurePositiveId(id, nameof(id));
        Logger.Information("Запрос гостя по Id={GuestId}", id);

        return ExecuteRead(() =>
        {
            Guest? guest = Context.Guests
                .AsNoTracking()
                .FirstOrDefault(g => g.GuestId == id);

            if (guest is null)
            {
                Logger.Warning("Гость с Id={GuestId} не найден", id);
                throw new KeyNotFoundException($"Гость с ID={id} не найден.");
            }

            Logger.Information("Найден гость: Id={GuestId}, FullName={FullName}", guest.GuestId, guest.FullName);
            return guest;
        }, $"Ошибка при получении гостя Id={id}");
    }

    /// <inheritdoc />
    public void Create(Guest guest)
    {
        ArgumentNullException.ThrowIfNull(guest);
        Logger.Information("Создание записи гостя: FullName={FullName}, Phone={Phone}", guest.FullName, guest.Phone);

        ExecuteWrite(() =>
        {
            Context.Guests.Add(guest);
            Context.SaveChanges();
            Logger.Information("Гость создан с Id={GuestId}", guest.GuestId);
        }, "гость", $"Ошибка при создании гостя {guest.FullName}");
    }

    /// <inheritdoc />
    public void Update(Guest guest)
    {
        ArgumentNullException.ThrowIfNull(guest);
        EnsurePositiveId(guest.GuestId, nameof(guest.GuestId));

        Logger.Information("Обновление записи гостя: Id={GuestId}, FullName={FullName}", guest.GuestId, guest.FullName);

        ExecuteWrite(() =>
        {
            Guest existing = Context.Guests.Find(guest.GuestId)
                ?? throw new KeyNotFoundException($"Гость с ID={guest.GuestId} не найден.");

            Context.Entry(existing).CurrentValues.SetValues(guest);
            Context.SaveChanges();
            Logger.Information("Гость Id={GuestId} успешно обновлён", guest.GuestId);
        }, "гость", $"Ошибка при обновлении гостя Id={guest.GuestId}");
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        EnsurePositiveId(id, nameof(id));
        Logger.Information("Удаление гостя Id={GuestId}", id);

        ExecuteWrite(() =>
        {
            Guest existing = Context.Guests.Find(id)
                ?? throw new KeyNotFoundException($"Гость с ID={id} не найден.");

            Context.Guests.Remove(existing);
            Context.SaveChanges();
            Logger.Information("Гость Id={GuestId} успешно удалён", id);
        }, "гость", $"Ошибка при удалении гостя Id={id}");
    }
}
