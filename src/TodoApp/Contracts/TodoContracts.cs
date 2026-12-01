using TodoApp.Domain;

namespace TodoApp.Contracts;

public sealed record CreateTodoRequest(string? Title);
public sealed record UpdateTodoRequest(bool IsComplete);
public sealed record ErrorResponse(string Error);

public sealed record TodoResponse(Guid Id, string Title, bool IsComplete, DateTimeOffset CreatedAt)
{
    public static TodoResponse From(TodoItem item) =>
        new(item.Id, item.Title, item.IsComplete, item.CreatedAt);
}
