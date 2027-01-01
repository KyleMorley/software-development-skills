using System.Text.Json;
using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client - Post search";

    private static readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
    };

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    public async Task RunAsync()
    {
        var service = new PostApiClient(_httpClient);

        var posts = await service.GetPostsByTitleAsync("eum et est occaecati");
        foreach(var post in posts)
        {
            Console.WriteLine($"Post: {post.Body}");
        }

        var newPost = await service.CreatePostAsync(new(1, "My Post", "Helloe world!"));
        Console.WriteLine($"New Post Id: {newPost.Id}");
    }
}

public sealed record Post(int UserId, int Id, string Title, string Body);
public sealed record CreatePost(int UserId, string Title, string Body);

public sealed class PostApiClient(HttpClient httpClient)
{
    private readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<Post>> GetPostsByTitleAsync(
        string title, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"/posts?title={Uri.EscapeDataString(title)}");
        request.Headers.Accept.ParseAdd("application/json");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var result = await JsonSerializer.DeserializeAsync<IReadOnlyList<Post>>(responseStream, _options,  cancellationToken: cancellationToken)
            ?? throw new Exception("Could not desrerialize the API response");

        return result;
    }

    public async Task<Post> CreatePostAsync(
        CreatePost post, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/posts")
        {
            Content = new StringContent(
                JsonSerializer.Serialize(post, _options),
                System.Text.Encoding.UTF8,
                "application/json"
            )
        };
        request.Headers.Accept.ParseAdd("application/json");

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var result = await JsonSerializer.DeserializeAsync<Post>(responseStream, _options, cancellationToken)
            ?? throw new Exception("Could not desrerialize the API response");

        return result;
    }
}
