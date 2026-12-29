using System.Security;
using System.Text.Json;
using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client - Users";

    private readonly static HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
    };


    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private async Task RunAsync()
    {
        var service = new UserApiClient(_httpClient);
        var users = await service.GetUsersAsync("Antonette");
        Console.WriteLine("Users");
        foreach(var user in users)
        {
            Console.WriteLine($"User: {user}");
        }

        var newUserResult = await service.CreateUserAsync(new CreateUser("Kyle", "KM", "km#gmail.com"));

        Console.WriteLine("Added User");
        Console.WriteLine($"Added user (ID: {newUserResult.Id}, Email: {newUserResult.Email})");
    }
}

public sealed record User(int Id, string Name, string Username, string Email);
public sealed record CreateUser(string Name, string Username, string Email);

public sealed class UserApiClient(HttpClient httpClient)
{
    private readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web);
    public async Task<IReadOnlyList<User>> GetUsersAsync(
        string username, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/users?username={username}");
        using var response = await httpClient.SendAsync(request, cancellationToken);
        
        response.EnsureSuccessStatusCode();

        using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var result = await JsonSerializer.DeserializeAsync<IReadOnlyList<User>>(responseStream, _options, cancellationToken)
            ?? throw new Exception("Cannot deseirlaize API response.");

        return result;
    }

    public async Task<User> CreateUserAsync(
        CreateUser user, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(user, _options);
        var request = new HttpRequestMessage(HttpMethod.Post, "/users")
        {
            Content = new StringContent(
                json,
                System.Text.Encoding.UTF8,
                "application/json"
            ),
        };

        request.Headers.Accept.ParseAdd("application/json");

        var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var result = await JsonSerializer.DeserializeAsync<User>(responseStream, _options, cancellationToken)
            ?? throw new Exception("Cannot deseirlaize API response.");

        return result;
    }
}
