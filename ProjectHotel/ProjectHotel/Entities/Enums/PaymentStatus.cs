namespace ProjectHotel.Entities.Enums;

/// <summary>
/// Статус оплаты бронирования.
/// </summary>
public enum PaymentStatus
{
    /// <summary>Статус не выбран.</summary>
    None = 0,

    /// <summary>Ожидает оплаты.</summary>
    Pending = 1,

    /// <summary>Оплачено.</summary>
    Paid = 2,

    /// <summary>Возвращено.</summary>
    Rufunded = 3
}
