namespace TodoApp.Domain;

public static class TodoTitle
{
    public const int MaxLength = 200;

    public static string Normalize(string? title)
    {
        var trimmed = (title ?? string.Empty).Trim();
        if (trimmed.Length == 0)
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        if (trimmed.Length > MaxLength)
        {
            throw new ArgumentException($"Title must be {MaxLength} characters or fewer.", nameof(title));
        }

        return trimmed;
    }
}
