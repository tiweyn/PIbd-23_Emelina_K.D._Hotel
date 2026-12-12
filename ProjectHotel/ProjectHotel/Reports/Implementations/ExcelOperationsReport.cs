using System.Globalization;
using ProjectHotel.Entities;
using ProjectHotel.Reports.Builders;
using ProjectHotel.Repositories;
using Serilog;

namespace ProjectHotel.Reports.Implementations;

/// <summary>
/// Сводный Excel-отчёт по операциям (бронирования и заказы услуг) выбранной категории номеров за период.
/// </summary>
public sealed class ExcelOperationsReport(
    IRoomCategoryRepository categoryRepository,
    IHotelRoomRepository roomRepository,
    IGuestRepository guestRepository,
    IExtraServiceRepository serviceRepository,
    IBookingRepository bookingRepository,
    IServiceOrderRepository orderRepository,
    ILogger logger) : IExcelOperationsReport
{
    private const string OperationBooking = "Бронирование";
    private const string OperationServiceOrder = "Заказ доп. услуг";

    private readonly IRoomCategoryRepository _categoryRepository =
        categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
    private readonly IHotelRoomRepository _roomRepository =
        roomRepository ?? throw new ArgumentNullException(nameof(roomRepository));
    private readonly IGuestRepository _guestRepository =
        guestRepository ?? throw new ArgumentNullException(nameof(guestRepository));
    private readonly IExtraServiceRepository _serviceRepository =
        serviceRepository ?? throw new ArgumentNullException(nameof(serviceRepository));
    private readonly IBookingRepository _bookingRepository =
        bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
    private readonly IServiceOrderRepository _orderRepository =
        orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
    private readonly ILogger _logger =
        logger ?? throw new ArgumentNullException(nameof(logger));
    private bool _disposed;

    /// <inheritdoc />
    public void Generate(string filePath, DateTime fromDate, DateTime toDate, int categoryId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(categoryId);

        DateTime start = fromDate.Date;
        DateTime end = toDate.Date;
        if (start > end)
        {
            throw new ArgumentException("Начальная дата периода не может быть позже конечной даты.", nameof(fromDate));
        }

        RoomCategory category = _categoryRepository.ReadById(categoryId);

        _logger.Information(
            "Формирование Excel-отчёта по операциям категории: FilePath={FilePath}, CategoryId={CategoryId}, CategoryName={CategoryName}, FromDate={FromDate:yyyy-MM-dd}, ToDate={ToDate:yyyy-MM-dd}",
            filePath,
            categoryId,
            category.CategoryName,
            start,
            end);

        try
        {
            Dictionary<int, HotelRoom> categoryRooms = _roomRepository.ReadAll()
                .Where(r => r.CategoryId == categoryId)
                .ToDictionary(r => r.RoomId);

            Dictionary<int, string> guestNames = _guestRepository.ReadAll()
                .ToDictionary(g => g.GuestId, g => g.FullName);

            Dictionary<int, decimal> servicePrices = _serviceRepository.ReadAll()
                .ToDictionary(s => s.ServiceId, s => s.Price);

            List<Booking> allBookings = _bookingRepository.ReadAll().ToList();

            Dictionary<int, Booking> categoryBookingsById = allBookings
                .Where(b => categoryRooms.ContainsKey(b.RoomId))
                .ToDictionary(b => b.BookingId);

            IEnumerable<OperationRow> bookingRows = allBookings
                .Where(b => categoryRooms.ContainsKey(b.RoomId) && b.CheckInDate.Date <= end && b.CheckOutDate.Date >= start)
                .Select(b =>
                {
                    int nights = Math.Max(1, (b.CheckOutDate.Date - b.CheckInDate.Date).Days);
                    return new OperationRow(
                        b.CheckInDate,
                        OperationBooking,
                        categoryRooms[b.RoomId].RoomNumber,
                        guestNames.GetValueOrDefault(b.GuestId, $"ID={b.GuestId}"),
                        nights,
                        b.TotalCost,
                        null,
                        null,
                        b.TotalCost);
                });

            IEnumerable<OperationRow> orderRows = _orderRepository.ReadAll()
                .Where(o => o.OrderDate.Date >= start && o.OrderDate.Date <= end && categoryBookingsById.ContainsKey(o.BookingId))
                .Select(o =>
                {
                    Booking booking = categoryBookingsById[o.BookingId];
                    int itemsCount = o.Items.Sum(i => i.Count);
                    decimal orderTotal = o.Items.Sum(i => i.Count * servicePrices.GetValueOrDefault(i.ServiceId, 0m));

                    return new OperationRow(
                        o.OrderDate,
                        OperationServiceOrder,
                        categoryRooms[booking.RoomId].RoomNumber,
                        guestNames.GetValueOrDefault(booking.GuestId, $"ID={booking.GuestId}"),
                        null,
                        null,
                        itemsCount,
                        orderTotal,
                        orderTotal);
                });

            List<OperationRow> combinedRows = bookingRows
                .Concat(orderRows)
                .OrderBy(r => r.OperationDate)
                .ThenBy(r => r.OperationType)
                .ToList();

            Dictionary<string, int> countsByType = combinedRows
                .GroupBy(r => r.OperationType)
                .ToDictionary(g => g.Key, g => g.Count());

            int bookingsCount = countsByType.GetValueOrDefault(OperationBooking, 0);
            int ordersCount = countsByType.GetValueOrDefault(OperationServiceOrder, 0);

            string[] headers =
            [
                "Дата операции",
                "Тип операции",
                "Номер",
                "Гость",
                "Ночей (бронирование)",
                "Сумма проживания (₽)",
                "Услуг в заказе (шт.)",
                "Сумма доп. услуг (₽)",
                "Итого по операции (₽)"
            ];

            List<string[]> dataRows = combinedRows
                .Select(r => new[]
                {
                    r.OperationDate.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
                    r.OperationType,
                    r.RoomNumber,
                    r.GuestName,
                    r.Nights?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
                    r.BookingAmount?.ToString("F2", CultureInfo.InvariantCulture) ?? string.Empty,
                    r.ServiceItemsCount?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
                    r.ServicesAmount?.ToString("F2", CultureInfo.InvariantCulture) ?? string.Empty,
                    r.TotalAmount.ToString("F2", CultureInfo.InvariantCulture)
                })
                .ToList();

            string[] totalRow =
            [
                "Итого",
                $"Операций: {combinedRows.Count}",
                string.Empty,
                string.Empty,
                combinedRows.Sum(r => r.Nights ?? 0).ToString(CultureInfo.InvariantCulture),
                combinedRows.Sum(r => r.BookingAmount ?? 0m).ToString("F2", CultureInfo.InvariantCulture),
                combinedRows.Sum(r => r.ServiceItemsCount ?? 0).ToString(CultureInfo.InvariantCulture),
                combinedRows.Sum(r => r.ServicesAmount ?? 0m).ToString("F2", CultureInfo.InvariantCulture),
                combinedRows.Sum(r => r.TotalAmount).ToString("F2", CultureInfo.InvariantCulture)
            ];

            double[] columnWidths = [18, 20, 12, 28, 20, 22, 20, 22, 22];

            var builder = new ExcelBuilder();
            builder
                .SetSheetName("Операции по категории")
                .AddHeader($"Отчёт по операциям категории «{category.CategoryName}»")
                .AddParagraph($"Период: {start:dd.MM.yyyy} — {end:dd.MM.yyyy} | Бронирований: {bookingsCount}, Заказов услуг: {ordersCount} | Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}")
                .AddTable(headers, dataRows, totalRow, columnWidths)
                .Save(filePath);

            _logger.Information(
                "Excel-отчёт успешно сформирован: {FilePath}, Категория={CategoryName}, Бронирований={Bookings}, ЗаказовУслуг={Orders}, ОбщийДоход={TotalAmount}",
                filePath,
                category.CategoryName,
                bookingsCount,
                ordersCount,
                combinedRows.Sum(r => r.TotalAmount));
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при формировании Excel-отчёта: {FilePath}", filePath);
            throw;
        }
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
        (_bookingRepository as IDisposable)?.Dispose();
        (_orderRepository as IDisposable)?.Dispose();
        _disposed = true;
    }

    private sealed record OperationRow(
        DateTime OperationDate,
        string OperationType,
        string RoomNumber,
        string GuestName,
        int? Nights,
        decimal? BookingAmount,
        int? ServiceItemsCount,
        decimal? ServicesAmount,
        decimal TotalAmount);
}
