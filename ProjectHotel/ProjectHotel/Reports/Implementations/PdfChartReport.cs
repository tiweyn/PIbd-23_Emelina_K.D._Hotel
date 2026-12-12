using System.Globalization;
using ProjectHotel.Entities;
using ProjectHotel.Reports.Builders;
using ProjectHotel.Repositories;
using Serilog;

namespace ProjectHotel.Reports.Implementations;

/// <summary>
/// PDF-отчёт с круговой диаграммой распределения бронирований по категориям номеров на выбранную дату.
/// </summary>
public sealed class PdfChartReport(
    IRoomCategoryRepository categoryRepository,
    IHotelRoomRepository roomRepository,
    IBookingRepository bookingRepository,
    ILogger logger) : IPdfChartReport
{
    private readonly IRoomCategoryRepository _categoryRepository =
        categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
    private readonly IHotelRoomRepository _roomRepository =
        roomRepository ?? throw new ArgumentNullException(nameof(roomRepository));
    private readonly IBookingRepository _bookingRepository =
        bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
    private readonly ILogger _logger =
        logger ?? throw new ArgumentNullException(nameof(logger));
    private bool _disposed;

    /// <inheritdoc />
    public void Generate(string filePath, DateTime reportDate, PdfChartMetric metric = PdfChartMetric.Revenue)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        DateTime targetDate = reportDate.Date;
        string metricTitle = metric == PdfChartMetric.Revenue
            ? "Доход от бронирований (₽)"
            : "Количество активных бронирований (шт.)";

        _logger.Information(
            "Формирование PDF-отчёта с круговой диаграммой: FilePath={FilePath}, ReportDate={ReportDate:yyyy-MM-dd}, Metric={Metric}",
            filePath,
            targetDate,
            metric);

        try
        {
            Dictionary<int, string> categoryNames = _categoryRepository.ReadAll()
                .ToDictionary(c => c.CategoryId, c => c.CategoryName);

            Dictionary<int, string> roomToCategoryName = _roomRepository.ReadAll()
                .ToDictionary(
                    r => r.RoomId,
                    r => categoryNames.GetValueOrDefault(r.CategoryId, $"Категория ID={r.CategoryId}"));

            List<Booking> activeBookings = _bookingRepository.ReadAll()
                .Where(b => b.CheckInDate.Date <= targetDate && b.CheckOutDate.Date >= targetDate)
                .ToList();

            var grouped = activeBookings
                .Where(b => roomToCategoryName.ContainsKey(b.RoomId))
                .GroupBy(b => roomToCategoryName[b.RoomId])
                .Select(g => new
                {
                    CategoryName = g.Key,
                    BookingCount = g.Count(),
                    TotalRevenue = g.Sum(b => b.TotalCost),
                    MetricValue = metric == PdfChartMetric.Revenue
                        ? (double)g.Sum(b => b.TotalCost)
                        : g.Count()
                })
                .Where(x => x.MetricValue > 0)
                .OrderByDescending(x => x.MetricValue)
                .ToList();

            var builder = new PdfBuilder();
            builder
                .AddHeader("Аналитический отчёт по бронированиям гостиницы")
                .AddParagraph($"Целевая дата: {targetDate:dd.MM.yyyy}")
                .AddParagraph($"Показатель диаграммы: {metricTitle}")
                .AddParagraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

            if (grouped.Count == 0)
            {
                builder.AddParagraph(
                    $"На дату {targetDate:dd.MM.yyyy} активных бронирований с положительным значением показателя не найдено.");
            }
            else
            {
                List<(string Label, double Value)> slices = grouped
                    .Select(x => (x.CategoryName, x.MetricValue))
                    .ToList();

                builder.AddPieChart($"Распределение по категориям номеров ({metricTitle})", slices);

                double totalMetric = grouped.Sum(x => x.MetricValue);
                CultureInfo ruCulture = CultureInfo.GetCultureInfo("ru-RU");

                builder.AddHeader("Сводка значений по категориям");
                foreach (var item in grouped)
                {
                    double share = totalMetric > 0 ? item.MetricValue / totalMetric * 100.0 : 0.0;
                    string valueText = metric == PdfChartMetric.Revenue
                        ? $"{item.TotalRevenue.ToString("N2", ruCulture)} ₽ (бронирований: {item.BookingCount})"
                        : $"{item.BookingCount} шт. (доход: {item.TotalRevenue.ToString("N2", ruCulture)} ₽)";

                    builder.AddParagraph($"• {item.CategoryName}: {valueText} — {share:F1}%");
                }

                string totalLine = metric == PdfChartMetric.Revenue
                    ? $"Итого: {grouped.Sum(x => x.TotalRevenue).ToString("N2", ruCulture)} ₽ (активных бронирований: {activeBookings.Count})"
                    : $"Итого активных бронирований: {activeBookings.Count}";
                builder.AddParagraph(totalLine);
            }

            builder.Save(filePath);

            _logger.Information(
                "PDF-отчёт успешно сформирован: {FilePath}, АктивныхБронирований={Count}, Сегментов={Slices}",
                filePath,
                activeBookings.Count,
                grouped.Count);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при формировании PDF-отчёта: {FilePath}", filePath);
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
        (_bookingRepository as IDisposable)?.Dispose();
        _disposed = true;
    }
}
