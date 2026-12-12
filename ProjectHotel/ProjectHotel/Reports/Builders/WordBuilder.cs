using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ProjectHotel.Reports.Builders;

/// <summary>
/// Строитель документов Microsoft Word (.docx) на базе DocumentFormat.OpenXml.
/// </summary>
public sealed class WordBuilder
{
    private const string DefaultFontName = "Times New Roman";
    private readonly List<OpenXmlElement> _elements = [];

    /// <summary>
    /// Добавляет заголовок раздела, оформленный жирным шрифтом.
    /// </summary>
    /// <param name="text">Текст заголовка.</param>
    /// <returns>Текущий экземпляр строителя для цепочки вызовов.</returns>
    public WordBuilder AddHeader(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        var runProps = new RunProperties(
            new RunFonts
            {
                Ascii = DefaultFontName,
                HighAnsi = DefaultFontName,
                ComplexScript = DefaultFontName
            },
            new Bold(),
            new FontSize { Val = "28" });

        var paragraphProps = new ParagraphProperties(
            new SpacingBetweenLines { Before = "200", After = "120" });

        var paragraph = new Paragraph(
            paragraphProps,
            new Run(runProps, new Text(text) { Space = SpaceProcessingModeValues.Preserve }));

        _elements.Add(paragraph);
        return this;
    }

    /// <summary>
    /// Добавляет абзац обычного текста.
    /// </summary>
    /// <param name="text">Текст абзаца.</param>
    /// <returns>Текущий экземпляр строителя для цепочки вызовов.</returns>
    public WordBuilder AddParagraph(string text)
    {
        var runProps = new RunProperties(
            new RunFonts
            {
                Ascii = DefaultFontName,
                HighAnsi = DefaultFontName,
                ComplexScript = DefaultFontName
            },
            new FontSize { Val = "22" });

        var paragraphProps = new ParagraphProperties(
            new SpacingBetweenLines { After = "100" });

        var paragraph = new Paragraph(
            paragraphProps,
            new Run(runProps, new Text(text ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve }));

        _elements.Add(paragraph);
        return this;
    }

    /// <summary>
    /// Добавляет таблицу с заданными ширинами колонок (в dxa) и границами, используя LINQ.
    /// Первая строка коллекции трактуется как заголовок таблицы.
    /// </summary>
    /// <param name="columnWidths">Ширины колонок в dxa (1/20 пункта).</param>
    /// <param name="rows">Строки таблицы, начиная со строки заголовков.</param>
    /// <returns>Текущий экземпляр строителя для цепочки вызовов.</returns>
    public WordBuilder AddTable(int[] columnWidths, IEnumerable<string[]> rows)
    {
        ArgumentNullException.ThrowIfNull(columnWidths);
        ArgumentNullException.ThrowIfNull(rows);

        if (columnWidths.Length == 0 || columnWidths.Any(w => w <= 0))
        {
            throw new ArgumentException("Ширины колонок должны быть заданы положительными числами.", nameof(columnWidths));
        }

        List<string[]> rowList = rows.ToList();
        if (rowList.Count == 0)
        {
            throw new ArgumentException("Таблица должна содержать хотя бы строку заголовков.", nameof(rows));
        }
        if (rowList.Any(r => r is null || r.Length != columnWidths.Length))
        {
            throw new ArgumentException(
                $"Каждая строка таблицы должна содержать ровно {columnWidths.Length} колонок.",
                nameof(rows));
        }

        string[] headerRow = rowList.First();
        IEnumerable<string[]> dataRows = rowList.Skip(1);

        var tableProperties = new TableProperties(
            new TableWidth
            {
                Width = columnWidths.Sum().ToString(CultureInfo.InvariantCulture),
                Type = TableWidthUnitValues.Dxa
            },
            new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 6, Color = "808080" },
                new LeftBorder { Val = BorderValues.Single, Size = 6, Color = "808080" },
                new BottomBorder { Val = BorderValues.Single, Size = 6, Color = "808080" },
                new RightBorder { Val = BorderValues.Single, Size = 6, Color = "808080" },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4, Color = "BFBFBF" }),
            new TableLayout { Type = TableLayoutValues.Fixed });

        var tableGrid = new TableGrid(
            columnWidths.Select(width => new GridColumn
            {
                Width = width.ToString(CultureInfo.InvariantCulture)
            }));

        var table = new Table(tableProperties, tableGrid);

        var openXmlHeaderRow = new TableRow(new TableRowProperties(new TableHeader()));
        openXmlHeaderRow.Append(headerRow.Select((cellText, index) => CreateCell(cellText, columnWidths[index], isHeader: true)));
        table.Append(openXmlHeaderRow);

        foreach (TableRow dataRow in dataRows.Select(row =>
            new TableRow(row.Select((cellText, index) => CreateCell(cellText, columnWidths[index], isHeader: false)))))
        {
            table.Append(dataRow);
        }

        _elements.Add(table);
        return this;
    }

    /// <summary>
    /// Сохраняет сформированный документ Word по указанному пути.
    /// </summary>
    /// <param name="filePath">Путь к выходному файлу .docx.</param>
    public void Save(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using WordprocessingDocument document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
        MainDocumentPart mainPart = document.AddMainDocumentPart();

        var body = new Body(_elements.Select(e => e.CloneNode(deep: true)));
        mainPart.Document = new Document(body);
        mainPart.Document.Save();
    }

    private static TableCell CreateCell(string text, int widthDxa, bool isHeader)
    {
        var cellProps = new TableCellProperties(
            new TableCellWidth
            {
                Width = widthDxa.ToString(CultureInfo.InvariantCulture),
                Type = TableWidthUnitValues.Dxa
            });

        if (isHeader)
        {
            cellProps.Append(new Shading
            {
                Val = ShadingPatternValues.Clear,
                Color = "auto",
                Fill = "D9E1F2"
            });
        }

        cellProps.Append(new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center });

        var runProps = new RunProperties(
            new RunFonts
            {
                Ascii = DefaultFontName,
                HighAnsi = DefaultFontName,
                ComplexScript = DefaultFontName
            });

        if (isHeader)
        {
            runProps.Append(new Bold());
        }

        runProps.Append(new FontSize { Val = "20" });

        var paragraph = new Paragraph(
            new ParagraphProperties(new SpacingBetweenLines { Before = "40", After = "40" }),
            new Run(runProps, new Text(text ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve }));

        return new TableCell(cellProps, paragraph);
    }
}
