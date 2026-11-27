namespace ProjectHotel.Entities.Enums;

/// <summary>
/// Удобства в категории номера.
/// </summary>
[Flags]
public enum RoomAmenities
{
    /// <summary>Удобства отсутствуют.</summary>
    None = 0,

    /// <summary>Беспроводной интернет Wi-Fi.</summary>
    WiFi = 1,

    /// <summary>Кондиционер.</summary>
    Conditioner = 2,

    /// <summary>Телевизор.</summary>
    TV = 4,

    /// <summary>Сейф.</summary>
    Safe = 8,

    /// <summary>Балкон.</summary>
    Balcony = 16
}
