using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;

namespace ProjectHotel.Data;

/// <summary>
/// Строго типизированные настройки подключения к базе данных с валидацией.
/// </summary>
public sealed class DatabaseSettings
{
    /// <summary>
    /// Строка подключения к базе данных PostgreSQL.
    /// </summary>
    [Required(AllowEmptyStrings = false, ErrorMessage = "Строка подключения DefaultConnection не задана.")]
    public string DefaultConnection { get; set; } = string.Empty;

    /// <summary>
    /// Читает настройки из конфигурации и выполняет проверку атрибутов валидации.
    /// </summary>
    /// <param name="configuration">Конфигурация приложения.</param>
    /// <returns>Провалидированный экземпляр настроек БД.</returns>
    public static DatabaseSettings FromConfiguration(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var settings = new DatabaseSettings
        {
            DefaultConnection = configuration.GetConnectionString(nameof(DefaultConnection))?.Trim() ?? string.Empty
        };
        settings.Validate();
        return settings;
    }

    /// <summary>
    /// Проверяет корректность заполнения свойств настроек подключения.
    /// </summary>
    public void Validate()
    {
        var context = new ValidationContext(this);
        Validator.ValidateObject(this, context, validateAllProperties: true);
    }
}
