using Npgsql;
using System.Text.Json;

namespace LibraryApp.Database;

public static class DatabaseHelper {
    // Строка подключения читается один раз при запуске
    public static readonly string ConnectionString;

    static DatabaseHelper() {
        var json = File.ReadAllText("appsettings.json");
        var doc = JsonDocument.Parse(json);
        ConnectionString = doc.RootElement.GetProperty("ConnectionString").GetString()!;
    }

    /// <summary>
    /// Создать и вернуть открытое соединение с PostgreSQL.
    /// </summary>
    public static NpgsqlConnection GetConnection() {
        var connection = new NpgsqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    /// <summary>
    /// Проверить, доступна ли база данных.
    /// </summary>
    public static bool TestConnection(out string errorMessage) {
        errorMessage = string.Empty;
        try {
            using var conn = GetConnection();
            return true;
        }
        catch (Exception ex) {
            errorMessage = ex.Message;
            return false;
        }
    }

    public static string GetFriendlyError(Exception ex) {
        if (ex is PostgresException pg) {
            return pg.SqlState switch {
                "23505" => $"Запись с таким значением уже существует ({pg.Detail})",
                "23503" => "Нельзя удалить: на эту запись ссылаются другие данные",
                "23502" => "Не заполнено обязательное поле",
                "08006" => "Потеряно соединение с базой данных",
                "28P01" => "Неверное имя пользователя или пароль",
                _ => $"Ошибка базы данных [{pg.SqlState}]: {pg.MessageText}"
            };
        }
        return ex.Message;
    }
}
