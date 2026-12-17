using System.ComponentModel;
using ProjectHotel.Entities;
using ProjectHotel.Repositories;

namespace ProjectHotel.Forms;

/// <summary>
/// Форма создания и редактирования дополнительной платной услуги.
/// </summary>
public partial class FormExtraService : Form
{
    private readonly IExtraServiceRepository _repository;
    private int? _serviceId;

    /// <summary>
    /// Идентификатор редактируемой услуги; установка свойства загружает данные в поля формы.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Id
    {
        set
        {
            try
            {
                ExtraService service = _repository.ReadById(value)
                    ?? throw new InvalidDataException(nameof(ExtraService));
                textBoxName.Text = service.ServiceName;
                numericUpDownPrice.Value = service.Price;
                _serviceId = value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Инициализирует форму дополнительной услуги.
    /// </summary>
    /// <param name="repository">Репозиторий дополнительных услуг.</param>
    public FormExtraService(IExtraServiceRepository repository)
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
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                throw new InvalidOperationException("Имеются незаполненные поля");
            }

            ExtraService entity = ExtraService.CreateEntity(_serviceId ?? 0, textBoxName.Text, numericUpDownPrice.Value);
            if (_serviceId.HasValue)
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
