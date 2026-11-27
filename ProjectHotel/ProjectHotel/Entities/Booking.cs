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
    [Key]
    [Column("booking_id")]
    public int BookingId { get; protected internal set; }

    [Required]
    [Column("guest_id")]
    public int GuestId { get; protected internal set; }

    [Required]
    [Column("room_id")]
    public int RoomId { get; protected internal set; }

    [Column("check_in_date", TypeName = "timestamp without time zone")]
    public DateTime CheckInDate { get; protected internal set; }

    [Column("check_out_date", TypeName = "timestamp without time zone")]
    public DateTime CheckOutDate { get; protected internal set; }

    [Column("payment_status")]
    public PaymentStatus PaymentStatus { get; protected internal set; }

    [Column("total_cost", TypeName = "numeric(10,2)")]
    public decimal TotalCost { get; protected internal set; }

    [Browsable(false)]
    [ForeignKey(nameof(GuestId))]
    public Guest? Guest { get; protected internal set; }

    [Browsable(false)]
    [ForeignKey(nameof(RoomId))]
    public HotelRoom? Room { get; protected internal set; }

    [Browsable(false)]
    public ICollection<ServiceOrder> ServiceOrders { get; protected internal set; } = [];

    protected Booking() { }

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
