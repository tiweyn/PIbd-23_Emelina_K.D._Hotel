using System.ComponentModel;
using ProjectHotel.Entities;
using ProjectHotel.Repositories;

namespace ProjectHotel.Forms;

/// <summary>
/// Форма создания и редактирования гостиничного номера.
/// </summary>
public partial class FormHotelRoom : Form
{
    private readonly IHotelRoomRepository _roomRepository;
    private int? _roomId;

    /// <summary>
    /// Идентификатор редактируемого номера; установка свойства загружает данные в поля формы.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            try
            {
                HotelRoom room = _roomRepository.ReadById(value)
                    ?? throw new InvalidDataException(nameof(HotelRoom));
                textBoxNumber.Text = room.RoomNumber;
                numericUpDownFloor.Value = room.Floor;
                comboBoxCategory.SelectedValue = room.CategoryId;
                _roomId = value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Инициализирует форму редактирования гостиничного номера.
    /// </summary>
    /// <param name="roomRepository">Репозиторий номеров.</param>
    /// <param name="categoryRepository">Репозиторий категорий номеров для выпадающего списка.</param>
    public FormHotelRoom(IHotelRoomRepository roomRepository, IRoomCategoryRepository categoryRepository)
    {
        InitializeComponent();
        _roomRepository = roomRepository ?? throw new ArgumentNullException(nameof(roomRepository));
        ArgumentNullException.ThrowIfNull(categoryRepository);

        using (categoryRepository as IDisposable)
        {
            comboBoxCategory.DataSource = categoryRepository.ReadAll();
            comboBoxCategory.DisplayMember = "CategoryName";
            comboBoxCategory.ValueMember = "CategoryId";
        }
    }

    /// <inheritdoc />
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        (_roomRepository as IDisposable)?.Dispose();
        base.OnFormClosed(e);
    }

    private void ButtonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxNumber.Text) || comboBoxCategory.SelectedIndex < 0)
            {
                throw new InvalidOperationException("Имеются незаполненные поля");
            }

            HotelRoom entity = HotelRoom.CreateEntity(
                _roomId ?? 0,
                (int)comboBoxCategory.SelectedValue!,
                textBoxNumber.Text,
                (int)numericUpDownFloor.Value);

            if (_roomId.HasValue)
            {
                _roomRepository.Update(entity);
            }
            else
            {
                _roomRepository.Create(entity);
            }

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object? sender, EventArgs e) => Close();
}
