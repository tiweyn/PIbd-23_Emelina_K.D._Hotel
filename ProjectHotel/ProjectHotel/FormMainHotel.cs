using ProjectHotel.Forms;
using Unity;

namespace ProjectHotel;

/// <summary>
/// Главная форма приложения учёта в гостинице.
/// </summary>
public partial class FormMainHotel : Form
{
    private readonly IUnityContainer _container;

    /// <summary>
    /// Инициализирует главную форму приложения.
    /// </summary>
    /// <param name="container">IoC-контейнер для создания дочерних форм.</param>
    public FormMainHotel(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
    }

    private void CategoriesToolStripMenuItem_Click(object? sender, EventArgs e) => OpenDialog<FormRoomCategories>();

    private void RoomsToolStripMenuItem_Click(object? sender, EventArgs e) => OpenDialog<FormHotelRooms>();

    private void GuestsToolStripMenuItem_Click(object? sender, EventArgs e) => OpenDialog<FormGuests>();

    private void ExtraServicesToolStripMenuItem_Click(object? sender, EventArgs e) => OpenDialog<FormExtraServices>();

    private void BookingsToolStripMenuItem_Click(object? sender, EventArgs e) => OpenDialog<FormBookings>();

    private void ServiceOrdersToolStripMenuItem_Click(object? sender, EventArgs e) => OpenDialog<FormServiceOrders>();

    private void ReportWordToolStripMenuItem_Click(object? sender, EventArgs e) => OpenDialog<FormReportWord>();

    private void ReportExcelToolStripMenuItem_Click(object? sender, EventArgs e) => OpenDialog<FormReportExcel>();

    private void ReportPdfToolStripMenuItem_Click(object? sender, EventArgs e) => OpenDialog<FormReportPdf>();

    private void OpenDialog<TForm>() where TForm : Form
    {
        try
        {
            using TForm form = _container.Resolve<TForm>();
            form.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
