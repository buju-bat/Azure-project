using TodoApp.Domain;

namespace TodoApp.Storage;

public interface ITodoStore
{
    IReadOnlyList<TodoItem> List();
    TodoItem Add(string? title);
    TodoItem? SetComplete(Guid id, bool isComplete);
    bool Delete(Guid id);
}
