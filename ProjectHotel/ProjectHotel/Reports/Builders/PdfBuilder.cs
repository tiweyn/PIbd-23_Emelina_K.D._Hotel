using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp;
using PdfSharp.Fonts;
using MigraColor = MigraDoc.DocumentObjectModel.Color;
using MigraColors = MigraDoc.DocumentObjectModel.Colors;
using MigraSection = MigraDoc.DocumentObjectModel.Section;

namespace ProjectHotel.Reports.Builders;

/// <summary>
/// Строитель PDF-документов с поддержкой кириллицы и круговых диаграмм (Pie Chart) на базе MigraDoc.
/// </summary>
public sealed class PdfBuilder
{
    private const string DefaultFontName = "Arial";

    private static readonly MigraColor[] ChartPalette =
    [
        MigraColors.SteelBlue,
        MigraColors.Coral,
        MigraColors.SeaGreen,
        MigraColors.Goldenrod,
        MigraColors.MediumPurple,
        MigraColors.CadetBlue,
        MigraColors.IndianRed,
        MigraColors.DarkKhaki
    ];

    private readonly Document _document;
    private readonly MigraSection _section;

    static PdfBuilder()
    {
        PdfSharpLicense.SetAgplLicense();
        GlobalFontSettings.UseWindowsFontsUnderWindows = true;
    }

    /// <summary>
    /// Инициализирует новый PDF-документ с настройкой шрифта и полей страницы.
    /// </summary>
    public PdfBuilder()
    {
        _document = new Document();

        Style normal = _document.Styles[StyleNames.Normal]!;
        normal.Font.Name = DefaultFontName;
        normal.Font.Size = 10.5;

        _section = _document.AddSection();
        _section.PageSetup.TopMargin = Unit.FromCentimeter(1.8);
        _section.PageSetup.BottomMargin = Unit.FromCentimeter(1.8);
        _section.PageSetup.LeftMargin = Unit.FromCentimeter(2.0);
        _section.PageSetup.RightMargin = Unit.FromCentimeter(1.8);
    }

    /// <summary>
    /// Добавляет заголовок документа или раздела, оформленный жирным шрифтом.
    /// </summary>
    /// <param name="text">Текст заголовка.</param>
    /// <returns>Текущий экземпляр строителя.</returns>
    public PdfBuilder AddHeader(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        Paragraph paragraph = _section.AddParagraph(text);
        paragraph.Format.Font.Name = DefaultFontName;
        paragraph.Format.Font.Size = 15;
        paragraph.Format.Font.Bold = true;
        paragraph.Format.SpaceBefore = Unit.FromPoint(6);
        paragraph.Format.SpaceAfter = Unit.FromPoint(8);

        return this;
    }

    /// <summary>
    /// Добавляет абзац обычного текста.
    /// </summary>
    /// <param name="text">Текст абзаца.</param>
    /// <returns>Текущий экземпляр строителя.</returns>
    public PdfBuilder AddParagraph(string text)
    {
        Paragraph paragraph = _section.AddParagraph(text ?? string.Empty);
        paragraph.Format.Font.Name = DefaultFontName;
        paragraph.Format.Font.Size = 10.5;
        paragraph.Format.SpaceAfter = Unit.FromPoint(6);

        return this;
    }

    /// <summary>
    /// Добавляет круговую диаграмму (Pie Chart) средствами MigraDoc.
    /// </summary>
    /// <param name="title">Заголовок над диаграммой.</param>
    /// <param name="slices">Набор сегментов (подпись, положительное числовое значение).</param>
    /// <returns>Текущий экземпляр строителя.</returns>
    public PdfBuilder AddPieChart(string title, IReadOnlyList<(string Label, double Value)> slices)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(slices);

        List<(string Label, double Value)> validSlices = slices
            .Where(s => s.Value > 0)
            .ToList();

        if (validSlices.Count == 0)
        {
            throw new ArgumentException("Для построения круговой диаграммы требуется хотя бы один ненулевой сегмент.", nameof(slices));
        }

        Paragraph titleParagraph = _section.AddParagraph(title);
        titleParagraph.Format.Font.Name = DefaultFontName;
        titleParagraph.Format.Font.Size = 12;
        titleParagraph.Format.Font.Bold = true;
        titleParagraph.Format.SpaceBefore = Unit.FromPoint(8);
        titleParagraph.Format.SpaceAfter = Unit.FromPoint(4);

        var chart = new Chart(ChartType.Pie2D)
        {
            Width = Unit.FromCentimeter(16.5),
            Height = Unit.FromCentimeter(9.5),
            Left = 0
        };
        chart.Format.Font.Name = DefaultFontName;
        chart.Format.Font.Size = 9;

        chart.DataLabel.Type = DataLabelType.Percent;
        chart.DataLabel.Position = DataLabelPosition.OutsideEnd;
        chart.DataLabel.Format = "0.0";

        XSeries xSeries = chart.XValues.AddXSeries();
        xSeries.Add(validSlices.Select(s => s.Label).ToArray());

        Series series = chart.SeriesCollection.AddSeries();
        series.HasDataLabel = true;
        series.DataLabel.Type = DataLabelType.Percent;
        series.DataLabel.Position = DataLabelPosition.OutsideEnd;
        series.DataLabel.Format = "0.0";

        for (int i = 0; i < validSlices.Count; i++)
        {
            MigraDoc.DocumentObjectModel.Shapes.Charts.Point point = series.Add(validSlices[i].Value);
            point.FillFormat.Color = ChartPalette[i % ChartPalette.Length];
        }

        Legend legend = chart.RightArea.AddLegend();
        legend.Format.Font.Name = DefaultFontName;
        legend.Format.Font.Size = 9;

        _section.Add(chart);
        return this;
    }

    /// <summary>
    /// Рендерит и сохраняет PDF-документ по указанному пути.
    /// </summary>
    /// <param name="filePath">Путь к выходному файлу .pdf.</param>
    public void Save(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var renderer = new PdfDocumentRenderer
        {
            Document = _document
        };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(filePath);
    }
}
