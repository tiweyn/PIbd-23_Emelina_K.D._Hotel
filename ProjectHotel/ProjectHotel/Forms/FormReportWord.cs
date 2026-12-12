using ProjectHotel.Reports;

namespace ProjectHotel.Forms;

/// <summary>
/// Форма настройки и выгрузки справочников гостиницы в документ Word (.docx).
/// </summary>
public partial class FormReportWord : Form
{
    private readonly IWordDirectoriesReport _report;

    /// <summary>
    /// Инициализирует форму отчёта по справочникам в Word.
    /// </summary>
    /// <param name="report">Сервис генерации Word-отчёта.</param>
    public FormReportWord(IWordDirectoriesReport report)
    {
        InitializeComponent();
        _report = report ?? throw new ArgumentNullException(nameof(report));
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
            var selection = new WordReportSelection(
                checkBoxRoomCategories.Checked,
                checkBoxHotelRooms.Checked,
                checkBoxGuests.Checked,
                checkBoxExtraServices.Checked);

            if (!selection.HasAnySelected)
            {
                MessageBox.Show(
                    "Выберите хотя бы один справочник для выгрузки.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Filter = "Документ Word (*.docx)|*.docx",
                DefaultExt = "docx",
                FileName = $"Справочники_гостиницы_{DateTime.Now:yyyyMMdd_HHmm}.docx"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            _report.Generate(saveDialog.FileName, selection);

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
}
