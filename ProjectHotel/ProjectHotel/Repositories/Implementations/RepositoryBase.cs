using Microsoft.EntityFrameworkCore;
using Npgsql;
using ProjectHotel.Data;
using Serilog;

namespace ProjectHotel.Repositories.Implementations;

/// <summary>
/// Базовый класс репозитория EF Core с управлением ресурсами, проверкой параметров и обработкой ошибок PostgreSQL.
/// </summary>
/// <param name="context">Контекст базы данных EF Core.</param>
/// <param name="logger">Логгер Serilog.</param>
public abstract class RepositoryBase(DataContext context, ILogger logger) : IDisposable
{
    private bool _disposed;

    /// <summary>Контекст базы данных EF Core.</summary>
    protected DataContext Context { get; } = context ?? throw new ArgumentNullException(nameof(context));

    /// <summary>Логгер операций репозитория.</summary>
    protected ILogger Logger { get; } = logger ?? throw new ArgumentNullException(nameof(logger));

    /// <summary>Проверяет, что идентификатор является положительным числом.</summary>
    /// <param name="id">Проверяемый идентификатор.</param>
    /// <param name="paramName">Имя параметра для исключения.</param>
    protected static void EnsurePositiveId(int id, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, paramName);
    }

    /// <summary>Очищает трекер изменений <see cref="DbContext"/> во избежание конфликтов отслеживания в WinForms.</summary>
    protected void ResetChangeTracker()
    {
        Context.ChangeTracker.Clear();
    }

    /// <summary>Выполняет операцию чтения из БД с единым логированием ошибок.</summary>
    /// <typeparam name="TResult">Тип результата выборки.</typeparam>
    /// <param name="queryFunc">Делегат выполнения запроса.</param>
    /// <param name="errorMessage">Сообщение для журнала ошибок.</param>
    /// <returns>Результат запроса.</returns>
    protected TResult ExecuteRead<TResult>(Func<TResult> queryFunc, string errorMessage)
    {
        try
        {
            return queryFunc();
        }
        catch (Exception ex) when (ex is not KeyNotFoundException)
        {
            Logger.Error(ex, "{ErrorMessage}", errorMessage);
            throw;
        }
    }

    /// <summary>Выполняет операцию записи в БД с очисткой трекера и переводом ошибок PostgreSQL.</summary>
    /// <param name="writeAction">Делегат операции записи.</param>
    /// <param name="entityDescription">Название сущности для сообщения об ошибке.</param>
    /// <param name="errorMessage">Сообщение для журнала ошибок.</param>
    protected void ExecuteWrite(Action writeAction, string entityDescription, string errorMessage)
    {
        try
        {
            writeAction();
            ResetChangeTracker();
        }
        catch (DbUpdateException ex)
        {
            ResetChangeTracker();
            Logger.Error(ex, "{ErrorMessage}", errorMessage);
            throw TranslateDbUpdateException(ex, entityDescription);
        }
        catch (Exception ex)
        {
            ResetChangeTracker();
            Logger.Error(ex, "{ErrorMessage}", errorMessage);
            throw;
        }
    }

    /// <summary>Преобразует типовые ошибки ограничений PostgreSQL в понятные сообщения предметной области.</summary>
    /// <param name="exception">Исходное исключение обновления БД EF Core.</param>
    /// <param name="entityDescription">Описание сущности для сообщения пользователю.</param>
    /// <returns>Понятное исключение или исходное <see cref="DbUpdateException"/>.</returns>
    protected static Exception TranslateDbUpdateException(DbUpdateException exception, string entityDescription)
    {
        if (exception.InnerException is PostgresException pgEx)
        {
            if (pgEx.SqlState is PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.RestrictViolation)
            {
                return new InvalidOperationException(
                    $"Операция над «{entityDescription}» невозможна из-за связей с другими записями в базе данных.",
                    exception);
            }

            if (pgEx.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return new InvalidOperationException(
                    $"Запись «{entityDescription}» с такими уникальными данными уже существует.",
                    exception);
            }
        }

        return exception;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Освобождает контекст базы данных при завершении работы репозитория.</summary>
    /// <param name="disposing">Признак управляемого освобождения ресурсов.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            Context.Dispose();
        }

        _disposed = true;
    }
}
