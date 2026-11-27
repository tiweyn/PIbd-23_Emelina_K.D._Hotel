using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectHotel.Entities;

/// <summary>
/// Операция: заказ дополнительных услуг к проживанию.
/// </summary>
[Table("service_orders")]
public class ServiceOrder
{
    [Key]
    [Column("order_id")]
    public int OrderId { get; protected internal set; }

    [Required]
    [Column("booking_id")]
    public int BookingId { get; protected internal set; }

    [Column("order_date", TypeName = "timestamp without time zone")]
    public DateTime OrderDate { get; protected internal set; }

    [Browsable(false)]
    [ForeignKey(nameof(BookingId))]
    public Booking? Booking { get; protected internal set; }

    [Browsable(false)]
    public ICollection<ServiceOrderItem> Items { get; protected internal set; } = [];

    protected ServiceOrder() { }

    public static ServiceOrder CreateOperation(int orderId, int bookingId, IEnumerable<ServiceOrderItem> items)
    {
        return new ServiceOrder
        {
            OrderId = orderId,
            BookingId = bookingId,
            OrderDate = DateTime.Now,
            Items = items?.ToList() ?? []
        };
    }
}
