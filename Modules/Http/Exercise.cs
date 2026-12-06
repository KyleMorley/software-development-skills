using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using System.Text.Json;
using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client";

    private static readonly HttpClient sharedClient = new()
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com"),
    };

    private TodoApiClient? TodoApiClient;

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    public async Task RunAsync()
    {
        TodoApiClient = new(sharedClient);
        var todos = await TodoApiClient.GetTodosAsync(1, false);

        foreach (var todo in todos)
        {
            Console.WriteLine(todo);
        }

        // Post a todo
        var newTodo = new CreateTodo(1, "Stuff todo", false);
        var result = await TodoApiClient.CreateTodoAsync(newTodo);
        Console.WriteLine(result);
    }
}

public sealed record Todo(int UserId, int Id, string Title, bool Completed);
public sealed record CreateTodo(int UserId, string Title, bool Completed);

public sealed class TodoApiClient(HttpClient httpClient)
{
    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IReadOnlyList<Todo>> GetTodosAsync(
        int userId, bool completed, CancellationToken cancellationToken = default)
    {
        var url = $"todos?userId={userId}&completed={completed.ToString().ToLowerInvariant()}";
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        using var response = await httpClient.SendAsync(request, cancellationToken);

        using var stream = await response.Content
            .ReadAsStreamAsync(cancellationToken);

        var result = await JsonSerializer.DeserializeAsync<List<Todo>>(
            stream,
            _options,
            cancellationToken: cancellationToken)
             ?? throw new Exception("Something happened that was bad.");

        return result;
    }

    public async Task<Todo> CreateTodoAsync(
        CreateTodo todo, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, todo.ToString());
        using var response = await httpClient.SendAsync(request, cancellationToken: cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Todo>(cancellationToken: cancellationToken)
            ?? throw new Exception("Something bad happened.");

        return result;
    }
}
