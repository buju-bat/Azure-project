using TodoApp.Contracts;
using TodoApp.Storage;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ITodoStore>(_ =>
{
    var configured = builder.Configuration["Todo:DatabasePath"] ?? "data/todos.db";
    var path = Path.IsPathRooted(configured)
        ? configured
        : Path.Combine(builder.Environment.ContentRootPath, configured);
    return new SqliteTodoStore(path);
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/health", () => Results.Text("ok"));

var todos = app.MapGroup("/api/todos");

todos.MapGet("/", (ITodoStore store) =>
    Results.Ok(store.List().Select(TodoResponse.From)));

todos.MapPost("/", (CreateTodoRequest request, ITodoStore store) =>
{
    try
    {
        var item = store.Add(request.Title);
        return Results.Created($"/api/todos/{item.Id}", TodoResponse.From(item));
    }
    catch (ArgumentException ex)
    {
        var message = ex.Message.Split(" (Parameter")[0];
        return Results.BadRequest(new ErrorResponse(message));
    }
});

todos.MapPatch("/{id:guid}", (Guid id, UpdateTodoRequest request, ITodoStore store) =>
{
    var item = store.SetComplete(id, request.IsComplete);
    return item is null ? Results.NotFound() : Results.Ok(TodoResponse.From(item));
});

todos.MapDelete("/{id:guid}", (Guid id, ITodoStore store) =>
    store.Delete(id) ? Results.NoContent() : Results.NotFound());

app.Run();

public partial class Program;
