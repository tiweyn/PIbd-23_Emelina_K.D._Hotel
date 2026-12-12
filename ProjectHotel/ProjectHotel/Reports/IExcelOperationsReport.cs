namespace ProjectHotel.Reports;

/// <summary>
/// Контракт отчёта выгрузки операций выбранной категории номеров за период в Excel (.xlsx).
/// </summary>
public interface IExcelOperationsReport : IDisposable
{
    /// <summary>
    /// Формирует сводный Excel-отчёт по бронированиям и заказам услуг только для выбранной категории номеров за период.
    /// </summary>
    /// <param name="filePath">Путь к выходному файлу .xlsx.</param>
    /// <param name="fromDate">Начальная дата периода.</param>
    /// <param name="toDate">Конечная дата периода.</param>
    /// <param name="categoryId">Идентификатор выбранной категории номеров.</param>
    void Generate(string filePath, DateTime fromDate, DateTime toDate, int categoryId);
}
