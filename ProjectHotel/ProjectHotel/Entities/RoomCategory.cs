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
    /// <summary>Уникальный идентификатор категории.</summary>
    [Key]
    [Column("category_id")]
    public int CategoryId { get; protected internal set; }

    /// <summary>Название категории номера.</summary>
    [Required]
    [MaxLength(100)]
    [Column("category_name")]
    public string CategoryName { get; protected internal set; } = string.Empty;

    /// <summary>Вместимость номера (количество мест).</summary>
    [Column("capacity")]
    public int Capacity { get; protected internal set; }

    /// <summary>Стоимость проживания за сутки.</summary>
    [Column("price_per_night", TypeName = "numeric(10,2)")]
    public decimal PricePerNight { get; protected internal set; }

    /// <summary>Набор удобств категории номера.</summary>
    [Column("amenities")]
    public RoomAmenities Amenities { get; protected internal set; }

    /// <summary>Навигационное свойство: номера данной категории.</summary>
    [Browsable(false)]
    public ICollection<HotelRoom> HotelRooms { get; protected internal set; } = [];

    /// <summary>Конструктор без параметров для EF Core.</summary>
    protected RoomCategory() { }

    /// <summary>Создаёт экземпляр категории номера.</summary>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <param name="categoryName">Название категории.</param>
    /// <param name="capacity">Вместимость.</param>
    /// <param name="pricePerNight">Стоимость за сутки.</param>
    /// <param name="amenities">Удобства.</param>
    /// <returns>Новый экземпляр <see cref="RoomCategory"/>.</returns>
    public static RoomCategory CreateEntity(int categoryId, string categoryName, int capacity, decimal pricePerNight, RoomAmenities amenities)
    {
        return new RoomCategory
        {
            CategoryId = categoryId,
            CategoryName = categoryName?.Trim() ?? string.Empty,
            Capacity = capacity,
            PricePerNight = pricePerNight,
            Amenities = amenities
        };
    }
}
