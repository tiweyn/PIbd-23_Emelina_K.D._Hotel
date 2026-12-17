using ProjectHotel.Repositories;
using Unity;

namespace ProjectHotel.Forms;

/// <summary>
/// Форма справочника гостиничных номеров.
/// </summary>
public partial class FormHotelRooms : Form
{
    private readonly IUnityContainer _container;
    private readonly IHotelRoomRepository _repository;

    /// <summary>
    /// Инициализирует форму списка гостиничных номеров.
    /// </summary>
    /// <param name="container">IoC-контейнер для открытия формы редактирования.</param>
    /// <param name="repository">Репозиторий номеров.</param>
    public FormHotelRooms(IUnityContainer container, IHotelRoomRepository repository)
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

    private void FormHotelRooms_Load(object? sender, EventArgs e) => LoadList();

    private void ButtonAdd_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = _container.Resolve<FormHotelRoom>();
            form.ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonUpd_Click(object? sender, EventArgs e)
    {
        if (!TryGetIdentifierFromSelectedRow(out int id))
        {
            return;
        }

        try
        {
            using var form = _container.Resolve<FormHotelRoom>();
            form.Id = id;
            form.ShowDialog();
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при изменении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonDel_Click(object? sender, EventArgs e)
    {
        if (!TryGetIdentifierFromSelectedRow(out int id))
        {
            return;
        }
        if (MessageBox.Show("Удалить номер?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _repository.Delete(id);
            LoadList();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при удалении", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

    private bool TryGetIdentifierFromSelectedRow(out int id)
    {
        id = 0;
        if (dataGridViewData.SelectedRows.Count < 1)
        {
            MessageBox.Show("Нет выбранной записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        return int.TryParse(dataGridViewData.SelectedRows[0].Cells["RoomId"].Value?.ToString(), out id);
    }
}
