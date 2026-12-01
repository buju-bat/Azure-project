namespace TodoApp.Domain;

public sealed class TodoItem
{
    public TodoItem(Guid id, string title, bool isComplete, DateTimeOffset createdAt)
    {
        Id = id;
        Title = TodoTitle.Normalize(title);
        IsComplete = isComplete;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }
    public string Title { get; }
    public bool IsComplete { get; }
    public DateTimeOffset CreatedAt { get; }
}
