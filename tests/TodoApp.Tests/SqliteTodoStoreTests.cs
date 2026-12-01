using TodoApp.Storage;

namespace TodoApp.Tests;

public class SqliteTodoStoreTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"todos-{Guid.NewGuid():N}.db");
    private readonly SqliteTodoStore _store;

    public SqliteTodoStoreTests()
    {
        _store = new SqliteTodoStore(_path);
    }

    [Fact]
    public void Starts_empty()
    {
        Assert.Empty(_store.List());
    }

    [Fact]
    public void Add_trims_and_lists_in_insertion_order()
    {
        var first = _store.Add("  first  ");
        var second = _store.Add("second");

        Assert.Equal("first", first.Title);
        Assert.False(first.IsComplete);
        var listed = _store.List();
        Assert.Equal(new[] { first.Id, second.Id }, listed.Select(item => item.Id));
    }

    [Fact]
    public void Add_rejects_a_blank_title_without_inserting()
    {
        Assert.Throws<ArgumentException>(() => _store.Add("   "));
        Assert.Empty(_store.List());
    }

    [Fact]
    public void SetComplete_updates_an_existing_todo_and_returns_null_when_missing()
    {
        var added = _store.Add("ship it");
        Assert.Null(_store.SetComplete(Guid.NewGuid(), true));

        var updated = _store.SetComplete(added.Id, true);
        Assert.NotNull(updated);
        Assert.True(updated!.IsComplete);
        Assert.Equal(added.Id, updated.Id);
        Assert.True(_store.List().Single().IsComplete);

        var cleared = _store.SetComplete(added.Id, false);
        Assert.False(cleared!.IsComplete);
    }

    [Fact]
    public void Delete_removes_a_todo_and_returns_false_when_missing()
    {
        var added = _store.Add("temporary");
        Assert.False(_store.Delete(Guid.NewGuid()));
        Assert.True(_store.Delete(added.Id));
        Assert.Empty(_store.List());
    }

    public void Dispose()
    {
        foreach (var candidate in new[] { _path, _path + "-shm", _path + "-wal" })
        {
            if (File.Exists(candidate))
            {
                File.Delete(candidate);
            }
        }
    }
}
