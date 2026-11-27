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
    [Key]
    [Column("service_id")]
    public int ServiceId { get; protected internal set; }

    [Required]
    [MaxLength(150)]
    [Column("service_name")]
    public string ServiceName { get; protected internal set; } = string.Empty;

    [Column("price", TypeName = "numeric(10,2)")]
    public decimal Price { get; protected internal set; }

    [Browsable(false)]
    public ICollection<ServiceOrderItem> ServiceOrderItems { get; protected internal set; } = [];

    protected ExtraService() { }

    public static ExtraService CreateEntity(int serviceId, string serviceName, decimal price)
    {
        return new ExtraService
        {
            ServiceId = serviceId,
            ServiceName = serviceName ?? string.Empty,
            Price = price
        };
    }
}
