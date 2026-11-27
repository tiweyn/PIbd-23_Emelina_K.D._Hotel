using Microsoft.Extensions.Configuration;
using ProjectHotel.Data;
using ProjectHotel.Repositories;
using ProjectHotel.Repositories.Implementations;
using Serilog;
using Unity;
using Unity.Lifetime;

namespace ProjectHotel;

internal static class Program
{
    /// <summary>
    /// Точка входа в приложение.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        try
        {
            Log.Information("Запуск приложения ProjectHotel");
            ApplicationConfiguration.Initialize();
            Application.Run(CreateContainer().Resolve<FormMainHotel>());
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Критическая ошибка приложения");
            throw;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    /// <summary>
    /// Настраивает IoC-контейнер Unity, регистрируя логгер, контекст БД и репозитории.
    /// </summary>
    private static IUnityContainer CreateContainer()
    {
        var container = new UnityContainer();

        container.RegisterInstance<ILogger>(Log.Logger);
        container.RegisterType<DataContext>(new TransientLifetimeManager());

        // Репозитории справочников
        container.RegisterType<IRoomCategoryRepository, RoomCategoryRepository>(new TransientLifetimeManager());
        container.RegisterType<IHotelRoomRepository, HotelRoomRepository>(new TransientLifetimeManager());
        container.RegisterType<IGuestRepository, GuestRepository>(new TransientLifetimeManager());
        container.RegisterType<IExtraServiceRepository, ExtraServiceRepository>(new TransientLifetimeManager());

        // Репозитории операций
        container.RegisterType<IBookingRepository, BookingRepository>(new TransientLifetimeManager());
        container.RegisterType<IServiceOrderRepository, ServiceOrderRepository>(new TransientLifetimeManager());

        return container;
    }
}
