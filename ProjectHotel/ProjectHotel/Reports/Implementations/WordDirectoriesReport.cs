using System.Globalization;
using ProjectHotel.Entities;
using ProjectHotel.Reports.Builders;
using ProjectHotel.Repositories;
using Serilog;

namespace ProjectHotel.Reports.Implementations;

/// <summary>
/// Отчёт выгрузки выбранных справочников гостиницы в документ Word (.docx).
/// </summary>
public sealed class WordDirectoriesReport(
    IRoomCategoryRepository categoryRepository,
    IHotelRoomRepository roomRepository,
    IGuestRepository guestRepository,
    IExtraServiceRepository serviceRepository,
    ILogger logger) : IWordDirectoriesReport
{
    private readonly IRoomCategoryRepository _categoryRepository =
        categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
    private readonly IHotelRoomRepository _roomRepository =
        roomRepository ?? throw new ArgumentNullException(nameof(roomRepository));
    private readonly IGuestRepository _guestRepository =
        guestRepository ?? throw new ArgumentNullException(nameof(guestRepository));
    private readonly IExtraServiceRepository _serviceRepository =
        serviceRepository ?? throw new ArgumentNullException(nameof(serviceRepository));
    private readonly ILogger _logger =
        logger ?? throw new ArgumentNullException(nameof(logger));
    private bool _disposed;

    /// <inheritdoc />
    public void Generate(string filePath, WordReportSelection selection)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(selection);

        if (!selection.HasAnySelected)
        {
            throw new ArgumentException("Выберите хотя бы один справочник для выгрузки.", nameof(selection));
        }

        _logger.Information(
            "Формирование Word-отчёта справочников: FilePath={FilePath}, Categories={Categories}, Rooms={Rooms}, Guests={Guests}, Services={Services}",
            filePath,
            selection.IncludeRoomCategories,
            selection.IncludeHotelRooms,
            selection.IncludeGuests,
            selection.IncludeExtraServices);

        try
        {
            var builder = new WordBuilder();
            builder
                .AddHeader("Выгрузка справочников гостиницы")
                .AddParagraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

            if (selection.IncludeRoomCategories)
            {
                AppendRoomCategories(builder);
            }

            if (selection.IncludeHotelRooms)
            {
                AppendHotelRooms(builder);
            }

            if (selection.IncludeGuests)
            {
                AppendGuests(builder);
            }

            if (selection.IncludeExtraServices)
            {
                AppendExtraServices(builder);
            }

            builder.Save(filePath);

            _logger.Information("Word-отчёт справочников успешно сформирован: {FilePath}", filePath);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при формировании Word-отчёта справочников: {FilePath}", filePath);
            throw;
        }
    }

    private void AppendRoomCategories(WordBuilder builder)
    {
        List<RoomCategory> categories = _categoryRepository.ReadAll()
            .OrderBy(c => c.CategoryId)
            .ToList();

        builder
            .AddHeader("Категории номеров")
            .AddParagraph($"Всего записей: {categories.Count}");

        IEnumerable<string[]> rows = new[]
        {
            new[] { "ID", "Название", "Мест", "Цена за сутки (₽)", "Удобства" }
        }.Concat(categories.Select(c => new[]
        {
            c.CategoryId.ToString(CultureInfo.InvariantCulture),
            c.CategoryName,
            c.Capacity.ToString(CultureInfo.InvariantCulture),
            c.PricePerNight.ToString("N2", CultureInfo.GetCultureInfo("ru-RU")),
            c.Amenities.ToString()
        }));

        builder.AddTable([900, 2400, 900, 1800, 3000], rows);
    }

    private void AppendHotelRooms(WordBuilder builder)
    {
        Dictionary<int, string> categoryNames = _categoryRepository.ReadAll()
            .ToDictionary(c => c.CategoryId, c => c.CategoryName);

        List<HotelRoom> rooms = _roomRepository.ReadAll()
            .OrderBy(r => r.RoomNumber)
            .ToList();

        builder
            .AddHeader("Номера гостиницы")
            .AddParagraph($"Всего записей: {rooms.Count}");

        IEnumerable<string[]> rows = new[]
        {
            new[] { "ID", "Номер комнаты", "Этаж", "Категория" }
        }.Concat(rooms.Select(r => new[]
        {
            r.RoomId.ToString(CultureInfo.InvariantCulture),
            r.RoomNumber,
            r.Floor.ToString(CultureInfo.InvariantCulture),
            categoryNames.GetValueOrDefault(r.CategoryId, $"ID={r.CategoryId}")
        }));

        builder.AddTable([1000, 2400, 1400, 4200], rows);
    }

    private void AppendGuests(WordBuilder builder)
    {
        List<Guest> guests = _guestRepository.ReadAll()
            .OrderBy(g => g.FullName)
            .ToList();

        builder
            .AddHeader("Гости гостиницы")
            .AddParagraph($"Всего записей: {guests.Count}");

        IEnumerable<string[]> rows = new[]
        {
            new[] { "ID", "ФИО", "Телефон", "Паспорт" }
        }.Concat(guests.Select(g => new[]
        {
            g.GuestId.ToString(CultureInfo.InvariantCulture),
            g.FullName,
            g.Phone,
            g.PassportNumber
        }));

        builder.AddTable([900, 3600, 2200, 2300], rows);
    }

    private void AppendExtraServices(WordBuilder builder)
    {
        List<ExtraService> services = _serviceRepository.ReadAll()
            .OrderBy(s => s.ServiceName)
            .ToList();

        builder
            .AddHeader("Дополнительные услуги")
            .AddParagraph($"Всего записей: {services.Count}");

        IEnumerable<string[]> rows = new[]
        {
            new[] { "ID", "Наименование услуги", "Цена (₽)" }
        }.Concat(services.Select(s => new[]
        {
            s.ServiceId.ToString(CultureInfo.InvariantCulture),
            s.ServiceName,
            s.Price.ToString("N2", CultureInfo.GetCultureInfo("ru-RU"))
        }));

        builder.AddTable([1100, 5600, 2300], rows);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        (_categoryRepository as IDisposable)?.Dispose();
        (_roomRepository as IDisposable)?.Dispose();
        (_guestRepository as IDisposable)?.Dispose();
        (_serviceRepository as IDisposable)?.Dispose();
        _disposed = true;
    }
}
