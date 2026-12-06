using System.Text.Json;
using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client - Comments";

    private static readonly HttpClient _client = new()
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
    };

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    public async Task RunAsync()
    {
        CommentApiClient client = new(_client);
        
    }
}

public sealed record Comment(int PostId, int Id, string Name, string Email, string Body);
public sealed record CreateComment(int PostId, string Name, string Email, string Body);

public sealed class CommentApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<Comment>> GetCommentsAsync(
        int postId, CancellationToken cancellationToken = default)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"/posts?userId={postId}");
        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var resStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var comments = JsonSerializer.Deserialize<List<Comment>>(resStream)
            ?? throw new Exception("Could not deserialize response fromAPI.");
        
        return comments;
    }

    public async Task<Comment> CreateCommentAsync(
        CreateComment comment, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(comment, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        var request = new HttpRequestMessage(HttpMethod.Post, "post")
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        };

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var resStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var createdComment = JsonSerializer.Deserialize<Comment>(resStream)
         ?? throw new Exception("Could not deserialize the response.");

        return createdComment;
    }
}
