using System.ComponentModel;
using ProjectHotel.Entities;
using ProjectHotel.Entities.Enums;
using ProjectHotel.Repositories;

namespace ProjectHotel.Forms;

/// <summary>
/// Форма создания и редактирования категории номера.
/// </summary>
public partial class FormRoomCategory : Form
{
    private readonly IRoomCategoryRepository _repository;
    private int? _categoryId;

    /// <summary>
    /// Идентификатор редактируемой категории; установка свойства загружает данные в поля формы.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            try
            {
                RoomCategory category = _repository.ReadById(value)
                    ?? throw new InvalidDataException(nameof(RoomCategory));

                textBoxName.Text = category.CategoryName;
                numericUpDownCapacity.Value = category.Capacity;
                numericUpDownPrice.Value = category.PricePerNight;

                for (int i = 0; i < checkedListBoxAmenities.Items.Count; i++)
                {
                    var item = (RoomAmenities)checkedListBoxAmenities.Items[i];
                    checkedListBoxAmenities.SetItemChecked(i, (category.Amenities & item) != 0);
                }

                _categoryId = value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Инициализирует форму редактирования категории номера.
    /// </summary>
    /// <param name="repository">Репозиторий категорий номеров.</param>
    public FormRoomCategory(IRoomCategoryRepository repository)
    {
        InitializeComponent();
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));

        foreach (RoomAmenities elem in Enum.GetValues<RoomAmenities>())
        {
            if (elem != RoomAmenities.None)
            {
                checkedListBoxAmenities.Items.Add(elem);
            }
        }
    }

    /// <inheritdoc />
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        (_repository as IDisposable)?.Dispose();
        base.OnFormClosed(e);
    }

    private void ButtonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text) || checkedListBoxAmenities.CheckedItems.Count == 0)
            {
                throw new InvalidOperationException("Имеются незаполненные поля");
            }

            RoomAmenities amenities = RoomAmenities.None;
            foreach (object item in checkedListBoxAmenities.CheckedItems)
            {
                amenities |= (RoomAmenities)item;
            }

            RoomCategory entity = RoomCategory.CreateEntity(
                _categoryId ?? 0,
                textBoxName.Text,
                (int)numericUpDownCapacity.Value,
                numericUpDownPrice.Value,
                amenities);

            if (_categoryId.HasValue)
            {
                _repository.Update(entity);
            }
            else
            {
                _repository.Create(entity);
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
