using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectHotel.Entities;

/// <summary>
/// Класс-связка: одна позиция услуги внутри заказа.
/// </summary>
[Table("service_order_items")]
public class ServiceOrderItem
{
    /// <summary>Идентификатор заказа услуг.</summary>
    [Column("order_id")]
    public int OrderId { get; protected internal set; }

    /// <summary>Идентификатор дополнительной услуги.</summary>
    [Column("service_id")]
    public int ServiceId { get; protected internal set; }

    /// <summary>Количество заказанных единиц услуги.</summary>
    [Column("count")]
    public int Count { get; protected internal set; }

    /// <summary>Навигационное свойство: заказ услуг.</summary>
    [Browsable(false)]
    [ForeignKey(nameof(OrderId))]
    public ServiceOrder? Order { get; protected internal set; }

    /// <summary>Навигационное свойство: дополнительная услуга.</summary>
    [Browsable(false)]
    [ForeignKey(nameof(ServiceId))]
    public ExtraService? Service { get; protected internal set; }

    /// <summary>Конструктор без параметров для EF Core.</summary>
    protected ServiceOrderItem() { }

    /// <summary>Создаёт экземпляр позиции заказа услуги.</summary>
    /// <param name="orderId">Идентификатор заказа.</param>
    /// <param name="serviceId">Идентификатор услуги.</param>
    /// <param name="count">Количество.</param>
    /// <returns>Новый экземпляр <see cref="ServiceOrderItem"/>.</returns>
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
