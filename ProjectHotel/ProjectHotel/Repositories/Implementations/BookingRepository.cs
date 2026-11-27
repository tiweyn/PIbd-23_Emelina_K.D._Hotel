using Microsoft.EntityFrameworkCore;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий бронирований и проживания гостей на базе EF Core.
/// </summary>
/// <param name="context">Контекст базы данных.</param>
/// <param name="logger">Логгер Serilog.</param>
public class BookingRepository(DataContext context, ILogger logger)
    : RepositoryBase(context, logger), IBookingRepository
{
    /// <inheritdoc />
    public IEnumerable<Booking> ReadAll(DateTime? fromDate = null, DateTime? toDate = null, int? guestId = null, int? roomId = null)
    {
        Logger.Information(
            "Запрос списка бронирований: FromDate={FromDate}, ToDate={ToDate}, GuestId={GuestId}, RoomId={RoomId}",
            fromDate,
            toDate,
            guestId,
            roomId);

        return ExecuteRead(() =>
        {
            IQueryable<Booking> query = Context.Bookings.AsNoTracking();

            if (fromDate.HasValue)
            {
                query = query.Where(b => b.CheckInDate >= fromDate.Value);
            }
            if (toDate.HasValue)
            {
                query = query.Where(b => b.CheckOutDate <= toDate.Value);
            }
            if (guestId.HasValue)
            {
                query = query.Where(b => b.GuestId == guestId.Value);
            }
            if (roomId.HasValue)
            {
                query = query.Where(b => b.RoomId == roomId.Value);
            }

            List<Booking> result = query.OrderBy(b => b.BookingId).ToList();
            Logger.Information("Получено бронирований: {Count}", result.Count);
            return result;
        }, "Ошибка при чтении списка бронирований");
    }

    /// <inheritdoc />
    public void Create(Booking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);
        EnsurePositiveId(booking.GuestId, nameof(booking.GuestId));
        EnsurePositiveId(booking.RoomId, nameof(booking.RoomId));

        Logger.Information(
            "Создание бронирования: GuestId={GuestId}, RoomId={RoomId}, CheckIn={CheckIn}, CheckOut={CheckOut}, PaymentStatus={Status}, TotalCost={TotalCost}",
            booking.GuestId,
            booking.RoomId,
            booking.CheckInDate,
            booking.CheckOutDate,
            booking.PaymentStatus,
            booking.TotalCost);

        ExecuteWrite(() =>
        {
            Context.Bookings.Add(booking);
            Context.SaveChanges();
            Logger.Information("Бронирование создано с Id={BookingId}", booking.BookingId);
        }, "бронирование", $"Ошибка при создании бронирования GuestId={booking.GuestId}, RoomId={booking.RoomId}");
    }
}
