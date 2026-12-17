using ProjectHotel.Repositories;
using Unity;

namespace ProjectHotel.Forms;

/// <summary>
/// Форма просмотра и добавления бронирований.
/// </summary>
public partial class FormBookings : Form
{
    private readonly IUnityContainer _container;
    private readonly IBookingRepository _repository;

    /// <summary>
    /// Инициализирует форму списка бронирований.
    /// </summary>
    /// <param name="container">IoC-контейнер для открытия формы создания бронирования.</param>
    /// <param name="repository">Репозиторий бронирований.</param>
    public FormBookings(IUnityContainer container, IBookingRepository repository)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <inheritdoc />
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        (_repository as IDisposable)?.Dispose();
        base.OnFormClosed(e);
    }

    private void FormBookings_Load(object? sender, EventArgs e) => LoadList();

    private void ButtonAdd_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = _container.Resolve<FormBooking>();
            form.ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadList()
    {
        try
        {
            dataGridViewData.DataSource = _repository.ReadAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
