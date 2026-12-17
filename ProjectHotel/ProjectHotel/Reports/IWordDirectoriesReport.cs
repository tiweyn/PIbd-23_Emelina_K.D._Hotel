namespace ProjectHotel.Reports;

/// <summary>
/// Контракт отчёта выгрузки выбранных справочников гостиницы в документ Word (.docx).
/// </summary>
public interface IWordDirectoriesReport : IDisposable
{
    /// <summary>
    /// Формирует Word-отчёт с выбранными справочниками и сохраняет его в файл.
    /// </summary>
    /// <param name="filePath">Путь к выходному файлу .docx.</param>
    /// <param name="selection">Выбор справочников для выгрузки.</param>
    void Generate(string filePath, WordReportSelection selection);
}
