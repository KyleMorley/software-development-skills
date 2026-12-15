using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client - Users";

    public void Run()
    {
        Console.WriteLine("Implement and demonstrate the user API client.");
    }
}

public sealed record User(int Id, string Name, string Username, string Email);
public sealed record CreateUser(string Name, string Username, string Email);

public sealed class UserApiClient
{
    public UserApiClient(HttpClient httpClient)
    {
        // TODO
    }

    public Task<IReadOnlyList<User>> GetUsersAsync(
        string username, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<User> CreateUserAsync(
        CreateUser user, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
