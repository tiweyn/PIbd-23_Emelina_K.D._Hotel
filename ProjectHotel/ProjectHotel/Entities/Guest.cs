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
    /// <summary>Уникальный идентификатор гостя.</summary>
    [Key]
    [Column("guest_id")]
    public int GuestId { get; protected internal set; }

    /// <summary>ФИО гостя.</summary>
    [Required]
    [MaxLength(150)]
    [Column("full_name")]
    public string FullName { get; protected internal set; } = string.Empty;

    /// <summary>Контактный телефон гостя.</summary>
    [Required]
    [MaxLength(30)]
    [Column("phone")]
    public string Phone { get; protected internal set; } = string.Empty;

    /// <summary>Серия и номер паспорта гостя.</summary>
    [Required]
    [MaxLength(50)]
    [Column("passport_number")]
    public string PassportNumber { get; protected internal set; } = string.Empty;

    /// <summary>Навигационное свойство: бронирования гостя.</summary>
    [Browsable(false)]
    public ICollection<Booking> Bookings { get; protected internal set; } = [];

    /// <summary>Конструктор без параметров для EF Core.</summary>
    protected Guest() { }

    /// <summary>Создаёт экземпляр гостя гостиницы.</summary>
    /// <param name="guestId">Идентификатор гостя.</param>
    /// <param name="fullName">ФИО.</param>
    /// <param name="phone">Телефон.</param>
    /// <param name="passportNumber">Паспортные данные.</param>
    /// <returns>Новый экземпляр <see cref="Guest"/>.</returns>
    public static Guest CreateEntity(int guestId, string fullName, string phone, string passportNumber)
    {
        return new Guest
        {
            GuestId = guestId,
            FullName = fullName?.Trim() ?? string.Empty,
            Phone = phone?.Trim() ?? string.Empty,
            PassportNumber = passportNumber?.Trim() ?? string.Empty
        };
    }
}
