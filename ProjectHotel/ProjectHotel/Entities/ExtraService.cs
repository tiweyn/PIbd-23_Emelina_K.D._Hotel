using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectHotel.Entities;

/// <summary>
/// Справочник: дополнительная платная услуга.
/// </summary>
[Table("extra_services")]
public class ExtraService
{
    /// <summary>Уникальный идентификатор услуги.</summary>
    [Key]
    [Column("service_id")]
    public int ServiceId { get; protected internal set; }

    /// <summary>Название дополнительной услуги.</summary>
    [Required]
    [MaxLength(150)]
    [Column("service_name")]
    public string ServiceName { get; protected internal set; } = string.Empty;

    /// <summary>Стоимость услуги.</summary>
    [Column("price", TypeName = "numeric(10,2)")]
    public decimal Price { get; protected internal set; }

    /// <summary>Навигационное свойство: позиции заказов с данной услугой.</summary>
    [Browsable(false)]
    public ICollection<ServiceOrderItem> ServiceOrderItems { get; protected internal set; } = [];

    /// <summary>Конструктор без параметров для EF Core.</summary>
    protected ExtraService() { }

    /// <summary>Создаёт экземпляр дополнительной услуги.</summary>
    /// <param name="serviceId">Идентификатор услуги.</param>
    /// <param name="serviceName">Название услуги.</param>
    /// <param name="price">Стоимость.</param>
    /// <returns>Новый экземпляр <see cref="ExtraService"/>.</returns>
    public static ExtraService CreateEntity(int serviceId, string serviceName, decimal price)
    {
        return new ExtraService
        {
            ServiceId = serviceId,
            ServiceName = serviceName?.Trim() ?? string.Empty,
            Price = price
        };
    }
}
