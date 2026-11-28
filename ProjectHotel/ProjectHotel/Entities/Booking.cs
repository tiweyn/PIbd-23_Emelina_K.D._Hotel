using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProjectHotel.Entities.Enums;

namespace ProjectHotel.Entities;

/// <summary>
/// Операция: бронирование и проживание гостя.
/// </summary>
[Table("bookings")]
public class Booking
{
    /// <summary>Уникальный идентификатор бронирования.</summary>
    [Key]
    [Column("booking_id")]
    public int BookingId { get; protected internal set; }

    /// <summary>Идентификатор гостя.</summary>
    [Required]
    [Column("guest_id")]
    public int GuestId { get; protected internal set; }

    /// <summary>Идентификатор номера гостиницы.</summary>
    [Required]
    [Column("room_id")]
    public int RoomId { get; protected internal set; }

    /// <summary>Дата и время заезда.</summary>
    [Column("check_in_date", TypeName = "timestamp without time zone")]
    public DateTime CheckInDate { get; protected internal set; }

    /// <summary>Дата и время выезда.</summary>
    [Column("check_out_date", TypeName = "timestamp without time zone")]
    public DateTime CheckOutDate { get; protected internal set; }

    /// <summary>Статус оплаты бронирования.</summary>
    [Column("payment_status")]
    public PaymentStatus PaymentStatus { get; protected internal set; }

    /// <summary>Общая стоимость проживания.</summary>
    [Column("total_cost", TypeName = "numeric(10,2)")]
    public decimal TotalCost { get; protected internal set; }

    /// <summary>Навигационное свойство: гость.</summary>
    [Browsable(false)]
    [ForeignKey(nameof(GuestId))]
    public Guest? Guest { get; protected internal set; }

    /// <summary>Навигационное свойство: гостиничный номер.</summary>
    [Browsable(false)]
    [ForeignKey(nameof(RoomId))]
    public HotelRoom? Room { get; protected internal set; }

    /// <summary>Навигационное свойство: заказы дополнительных услуг к бронированию.</summary>
    [Browsable(false)]
    public ICollection<ServiceOrder> ServiceOrders { get; protected internal set; } = [];

    /// <summary>Конструктор без параметров для EF Core.</summary>
    protected Booking() { }

    /// <summary>Создаёт экземпляр операции бронирования.</summary>
    /// <param name="bookingId">Идентификатор бронирования.</param>
    /// <param name="guestId">Идентификатор гостя.</param>
    /// <param name="roomId">Идентификатор номера.</param>
    /// <param name="checkInDate">Дата заезда.</param>
    /// <param name="checkOutDate">Дата выезда.</param>
    /// <param name="paymentStatus">Статус оплаты.</param>
    /// <param name="totalCost">Итоговая стоимость.</param>
    /// <returns>Новый экземпляр <see cref="Booking"/>.</returns>
    public static Booking CreateOperation(int bookingId, int guestId, int roomId, DateTime checkInDate, DateTime checkOutDate, PaymentStatus paymentStatus, decimal totalCost)
    {
        return new Booking
        {
            BookingId = bookingId,
            GuestId = guestId,
            RoomId = roomId,
            CheckInDate = checkInDate,
            CheckOutDate = checkOutDate,
            PaymentStatus = paymentStatus,
            TotalCost = totalCost
        };
    }
}
