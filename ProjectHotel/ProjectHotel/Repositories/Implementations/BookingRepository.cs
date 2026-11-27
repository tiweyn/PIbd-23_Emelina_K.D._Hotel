using Microsoft.EntityFrameworkCore;
using ProjectHotel.Data;
using ProjectHotel.Entities;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Репозиторий бронирований и проживания гостей на базе EF Core.
/// </summary>
public class BookingRepository : IBookingRepository
{
    private readonly DataContext _context;
    private readonly ILogger _logger;

    public BookingRepository(DataContext context, ILogger logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<Booking> ReadAll(DateTime? fromDate = null, DateTime? toDate = null, int? guestId = null, int? roomId = null)
    {
        _logger.Information(
            "Запрос списка бронирований: FromDate={FromDate}, ToDate={ToDate}, GuestId={GuestId}, RoomId={RoomId}",
            fromDate,
            toDate,
            guestId,
            roomId);

        try
        {
            IQueryable<Booking> query = _context.Bookings.AsNoTracking();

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
            _logger.Information("Получено бронирований: {Count}", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Ошибка при чтении списка бронирований");
            throw;
        }
    }

    public void Create(Booking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);
        if (booking.GuestId <= 0)
        {
            throw new ArgumentException("Некорректный ID гостя", nameof(booking.GuestId));
        }
        if (booking.RoomId <= 0)
        {
            throw new ArgumentException("Некорректный ID номера", nameof(booking.RoomId));
        }

        _logger.Information(
            "Создание бронирования: GuestId={GuestId}, RoomId={RoomId}, CheckIn={CheckIn}, CheckOut={CheckOut}, PaymentStatus={Status}, TotalCost={TotalCost}",
            booking.GuestId,
            booking.RoomId,
            booking.CheckInDate,
            booking.CheckOutDate,
            booking.PaymentStatus,
            booking.TotalCost);

        try
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();

            _logger.Information("Бронирование создано с Id={BookingId}", booking.BookingId);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.Error(ex, "Ошибка при создании бронирования GuestId={GuestId}, RoomId={RoomId}", booking.GuestId, booking.RoomId);
            throw;
        }
    }
}
