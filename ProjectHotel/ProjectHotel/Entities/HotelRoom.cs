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
    [Key]
    [Column("room_id")]
    public int RoomId { get; protected internal set; }

    [Required]
    [Column("category_id")]
    public int CategoryId { get; protected internal set; }

    [Required]
    [MaxLength(20)]
    [Column("room_number")]
    public string RoomNumber { get; protected internal set; } = string.Empty;

    [Column("floor")]
    public int Floor { get; protected internal set; }

    [Browsable(false)]
    [ForeignKey(nameof(CategoryId))]
    public RoomCategory? Category { get; protected internal set; }

    [Browsable(false)]
    public ICollection<Booking> Bookings { get; protected internal set; } = [];

    protected HotelRoom() { }

    public static HotelRoom CreateEntity(int roomId, int categoryId, string roomNumber, int floor)
    {
        return new HotelRoom
        {
            RoomId = roomId,
            CategoryId = categoryId,
            RoomNumber = roomNumber ?? string.Empty,
            Floor = floor
        };
    }
}
