using Microsoft.Extensions.Configuration;
using ProjectHotel.Data;
using ProjectHotel.Reports;
using ProjectHotel.Reports.Implementations;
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

        DatabaseSettings.FromConfiguration(configuration);

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .CreateLogger();

        try
        {
            Log.Information("Запуск приложения ProjectHotel");
            ApplicationConfiguration.Initialize();

            using UnityContainer container = CreateContainer();
            using FormMainHotel mainForm = container.Resolve<FormMainHotel>();
            Application.Run(mainForm);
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
    /// <returns>Настроенный экземпляр IoC-контейнера.</returns>
    private static UnityContainer CreateContainer()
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

        // Отчёты (ЛР3)
        container.RegisterType<IWordDirectoriesReport, WordDirectoriesReport>(new TransientLifetimeManager());
        container.RegisterType<IExcelOperationsReport, ExcelOperationsReport>(new TransientLifetimeManager());
        container.RegisterType<IPdfChartReport, PdfChartReport>(new TransientLifetimeManager());

        return container;
    }
}
