using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using SColor = DocumentFormat.OpenXml.Spreadsheet.Color;
using SFont = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace ProjectHotel.Reports.Builders;

/// <summary>
/// Строитель таблиц Microsoft Excel (.xlsx) на базе DocumentFormat.OpenXml.
/// Поддерживает заголовки, стилизацию ячеек, валидацию колонок и строку «Итого».
/// </summary>
public sealed class ExcelBuilder
{
    private const uint StyleDefault = 0;
    private const uint StyleHeader = 1;
    private const uint StyleParagraph = 2;
    private const uint StyleTableHeader = 3;
    private const uint StyleTableText = 4;
    private const uint StyleTableNumber = 5;
    private const uint StyleTotalText = 6;
    private const uint StyleTotalNumber = 7;

    private readonly List<ExcelBlock> _blocks = [];
    private string _sheetName = "Отчёт";

    /// <summary>
    /// Задаёт имя листа рабочей книги.
    /// </summary>
    /// <param name="sheetName">Название листа (до 31 символа).</param>
    /// <returns>Текущий экземпляр строителя.</returns>
    public ExcelBuilder SetSheetName(string sheetName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sheetName);
        _sheetName = sheetName.Length > 31 ? sheetName[..31] : sheetName;
        return this;
    }

    /// <summary>
    /// Добавляет строку-заголовок листа, оформленную жирным шрифтом.
    /// </summary>
    /// <param name="text">Текст заголовка.</param>
    /// <returns>Текущий экземпляр строителя.</returns>
    public ExcelBuilder AddHeader(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        _blocks.Add(new TextBlock(text, true));
        return this;
    }

    /// <summary>
    /// Добавляет строку пояснительного текста.
    /// </summary>
    /// <param name="text">Текст строки.</param>
    /// <returns>Текущий экземпляр строителя.</returns>
    public ExcelBuilder AddParagraph(string text)
    {
        _blocks.Add(new TextBlock(text ?? string.Empty, false));
        return this;
    }

    /// <summary>
    /// Добавляет таблицу с валидацией числа колонок и опциональной строкой «Итого» (жирный шрифт).
    /// </summary>
    /// <param name="headers">Заголовки колонок таблицы.</param>
    /// <param name="rows">Строки данных таблицы.</param>
    /// <param name="totalRow">Необязательная итоговая строка таблицы.</param>
    /// <param name="columnWidths">Необязательные ширины колонок.</param>
    /// <returns>Текущий экземпляр строителя.</returns>
    public ExcelBuilder AddTable(
        string[] headers,
        IEnumerable<string[]> rows,
        string[]? totalRow = null,
        double[]? columnWidths = null)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(rows);

        if (headers.Length == 0 || headers.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("Таблица должна содержать непустые заголовки колонок.", nameof(headers));
        }

        List<string[]> dataRows = rows.ToList();
        if (dataRows.Any(r => r is null || r.Length != headers.Length))
        {
            throw new ArgumentException(
                $"Каждая строка данных должна содержать ровно {headers.Length} колонок.",
                nameof(rows));
        }

        if (totalRow is not null && totalRow.Length != headers.Length)
        {
            throw new ArgumentException(
                $"Строка «Итого» должна содержать ровно {headers.Length} колонок.",
                nameof(totalRow));
        }

        if (columnWidths is not null && (columnWidths.Length != headers.Length || columnWidths.Any(w => w <= 0)))
        {
            throw new ArgumentException(
                $"Количество положительных ширин колонок должно равняться {headers.Length}.",
                nameof(columnWidths));
        }

        _blocks.Add(new TableBlock(headers, dataRows, totalRow, columnWidths));
        return this;
    }

    /// <summary>
    /// Сохраняет сформированную книгу Excel по указанному пути.
    /// </summary>
    /// <param name="filePath">Путь к выходному файлу .xlsx.</param>
    public void Save(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using SpreadsheetDocument document = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
        WorkbookPart workbookPart = document.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();

        WorkbookStylesPart stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        stylesPart.Stylesheet = CreateStylesheet();
        stylesPart.Stylesheet.Save();

        WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        var sheetData = new SheetData();
        Columns? columns = BuildColumns();

        uint rowIndex = 1;
        foreach (ExcelBlock block in _blocks)
        {
            switch (block)
            {
                case TextBlock textBlock:
                    sheetData.Append(CreateTextRow(rowIndex++, textBlock.Text, textBlock.IsHeader ? StyleHeader : StyleParagraph));
                    break;

                case TableBlock tableBlock:
                    rowIndex++;
                    sheetData.Append(CreateDataRow(rowIndex++, tableBlock.Headers, isHeader: true, isTotal: false));

                    foreach (string[] dataRow in tableBlock.Rows)
                    {
                        sheetData.Append(CreateDataRow(rowIndex++, dataRow, isHeader: false, isTotal: false));
                    }

                    if (tableBlock.TotalRow is not null)
                    {
                        sheetData.Append(CreateDataRow(rowIndex++, tableBlock.TotalRow, isHeader: false, isTotal: true));
                    }
                    break;
            }
        }

        var worksheet = new Worksheet();
        if (columns is not null)
        {
            worksheet.Append(columns);
        }
        worksheet.Append(sheetData);
        worksheetPart.Worksheet = worksheet;
        worksheetPart.Worksheet.Save();

        Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
        sheets.Append(new Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = _sheetName
        });

        workbookPart.Workbook.Save();
    }

    private Columns? BuildColumns()
    {
        List<TableBlock> tables = _blocks.OfType<TableBlock>().ToList();
        if (tables.Count == 0)
        {
            return null;
        }

        int maxCols = tables.Max(t => t.Headers.Length);
        var columns = new Columns();

        for (int col = 0; col < maxCols; col++)
        {
            double width = 18;
            foreach (TableBlock table in tables)
            {
                if (table.ColumnWidths is not null && col < table.ColumnWidths.Length)
                {
                    width = Math.Max(width, table.ColumnWidths[col]);
                }
                else if (col < table.Headers.Length)
                {
                    int maxLen = Math.Max(
                        table.Headers[col].Length,
                        table.Rows.Select(r => r[col]?.Length ?? 0).DefaultIfEmpty(0).Max());
                    width = Math.Max(width, Math.Min(45, maxLen + 4));
                }
            }

            columns.Append(new Column
            {
                Min = (uint)(col + 1),
                Max = (uint)(col + 1),
                Width = width,
                CustomWidth = true
            });
        }

        return columns;
    }

    private static Row CreateTextRow(uint rowIndex, string text, uint styleIndex)
    {
        var row = new Row { RowIndex = rowIndex };
        row.Append(new Cell
        {
            CellReference = $"A{rowIndex}",
            StyleIndex = styleIndex,
            DataType = CellValues.InlineString,
            InlineString = new InlineString(new Text(text ?? string.Empty))
        });
        return row;
    }

    private static Row CreateDataRow(uint rowIndex, string[] values, bool isHeader, bool isTotal)
    {
        var row = new Row { RowIndex = rowIndex };

        for (int i = 0; i < values.Length; i++)
        {
            string value = values[i] ?? string.Empty;
            string cellRef = $"{GetColumnName(i)}{rowIndex}";

            if (isHeader)
            {
                row.Append(new Cell
                {
                    CellReference = cellRef,
                    StyleIndex = StyleTableHeader,
                    DataType = CellValues.InlineString,
                    InlineString = new InlineString(new Text(value))
                });
                continue;
            }

            if (decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal numericValue))
            {
                row.Append(new Cell
                {
                    CellReference = cellRef,
                    StyleIndex = isTotal ? StyleTotalNumber : StyleTableNumber,
                    DataType = CellValues.Number,
                    CellValue = new CellValue(numericValue.ToString(CultureInfo.InvariantCulture))
                });
            }
            else
            {
                row.Append(new Cell
                {
                    CellReference = cellRef,
                    StyleIndex = isTotal ? StyleTotalText : StyleTableText,
                    DataType = CellValues.InlineString,
                    InlineString = new InlineString(new Text(value))
                });
            }
        }

        return row;
    }

    private static string GetColumnName(int zeroBasedIndex)
    {
        int dividend = zeroBasedIndex + 1;
        string columnName = string.Empty;

        while (dividend > 0)
        {
            int modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar('A' + modulo) + columnName;
            dividend = (dividend - modulo) / 26;
        }

        return columnName;
    }

    private static Stylesheet CreateStylesheet()
    {
        var fonts = new Fonts(
            new SFont(new FontSize { Val = 11 }, new FontName { Val = "Arial" }),
            new SFont(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Arial" }),
            new SFont(new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Arial" }))
        {
            Count = 3
        };

        var fills = new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }),
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
            new Fill(new PatternFill(
                new ForegroundColor { Rgb = "FFD9E1F2" },
                new BackgroundColor { Indexed = 64 })
            { PatternType = PatternValues.Solid }),
            new Fill(new PatternFill(
                new ForegroundColor { Rgb = "FFF2F2F2" },
                new BackgroundColor { Indexed = 64 })
            { PatternType = PatternValues.Solid }))
        {
            Count = 4
        };

        var borders = new Borders(
            new Border(
                new LeftBorder(),
                new RightBorder(),
                new TopBorder(),
                new BottomBorder(),
                new DiagonalBorder()),
            new Border(
                new LeftBorder(new SColor { Auto = true }) { Style = BorderStyleValues.Thin },
                new RightBorder(new SColor { Auto = true }) { Style = BorderStyleValues.Thin },
                new TopBorder(new SColor { Auto = true }) { Style = BorderStyleValues.Thin },
                new BottomBorder(new SColor { Auto = true }) { Style = BorderStyleValues.Thin },
                new DiagonalBorder()))
        {
            Count = 2
        };

        var cellStyleFormats = new CellStyleFormats(
            new CellFormat { FontId = 0, FillId = 0, BorderId = 0 })
        {
            Count = 1
        };

        var cellFormats = new CellFormats(
            // 0: Default
            new CellFormat { FontId = 0, FillId = 0, BorderId = 0, FormatId = 0 },
            // 1: Header
            new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center })
            { FontId = 2, FillId = 0, BorderId = 0, FormatId = 0, ApplyFont = true, ApplyAlignment = true },
            // 2: Paragraph
            new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center })
            { FontId = 0, FillId = 0, BorderId = 0, FormatId = 0, ApplyFont = true, ApplyAlignment = true },
            // 3: TableHeader
            new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true })
            { FontId = 1, FillId = 2, BorderId = 1, FormatId = 0, ApplyFont = true, ApplyFill = true, ApplyBorder = true, ApplyAlignment = true },
            // 4: TableText
            new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center, WrapText = true })
            { FontId = 0, FillId = 0, BorderId = 1, FormatId = 0, ApplyFont = true, ApplyBorder = true, ApplyAlignment = true },
            // 5: TableNumber
            new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Center })
            { FontId = 0, FillId = 0, BorderId = 1, FormatId = 0, ApplyFont = true, ApplyBorder = true, ApplyAlignment = true },
            // 6: TotalText
            new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Center })
            { FontId = 1, FillId = 3, BorderId = 1, FormatId = 0, ApplyFont = true, ApplyFill = true, ApplyBorder = true, ApplyAlignment = true },
            // 7: TotalNumber
            new CellFormat(new Alignment { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Center })
            { FontId = 1, FillId = 3, BorderId = 1, FormatId = 0, ApplyFont = true, ApplyFill = true, ApplyBorder = true, ApplyAlignment = true })
        {
            Count = 8
        };

        return new Stylesheet(fonts, fills, borders, cellStyleFormats, cellFormats);
    }

    private abstract record ExcelBlock;
    private sealed record TextBlock(string Text, bool IsHeader) : ExcelBlock;
    private sealed record TableBlock(string[] Headers, List<string[]> Rows, string[]? TotalRow, double[]? ColumnWidths) : ExcelBlock;
}
