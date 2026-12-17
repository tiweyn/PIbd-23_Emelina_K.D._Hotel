using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectHotel.Entities;

/// <summary>
/// Справочник: конкретный номер в гостинице.
/// </summary>
[Table("hotel_rooms")]
public class HotelRoom
{
    /// <summary>Уникальный идентификатор номера.</summary>
    [Key]
    [Column("room_id")]
    public int RoomId { get; protected internal set; }

    /// <summary>Идентификатор категории номера.</summary>
    [Required]
    [Column("category_id")]
    public int CategoryId { get; protected internal set; }

    /// <summary>Номер комнаты.</summary>
    [Required]
    [MaxLength(20)]
    [Column("room_number")]
    public string RoomNumber { get; protected internal set; } = string.Empty;

    /// <summary>Этаж расположения номера.</summary>
    [Column("floor")]
    public int Floor { get; protected internal set; }

    /// <summary>Навигационное свойство: категория номера.</summary>
    [Browsable(false)]
    [ForeignKey(nameof(CategoryId))]
    public RoomCategory? Category { get; protected internal set; }

    /// <summary>Навигационное свойство: бронирования этого номера.</summary>
    [Browsable(false)]
    public ICollection<Booking> Bookings { get; protected internal set; } = [];

    /// <summary>Конструктор без параметров для EF Core.</summary>
    protected HotelRoom() { }

    /// <summary>Создаёт экземпляр гостиничного номера.</summary>
    /// <param name="roomId">Идентификатор номера.</param>
    /// <param name="categoryId">Идентификатор категории.</param>
    /// <param name="roomNumber">Номер комнаты.</param>
    /// <param name="floor">Этаж.</param>
    /// <returns>Новый экземпляр <see cref="HotelRoom"/>.</returns>
    public static HotelRoom CreateEntity(int roomId, int categoryId, string roomNumber, int floor)
    {
        return new HotelRoom
        {
            RoomId = roomId,
            CategoryId = categoryId,
            RoomNumber = roomNumber?.Trim() ?? string.Empty,
            Floor = floor
        };
    }
}
