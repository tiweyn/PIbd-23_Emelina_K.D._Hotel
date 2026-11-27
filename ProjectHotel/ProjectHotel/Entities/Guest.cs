using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectHotel.Entities;

/// <summary>
/// Справочник: гость гостиницы.
/// </summary>
[Table("guests")]
public class Guest
{
    [Key]
    [Column("guest_id")]
    public int GuestId { get; protected internal set; }

    [Required]
    [MaxLength(150)]
    [Column("full_name")]
    public string FullName { get; protected internal set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    [Column("phone")]
    public string Phone { get; protected internal set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("passport_number")]
    public string PassportNumber { get; protected internal set; } = string.Empty;

    [Browsable(false)]
    public ICollection<Booking> Bookings { get; protected internal set; } = [];

    protected Guest() { }

    public static Guest CreateEntity(int guestId, string fullName, string phone, string passportNumber)
    {
        return new Guest
        {
            GuestId = guestId,
            FullName = fullName ?? string.Empty,
            Phone = phone ?? string.Empty,
            PassportNumber = passportNumber ?? string.Empty
        };
    }
}
