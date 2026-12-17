using Microsoft.EntityFrameworkCore;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий дополнительных платных услуг на базе EF Core.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
/// <param name="logger">Логгер Serilog.</param>
public class ExtraServiceRepository(DataContext context, ILogger logger)
    : RepositoryBase(context, logger), IExtraServiceRepository
{
    /// <inheritdoc />
    public IEnumerable<ExtraService> ReadAll()
    {
        Logger.Information("Запрос списка дополнительных услуг");
        return ExecuteRead(() =>
        {
            List<ExtraService> result = Context.ExtraServices
                .AsNoTracking()
                .OrderBy(s => s.ServiceId)
                .ToList();

            Logger.Information("Получено дополнительных услуг: {Count}", result.Count);
            return result;
        }, "Ошибка при чтении списка дополнительных услуг");
    }

    /// <inheritdoc />
    public ExtraService ReadById(int id)
    {
        EnsurePositiveId(id, nameof(id));
        Logger.Information("Запрос дополнительной услуги по Id={ServiceId}", id);

        return ExecuteRead(() =>
        {
            ExtraService? service = Context.ExtraServices
                .AsNoTracking()
                .FirstOrDefault(s => s.ServiceId == id);

            if (service is null)
            {
                Logger.Warning("Дополнительная услуга с Id={ServiceId} не найдена", id);
                throw new KeyNotFoundException($"Услуга с ID={id} не найдена.");
            }

            Logger.Information("Найдена услуга: Id={ServiceId}, Name={ServiceName}", service.ServiceId, service.ServiceName);
            return service;
        }, $"Ошибка при получении услуги Id={id}");
    }

    /// <inheritdoc />
    public void Create(ExtraService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        Logger.Information("Создание услуги: Name={ServiceName}, Price={Price}", service.ServiceName, service.Price);

        ExecuteWrite(() =>
        {
            Context.ExtraServices.Add(service);
            Context.SaveChanges();
            Logger.Information("Услуга создана с Id={ServiceId}", service.ServiceId);
        }, "дополнительная услуга", $"Ошибка при создании услуги {service.ServiceName}");
    }

    /// <inheritdoc />
    public void Update(ExtraService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        EnsurePositiveId(service.ServiceId, nameof(service.ServiceId));

        Logger.Information("Обновление услуги: Id={ServiceId}, Name={ServiceName}, Price={Price}", service.ServiceId, service.ServiceName, service.Price);

        ExecuteWrite(() =>
        {
            ExtraService existing = Context.ExtraServices.Find(service.ServiceId)
                ?? throw new KeyNotFoundException($"Услуга с ID={service.ServiceId} не найдена.");

            Context.Entry(existing).CurrentValues.SetValues(service);
            Context.SaveChanges();
            Logger.Information("Услуга Id={ServiceId} успешно обновлена", service.ServiceId);
        }, "дополнительная услуга", $"Ошибка при обновлении услуги Id={service.ServiceId}");
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        EnsurePositiveId(id, nameof(id));
        Logger.Information("Удаление услуги Id={ServiceId}", id);

        ExecuteWrite(() =>
        {
            ExtraService existing = Context.ExtraServices.Find(id)
                ?? throw new KeyNotFoundException($"Услуга с ID={id} не найдена.");

            Context.ExtraServices.Remove(existing);
            Context.SaveChanges();
            Logger.Information("Услуга Id={ServiceId} успешно удалена", id);
        }, "дополнительная услуга", $"Ошибка при удалении услуги Id={id}");
    }
}
