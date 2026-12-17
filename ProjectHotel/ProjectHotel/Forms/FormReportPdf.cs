using ProjectHotel.Reports;

namespace ProjectHotel.Forms;

/// <summary>
/// Форма настройки параметров и формирования PDF-отчёта с круговой диаграммой (.pdf).
/// </summary>
public partial class FormReportPdf : Form
{
    private readonly IPdfChartReport _report;

    /// <summary>
    /// Инициализирует форму формирования PDF-отчёта с диаграммой.
    /// </summary>
    /// <param name="report">Сервис генерации PDF-отчёта.</param>
    public FormReportPdf(IPdfChartReport report)
    {
        InitializeComponent();
        _report = report ?? throw new ArgumentNullException(nameof(report));

        dateTimePickerDate.Value = DateTime.Today;
        comboBoxMetric.Items.AddRange(
        [
            new MetricOption("Доход от бронирований (₽)", PdfChartMetric.Revenue),
            new MetricOption("Количество бронирований (шт.)", PdfChartMetric.BookingCount)
        ]);
        comboBoxMetric.SelectedIndex = 0;
    }

    /// <inheritdoc />
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _report.Dispose();
        base.OnFormClosed(e);
    }

    private void ButtonGenerate_Click(object? sender, EventArgs e)
    {
        try
        {
            DateTime reportDate = dateTimePickerDate.Value.Date;
            PdfChartMetric metric = (comboBoxMetric.SelectedItem as MetricOption)?.Metric ?? PdfChartMetric.Revenue;

            using var saveDialog = new SaveFileDialog
            {
                Filter = "Документ PDF (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                FileName = $"Диаграмма_бронирований_{reportDate:yyyyMMdd}.pdf"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            _report.Generate(saveDialog.FileName, reportDate, metric);

            MessageBox.Show(
                $"Отчёт успешно сохранён:\n{saveDialog.FileName}",
                "Отчёт сформирован",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка формирования отчёта", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object? sender, EventArgs e) => Close();

    private sealed record MetricOption(string Title, PdfChartMetric Metric)
    {
        public override string ToString() => Title;
    }
}
