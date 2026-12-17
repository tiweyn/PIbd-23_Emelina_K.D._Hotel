using ProjectHotel.Entities;
using ProjectHotel.Entities.Enums;
using ProjectHotel.Repositories;

namespace ProjectHotel.Forms;

/// <summary>
/// Форма создания бронирования номера гостем.
/// </summary>
public partial class FormBooking : Form
{
    private readonly IBookingRepository _bookingRepository;

    /// <summary>
    /// Инициализирует форму создания бронирования.
    /// </summary>
    /// <param name="bookingRepository">Репозиторий бронирований.</param>
    /// <param name="guestRepository">Репозиторий гостей для выпадающего списка.</param>
    /// <param name="roomRepository">Репозиторий номеров для выпадающего списка.</param>
    public FormBooking(
        IBookingRepository bookingRepository,
        IGuestRepository guestRepository,
        IHotelRoomRepository roomRepository)
    {
        InitializeComponent();
        _bookingRepository = bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
        ArgumentNullException.ThrowIfNull(guestRepository);
        ArgumentNullException.ThrowIfNull(roomRepository);

        using (guestRepository as IDisposable)
        {
            comboBoxGuest.DataSource = guestRepository.ReadAll();
            comboBoxGuest.DisplayMember = "FullName";
            comboBoxGuest.ValueMember = "GuestId";
        }

        using (roomRepository as IDisposable)
        {
            comboBoxRoom.DataSource = roomRepository.ReadAll();
            comboBoxRoom.DisplayMember = "RoomNumber";
            comboBoxRoom.ValueMember = "RoomId";
        }

        comboBoxPaymentStatus.DataSource = Enum.GetValues<PaymentStatus>();
    }

    /// <inheritdoc />
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        (_bookingRepository as IDisposable)?.Dispose();
        base.OnFormClosed(e);
    }

    private void ButtonSave_Click(object? sender, EventArgs e)
    {
        try
        {
            if (comboBoxGuest.SelectedIndex < 0 || comboBoxRoom.SelectedIndex < 0 || comboBoxPaymentStatus.SelectedIndex < 1)
            {
                throw new InvalidOperationException("Имеются незаполненные поля");
            }
            if (dateTimePickerCheckOut.Value <= dateTimePickerCheckIn.Value)
            {
                throw new InvalidOperationException("Дата выезда должна быть позже даты заезда");
            }

            _bookingRepository.Create(Booking.CreateOperation(
                0,
                (int)comboBoxGuest.SelectedValue!,
                (int)comboBoxRoom.SelectedValue!,
                dateTimePickerCheckIn.Value,
                dateTimePickerCheckOut.Value,
                (PaymentStatus)comboBoxPaymentStatus.SelectedItem!,
                numericUpDownTotalCost.Value));

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ButtonCancel_Click(object? sender, EventArgs e) => Close();
}
