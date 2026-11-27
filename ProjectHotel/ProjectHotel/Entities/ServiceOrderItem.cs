using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectHotel.Entities;

/// <summary>
/// Класс-связка: одна позиция услуги внутри заказа.
/// </summary>
[Table("service_order_items")]
public class ServiceOrderItem
{
    [Column("order_id")]
    public int OrderId { get; protected internal set; }

    [Column("service_id")]
    public int ServiceId { get; protected internal set; }

    [Column("count")]
    public int Count { get; protected internal set; }

    [Browsable(false)]
    [ForeignKey(nameof(OrderId))]
    public ServiceOrder? Order { get; protected internal set; }

    [Browsable(false)]
    [ForeignKey(nameof(ServiceId))]
    public ExtraService? Service { get; protected internal set; }

    protected ServiceOrderItem() { }

    public static ServiceOrderItem CreateElement(int orderId, int serviceId, int count)
    {
        return new ServiceOrderItem
        {
            OrderId = orderId,
            ServiceId = serviceId,
            Count = count
        };
    }
}
