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
    /// <summary>Уникальный идентификатор заказа услуг.</summary>
    [Key]
    [Column("order_id")]
    public int OrderId { get; protected internal set; }

    /// <summary>Идентификатор связанного бронирования.</summary>
    [Required]
    [Column("booking_id")]
    public int BookingId { get; protected internal set; }

    /// <summary>Дата и время оформления заказа.</summary>
    [Column("order_date", TypeName = "timestamp without time zone")]
    public DateTime OrderDate { get; protected internal set; }

    /// <summary>Навигационное свойство: бронирование.</summary>
    [Browsable(false)]
    [ForeignKey(nameof(BookingId))]
    public Booking? Booking { get; protected internal set; }

    /// <summary>Навигационное свойство: позиции заказанных услуг.</summary>
    [Browsable(false)]
    public ICollection<ServiceOrderItem> Items { get; protected internal set; } = [];

    /// <summary>Конструктор без параметров для EF Core.</summary>
    protected ServiceOrder() { }

    /// <summary>Создаёт экземпляр заказа дополнительных услуг.</summary>
    /// <param name="orderId">Идентификатор заказа.</param>
    /// <param name="bookingId">Идентификатор бронирования.</param>
    /// <param name="items">Позиции заказа.</param>
    /// <returns>Новый экземпляр <see cref="ServiceOrder"/>.</returns>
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
