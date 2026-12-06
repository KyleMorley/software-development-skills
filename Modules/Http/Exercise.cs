using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client";

    public void Run()
    {
        Console.WriteLine("Implement the Todo API client, then exercise it here.");
    }
}

public sealed record Todo(int UserId, int Id, string Title, bool Completed);
public sealed record CreateTodo(int UserId, string Title, bool Completed);

public sealed class TodoApiClient
{
    public TodoApiClient(HttpClient httpClient)
    {
        // TODO
    }

    public Task<IReadOnlyList<Todo>> GetTodosAsync(
        int userId, bool completed, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<Todo> CreateTodoAsync(
        CreateTodo todo, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
