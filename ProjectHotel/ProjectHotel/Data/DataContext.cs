using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProjectHotel.Entities;
using Serilog;
using Unity;

namespace ProjectHotel.Data;

/// <summary>
/// Контекст базы данных гостиницы для Entity Framework Core.
/// </summary>
public class DataContext : DbContext
{
    private const string DefaultFallbackConnection =
        "Host=localhost;Port=5432;Database=hotel_db;Username=postgres;Password=postgres";

    private static readonly ILoggerFactory EfLoggerFactory = LoggerFactory.Create(
        builder => builder.AddSerilog(dispose: false));

    /// <summary>
    /// Инициализирует новый экземпляр контекста БД с параметрами из <c>appsettings.json</c>.
    /// </summary>
    [InjectionConstructor]
    public DataContext()
    {
    }

    /// <summary>
    /// Инициализирует новый экземпляр контекста БД с явно переданными параметрами.
    /// </summary>
    /// <param name="options">Параметры конфигурации <see cref="DbContext"/>.</param>
    public DataContext(DbContextOptions<DataContext> options)
        : base(options)
    {
    }

    /// <summary>Категории гостиничных номеров.</summary>
    public DbSet<RoomCategory> RoomCategories => Set<RoomCategory>();

    /// <summary>Гостиничные номера.</summary>
    public DbSet<HotelRoom> HotelRooms => Set<HotelRoom>();

    /// <summary>Гости гостиницы.</summary>
    public DbSet<Guest> Guests => Set<Guest>();

    /// <summary>Дополнительные платные услуги.</summary>
    public DbSet<ExtraService> ExtraServices => Set<ExtraService>();

    /// <summary>Бронирования и проживание гостей.</summary>
    public DbSet<Booking> Bookings => Set<Booking>();

    /// <summary>Заказы дополнительных услуг.</summary>
    public DbSet<ServiceOrder> ServiceOrders => Set<ServiceOrder>();

    /// <summary>Позиции услуг внутри заказов.</summary>
    public DbSet<ServiceOrderItem> ServiceOrderItems => Set<ServiceOrderItem>();

    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            return;
        }

        string connectionString = ResolveConnectionString();
        optionsBuilder
            .UseNpgsql(connectionString)
            .UseLoggerFactory(EfLoggerFactory);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RoomCategory>(entity =>
        {
            entity.HasKey(c => c.CategoryId);
            entity.Property(c => c.CategoryId).ValueGeneratedOnAdd();
            entity.Property(c => c.CategoryName).IsRequired().HasMaxLength(100);
            entity.Property(c => c.PricePerNight).HasPrecision(10, 2);
            entity.Property(c => c.Amenities).HasConversion<int>();
        });

        modelBuilder.Entity<HotelRoom>(entity =>
        {
            entity.HasKey(r => r.RoomId);
            entity.Property(r => r.RoomId).ValueGeneratedOnAdd();
            entity.Property(r => r.RoomNumber).IsRequired().HasMaxLength(20);

            entity.HasOne(r => r.Category)
                .WithMany(c => c.HotelRooms)
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Guest>(entity =>
        {
            entity.HasKey(g => g.GuestId);
            entity.Property(g => g.GuestId).ValueGeneratedOnAdd();
            entity.Property(g => g.FullName).IsRequired().HasMaxLength(150);
            entity.Property(g => g.Phone).IsRequired().HasMaxLength(30);
            entity.Property(g => g.PassportNumber).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<ExtraService>(entity =>
        {
            entity.HasKey(s => s.ServiceId);
            entity.Property(s => s.ServiceId).ValueGeneratedOnAdd();
            entity.Property(s => s.ServiceName).IsRequired().HasMaxLength(150);
            entity.Property(s => s.Price).HasPrecision(10, 2);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(b => b.BookingId);
            entity.Property(b => b.BookingId).ValueGeneratedOnAdd();
            entity.Property(b => b.CheckInDate).HasColumnType("timestamp without time zone");
            entity.Property(b => b.CheckOutDate).HasColumnType("timestamp without time zone");
            entity.Property(b => b.PaymentStatus).HasConversion<int>();
            entity.Property(b => b.TotalCost).HasPrecision(10, 2);

            entity.HasOne(b => b.Guest)
                .WithMany(g => g.Bookings)
                .HasForeignKey(b => b.GuestId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ServiceOrder>(entity =>
        {
            entity.HasKey(o => o.OrderId);
            entity.Property(o => o.OrderId).ValueGeneratedOnAdd();
            entity.Property(o => o.OrderDate).HasColumnType("timestamp without time zone");

            entity.HasOne(o => o.Booking)
                .WithMany(b => b.ServiceOrders)
                .HasForeignKey(o => o.BookingId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ServiceOrderItem>(entity =>
        {
            entity.HasKey(i => new { i.OrderId, i.ServiceId });

            entity.HasOne(i => i.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.Service)
                .WithMany(s => s.ServiceOrderItems)
                .HasForeignKey(i => i.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static string ResolveConnectionString()
    {
        string? configDirectory = FindConfigDirectory(AppContext.BaseDirectory)
            ?? FindConfigDirectory(Directory.GetCurrentDirectory());

        if (configDirectory is null)
        {
            return DefaultFallbackConnection;
        }

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(configDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        return DatabaseSettings.FromConfiguration(configuration).DefaultConnection;
    }

    private static string? FindConfigDirectory(string startPath)
    {
        if (string.IsNullOrWhiteSpace(startPath))
        {
            return null;
        }

        DirectoryInfo? current = new DirectoryInfo(startPath);
        for (int depth = 0; depth < 6 && current is not null; depth++)
        {
            if (File.Exists(Path.Combine(current.FullName, "appsettings.json")))
            {
                return current.FullName;
            }
            current = current.Parent;
        }

        return null;
    }
}
