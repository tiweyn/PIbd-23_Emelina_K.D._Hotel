namespace ProjectHotel.Reports;

/// <summary>
/// Набор справочников, выбранных пользователем для выгрузки в Word.
/// </summary>
/// <param name="IncludeRoomCategories">Выгружать категории номеров.</param>
/// <param name="IncludeHotelRooms">Выгружать номера гостиницы.</param>
/// <param name="IncludeGuests">Выгружать гостей.</param>
/// <param name="IncludeExtraServices">Выгружать дополнительные услуги.</param>
public sealed record WordReportSelection(
    bool IncludeRoomCategories,
    bool IncludeHotelRooms,
    bool IncludeGuests,
    bool IncludeExtraServices)
{
    /// <summary>Признак того, что выбран хотя бы один справочник.</summary>
    public bool HasAnySelected =>
        IncludeRoomCategories || IncludeHotelRooms || IncludeGuests || IncludeExtraServices;
}
