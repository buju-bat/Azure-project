using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TodoApp.Tests;

public class TodoApiTests
{
    [Fact]
    public async Task Health_and_home_page_respond()
    {
        await using var factory = new TodoApiFactory();
        var client = factory.CreateClient();

        var health = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, health.StatusCode);
        Assert.Equal("ok", await health.Content.ReadAsStringAsync());

        var home = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, home.StatusCode);
        Assert.Contains("Todo", await home.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Creates_lists_updates_and_deletes_a_todo()
    {
        await using var factory = new TodoApiFactory();
        var client = factory.CreateClient();

        var empty = await client.GetFromJsonAsync<List<TodoDto>>("/api/todos");
        Assert.NotNull(empty);
        Assert.Empty(empty!);

        var created = await client.PostAsJsonAsync("/api/todos", new { title = "  walk the dog  " });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var todo = await created.Content.ReadFromJsonAsync<TodoDto>();
        Assert.NotNull(todo);
        Assert.Equal("walk the dog", todo!.Title);
        Assert.False(todo.IsComplete);

        var listed = await client.GetFromJsonAsync<List<TodoDto>>("/api/todos");
        Assert.Equal(todo.Id, listed!.Single().Id);

        var patched = await client.PatchAsJsonAsync($"/api/todos/{todo.Id}", new { isComplete = true });
        Assert.Equal(HttpStatusCode.OK, patched.StatusCode);
        Assert.True((await patched.Content.ReadFromJsonAsync<TodoDto>())!.IsComplete);

        var missingPatch = await client.PatchAsJsonAsync($"/api/todos/{Guid.NewGuid()}", new { isComplete = true });
        Assert.Equal(HttpStatusCode.NotFound, missingPatch.StatusCode);

        var deleted = await client.DeleteAsync($"/api/todos/{todo.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        var missingDelete = await client.DeleteAsync($"/api/todos/{todo.Id}");
        Assert.Equal(HttpStatusCode.NotFound, missingDelete.StatusCode);
    }

    [Theory]
    [InlineData("   ", "Title is required.")]
    [InlineData("too-long", "Title must be 200 characters or fewer.")]
    public async Task Rejects_invalid_titles(string title, string expected)
    {
        if (title == "too-long")
        {
            title = new string('b', 201);
        }

        await using var factory = new TodoApiFactory();
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/todos", new { title });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Equal(expected, body!.Error);
    }

    private sealed record TodoDto(Guid Id, string Title, bool IsComplete, DateTimeOffset CreatedAt);
    private sealed record ErrorDto(string Error);
}

public sealed class TodoApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"todo-api-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Todo:DatabasePath", _databasePath);
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        if (File.Exists(_databasePath))
        {
            File.Delete(_databasePath);
        }
    }
}
