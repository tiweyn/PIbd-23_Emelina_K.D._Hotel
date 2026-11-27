using Microsoft.EntityFrameworkCore;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий дополнительных платных услуг на базе EF Core.
/// </summary>
public class ExtraServiceRepository : IExtraServiceRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public ExtraServiceRepository(DataContext context, ILogger logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<ExtraService> ReadAll()
    {
        _logger.Information("Запрос списка дополнительных услуг");
        try
        {
            List<ExtraService> result = _context.ExtraServices
                .AsNoTracking()
                .OrderBy(s => s.ServiceId)
                .ToList();

            _logger.Information("Получено дополнительных услуг: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при чтении списка дополнительных услуг");
            throw;
        }
    }

    public ExtraService ReadById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Некорректный ID услуги", nameof(id));
        }

        _logger.Information("Запрос дополнительной услуги по Id={ServiceId}", id);
        try
        {
            ExtraService? service = _context.ExtraServices
                .AsNoTracking()
                .FirstOrDefault(s => s.ServiceId == id);

            if (service is null)
            {
                _logger.Warning("Дополнительная услуга с Id={ServiceId} не найдена", id);
                throw new KeyNotFoundException($"Услуга с ID={id} не найдена");
            }

            _logger.Information("Найдена услуга: Id={ServiceId}, Name={ServiceName}", service.ServiceId, service.ServiceName);
            return service;
        }
        catch (Exception ex) when (ex is not KeyNotFoundException)
        {
            _logger.Error(ex, "Ошибка при получении услуги Id={ServiceId}", id);
            throw;
        }
    }

    public void Create(ExtraService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        _logger.Information("Создание услуги: Name={ServiceName}, Price={Price}", service.ServiceName, service.Price);

        try
        {
            _context.ExtraServices.Add(service);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Услуга создана с Id={ServiceId}", service.ServiceId);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при создании услуги {ServiceName}", service.ServiceName);
            throw;
        }
    }

    public void Update(ExtraService service)
    {
        ArgumentNullException.ThrowIfNull(service);
        if (service.ServiceId <= 0)
        {
            throw new ArgumentException("Некорректный ID услуги", nameof(service.ServiceId));
        }

        _logger.Information("Обновление услуги: Id={ServiceId}, Name={ServiceName}, Price={Price}", service.ServiceId, service.ServiceName, service.Price);

        try
        {
            ExtraService existing = _context.ExtraServices.Find(service.ServiceId)
                ?? throw new KeyNotFoundException($"Услуга с ID={service.ServiceId} не найдена");

            _context.Entry(existing).CurrentValues.SetValues(service);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Услуга Id={ServiceId} успешно обновлена", service.ServiceId);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при обновлении услуги Id={ServiceId}", service.ServiceId);
            throw;
        }
    }

    public void Delete(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Некорректный ID услуги", nameof(id));
        }

        _logger.Information("Удаление услуги Id={ServiceId}", id);
        try
        {
            ExtraService existing = _context.ExtraServices.Find(id)
                ?? throw new KeyNotFoundException($"Услуга с ID={id} не найдена");

            _context.ExtraServices.Remove(existing);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Услуга Id={ServiceId} успешно удалена", id);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при удалении услуги Id={ServiceId}", id);
            throw;
        }
    }
}
