namespace ProjectHotel.Reports;

/// <summary>
/// Показатель, отображаемый на круговой диаграмме PDF-отчёта по бронированиям.
/// </summary>
public enum PdfChartMetric
{
    /// <summary>Распределение дохода от бронирований по категориям номеров.</summary>
    Revenue = 0,

    /// <summary>Распределение количества активных бронирований по категориям номеров.</summary>
    BookingCount = 1
}
