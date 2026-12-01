using System.Globalization;
using Microsoft.Data.Sqlite;
using TodoApp.Domain;

namespace TodoApp.Storage;

public sealed class SqliteTodoStore : ITodoStore
{
    private readonly string _connectionString;

    public SqliteTodoStore(string databasePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(databasePath);
        var fullPath = Path.GetFullPath(databasePath);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = fullPath
        }.ToString();

        EnsureSchema();
    }

    public IReadOnlyList<TodoItem> List()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, title, is_complete, created_at
            FROM todos
            ORDER BY rowid;
            """;

        var items = new List<TodoItem>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            items.Add(Read(reader));
        }

        return items;
    }

    public TodoItem Add(string? title)
    {
        var item = new TodoItem(Guid.NewGuid(), title ?? string.Empty, false, DateTimeOffset.UtcNow);
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO todos (id, title, is_complete, created_at)
            VALUES ($id, $title, $isComplete, $createdAt);
            """;
        Bind(command, item);
        command.ExecuteNonQuery();
        return item;
    }

    public TodoItem? SetComplete(Guid id, bool isComplete)
    {
        var existing = Find(id);
        if (existing is null)
        {
            return null;
        }

        var updated = new TodoItem(existing.Id, existing.Title, isComplete, existing.CreatedAt);
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE todos
            SET is_complete = $isComplete
            WHERE id = $id;
            """;
        command.Parameters.AddWithValue("$id", updated.Id.ToString("D"));
        command.Parameters.AddWithValue("$isComplete", updated.IsComplete ? 1 : 0);
        command.ExecuteNonQuery();
        return updated;
    }

    public bool Delete(Guid id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM todos WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id.ToString("D"));
        return command.ExecuteNonQuery() > 0;
    }

    private TodoItem? Find(Guid id)
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT id, title, is_complete, created_at
            FROM todos
            WHERE id = $id;
            """;
        command.Parameters.AddWithValue("$id", id.ToString("D"));
        using var reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    private void EnsureSchema()
    {
        using var connection = Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS todos (
                id TEXT PRIMARY KEY,
                title TEXT NOT NULL,
                is_complete INTEGER NOT NULL,
                created_at TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    private SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static void Bind(SqliteCommand command, TodoItem item)
    {
        command.Parameters.AddWithValue("$id", item.Id.ToString("D"));
        command.Parameters.AddWithValue("$title", item.Title);
        command.Parameters.AddWithValue("$isComplete", item.IsComplete ? 1 : 0);
        command.Parameters.AddWithValue("$createdAt", item.CreatedAt.ToString("o"));
    }

    private static TodoItem Read(SqliteDataReader reader)
    {
        return new TodoItem(
            Guid.Parse(reader.GetString(0)),
            reader.GetString(1),
            reader.GetInt64(2) != 0,
            DateTimeOffset.Parse(reader.GetString(3), CultureInfo.InvariantCulture));
    }
}
