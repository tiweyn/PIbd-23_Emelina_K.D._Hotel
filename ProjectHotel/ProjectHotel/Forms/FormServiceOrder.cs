using ProjectHotel.Entities;
using ProjectHotel.Repositories;

namespace ProjectHotel.Forms;

/// <summary>
/// Форма оформления заказа дополнительных услуг.
/// </summary>
public partial class FormServiceOrder : Form
{
    private readonly IServiceOrderRepository _orderRepository;

    /// <summary>
    /// Инициализирует форму оформления заказа дополнительных услуг.
    /// </summary>
    /// <param name="orderRepository">Репозиторий заказов услуг.</param>
    /// <param name="bookingRepository">Репозиторий бронирований для выпадающего списка.</param>
    /// <param name="serviceRepository">Репозиторий дополнительных услуг для таблицы позиций.</param>
    public FormServiceOrder(
        IServiceOrderRepository orderRepository,
        IBookingRepository bookingRepository,
        IExtraServiceRepository serviceRepository)
    {
        InitializeComponent();
        _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        ArgumentNullException.ThrowIfNull(bookingRepository);
        ArgumentNullException.ThrowIfNull(serviceRepository);

        using (bookingRepository as IDisposable)
        {
            comboBoxBooking.DataSource = bookingRepository.ReadAll();
            comboBoxBooking.DisplayMember = "BookingId";
            comboBoxBooking.ValueMember = "BookingId";
        }

        using (serviceRepository as IDisposable)
        {
            ColumnService.DataSource = serviceRepository.ReadAll();
            ColumnService.DisplayMember = "ServiceName";
            ColumnService.ValueMember = "ServiceId";
        }
    }

    /// <inheritdoc />
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        (_orderRepository as IDisposable)?.Dispose();
        base.OnFormClosed(e);
    }

    private void ButtonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            if (comboBoxBooking.SelectedIndex < 0 || dataGridViewServices.RowCount < 1)
            {
                throw new InvalidOperationException("Имеются незаполненные поля");
            }

            List<ServiceOrderItem> items = CreateListItemsFromDataGrid();
            if (items.Count == 0)
            {
                throw new InvalidOperationException("Имеются незаполненные поля");
            }

            _orderRepository.Create(ServiceOrder.CreateOperation(0, (int)comboBoxBooking.SelectedValue!, items));
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private List<ServiceOrderItem> CreateListItemsFromDataGrid()
    {
        var list = new List<ServiceOrderItem>();
        foreach (DataGridViewRow row in dataGridViewServices.Rows)
        {
            if (row.IsNewRow)
            {
                continue;
            }

            object? serviceCellValue = row.Cells["ColumnService"].Value;
            object? countCellValue = row.Cells["ColumnCount"].Value;

            if (serviceCellValue is null && string.IsNullOrWhiteSpace(countCellValue?.ToString()))
            {
                continue;
            }

            if (serviceCellValue is null || !int.TryParse(serviceCellValue.ToString(), out int serviceId) || serviceId <= 0)
            {
                throw new InvalidOperationException("Выберите услугу в каждой заполненной строке заказа.");
            }

            if (!int.TryParse(countCellValue?.ToString()?.Trim(), out int count) || count <= 0)
            {
                throw new InvalidOperationException("Количество услуги должно быть целым положительным числом.");
            }

            list.Add(ServiceOrderItem.CreateElement(0, serviceId, count));
        }

        return list;
    }

    private void ButtonCancel_Click(object? sender, EventArgs e) => Close();
}
