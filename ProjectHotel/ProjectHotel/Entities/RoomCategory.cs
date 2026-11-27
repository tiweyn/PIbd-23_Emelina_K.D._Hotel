using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProjectHotel.Entities.Enums;

namespace ProjectHotel.Entities;

/// <summary>
/// Справочник: категория номера (эконом, стандарт, люкс).
/// </summary>
[Table("room_categories")]
public class RoomCategory
{
    [Key]
    [Column("category_id")]
    public int CategoryId { get; protected internal set; }

    [Required]
    [MaxLength(100)]
    [Column("category_name")]
    public string CategoryName { get; protected internal set; } = string.Empty;

    [Column("capacity")]
    public int Capacity { get; protected internal set; }

    [Column("price_per_night", TypeName = "numeric(10,2)")]
    public decimal PricePerNight { get; protected internal set; }

    [Column("amenities")]
    public RoomAmenities Amenities { get; protected internal set; }

    [Browsable(false)]
    public ICollection<HotelRoom> HotelRooms { get; protected internal set; } = [];

    protected RoomCategory() { }

    public static RoomCategory CreateEntity(int categoryId, string categoryName, int capacity, decimal pricePerNight, RoomAmenities amenities)
    {
        return new RoomCategory
        {
            CategoryId = categoryId,
            CategoryName = categoryName ?? string.Empty,
            Capacity = capacity,
            PricePerNight = pricePerNight,
            Amenities = amenities
        };
    }
}
