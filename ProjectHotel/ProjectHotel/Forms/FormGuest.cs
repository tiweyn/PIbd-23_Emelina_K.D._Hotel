using System.ComponentModel;
using ProjectHotel.Entities;
using ProjectHotel.Repositories;

namespace ProjectHotel.Forms;

/// <summary>
/// Форма создания и редактирования карточки гостя.
/// </summary>
public partial class FormGuest : Form
{
    private readonly IGuestRepository _repository;
    private int? _guestId;

    /// <summary>
    /// Идентификатор редактируемого гостя; установка свойства загружает данные в поля формы.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            try
            {
                Guest guest = _repository.ReadById(value)
                    ?? throw new InvalidDataException(nameof(Guest));
                textBoxFullName.Text = guest.FullName;
                textBoxPhone.Text = guest.Phone;
                textBoxPassport.Text = guest.PassportNumber;
                _guestId = value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Инициализирует форму редактирования гостя.
    /// </summary>
    /// <param name="repository">Репозиторий гостей.</param>
    public FormGuest(IGuestRepository repository)
    {
        InitializeComponent();
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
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
            if (string.IsNullOrWhiteSpace(textBoxFullName.Text) ||
                string.IsNullOrWhiteSpace(textBoxPhone.Text) ||
                string.IsNullOrWhiteSpace(textBoxPassport.Text))
            {
                throw new InvalidOperationException("Имеются незаполненные поля");
            }

            Guest entity = Guest.CreateEntity(_guestId ?? 0, textBoxFullName.Text, textBoxPhone.Text, textBoxPassport.Text);
            if (_guestId.HasValue)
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
