using ProjectHotel.Reports;
using ProjectHotel.Repositories;

namespace ProjectHotel.Forms;

/// <summary>
/// Форма настройки категории номеров, периода и формирования Excel-отчёта по операциям (.xlsx).
/// </summary>
public partial class FormReportExcel : Form
{
    private readonly IExcelOperationsReport _report;

    /// <summary>
    /// Инициализирует форму формирования Excel-отчёта.
    /// </summary>
    /// <param name="report">Сервис генерации Excel-отчёта.</param>
    /// <param name="categoryRepository">Репозиторий категорий номеров для выпадающего списка.</param>
    public FormReportExcel(IExcelOperationsReport report, IRoomCategoryRepository categoryRepository)
    {
        InitializeComponent();
        _report = report ?? throw new ArgumentNullException(nameof(report));
        ArgumentNullException.ThrowIfNull(categoryRepository);

        using (categoryRepository as IDisposable)
        {
            comboBoxCategory.DataSource = categoryRepository.ReadAll().ToList();
            comboBoxCategory.DisplayMember = "CategoryName";
            comboBoxCategory.ValueMember = "CategoryId";
        }

        dateTimePickerFrom.Value = DateTime.Today.AddMonths(-1);
        dateTimePickerTo.Value = DateTime.Today;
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
            if (comboBoxCategory.SelectedValue is not int categoryId || categoryId <= 0)
            {
                MessageBox.Show(
                    "Выберите категорию номера для формирования отчёта.",
                    "Категория не выбрана",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DateTime fromDate = dateTimePickerFrom.Value.Date;
            DateTime toDate = dateTimePickerTo.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show(
                    "Дата начала периода не может быть позже даты окончания.",
                    "Ошибка периода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string categoryName = string.Join("_", comboBoxCategory.Text.Split(Path.GetInvalidFileNameChars()));

            using var saveDialog = new SaveFileDialog
            {
                Filter = "Таблица Excel (*.xlsx)|*.xlsx",
                DefaultExt = "xlsx",
                FileName = $"Операции_{categoryName}_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.xlsx"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            _report.Generate(saveDialog.FileName, fromDate, toDate, categoryId);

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
