using System.Text.Json;
using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client - Comment search";

    private static readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
    };

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    public static async Task RunAsync()
    {
        var service = new CommentApiClient(_httpClient);

        var email = "Lew@alysha.tv";
        var comments = await service.GetCommentsByEmailAsync(email);
        Console.WriteLine($"Comments by {email}");
        foreach(var comment in comments)
        {
            Console.WriteLine($"Comment: {comment.Body}");
        }

        Console.WriteLine("Adding comment");
        var newComment = await service.CreateCommentAsync(new(1, "Hello World!", "msg@nsg.com", "This is a new comment."));
        Console.WriteLine($"Comment added. {newComment.Body}");
    }
}

public sealed record Comment(int PostId, int Id, string Name, string Email, string Body);
public sealed record CreateComment(int PostId, string Name, string Email, string Body);

public sealed class CommentApiClient(HttpClient httpClient)
{
    private readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<Comment>> GetCommentsByEmailAsync(
        string email, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/comments?email={Uri.EscapeDataString(email)}");
        request.Headers.Accept.ParseAdd("application/json");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var result = await JsonSerializer.DeserializeAsync<IReadOnlyList<Comment>>(responseStream, _options, cancellationToken)
            ?? throw new Exception("Could no deserialize the result.");

        return result;
    }

    public async Task<Comment> CreateCommentAsync(
        CreateComment comment, CancellationToken cancellationToken = default)
    {
        var jsonContent = JsonSerializer.Serialize(
            comment,
            _options
        );

        using var request = new HttpRequestMessage(HttpMethod.Post, "/comments")
        {
            Content = new StringContent(
                jsonContent,
                System.Text.Encoding.UTF8,
                "application/json"
            )
        };
        request.Headers.Accept.ParseAdd("application/json");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var result = await JsonSerializer.DeserializeAsync<Comment>(responseStream, _options, cancellationToken)
            ?? throw new Exception("Could no deserialize the result.");

        return result;
    }
}
