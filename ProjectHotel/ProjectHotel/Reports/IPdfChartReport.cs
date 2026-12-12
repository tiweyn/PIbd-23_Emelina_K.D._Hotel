namespace ProjectHotel.Reports;

/// <summary>
/// Контракт PDF-отчёта с круговой диаграммой по бронированиям на выбранную дату.
/// </summary>
public interface IPdfChartReport : IDisposable
{
    /// <summary>
    /// Формирует PDF-документ с круговой диаграммой бронирований на указанную дату.
    /// </summary>
    /// <param name="filePath">Путь к выходному файлу .pdf.</param>
    /// <param name="reportDate">Целевая дата отчёта.</param>
    /// <param name="metric">Показатель для построения диаграммы.</param>
    void Generate(string filePath, DateTime reportDate, PdfChartMetric metric = PdfChartMetric.Revenue);
}
