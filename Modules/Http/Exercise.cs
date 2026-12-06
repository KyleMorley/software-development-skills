using System.Net.Http.Json;
using System.Text.Json;
using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client - Blog posts";

    private static readonly HttpClient _httpClient = new()
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
    };

    private PostApiClient? PostApiClient;

    public void Run()
    {
        PostApiClient = new(_httpClient);
        RunAsync().GetAwaiter().GetResult();
    }

    private async Task RunAsync()
    {
        if(PostApiClient is not {}) return;
        var newPost = await PostApiClient.CreatePostAsync(new CreatePost(2, "Hello World!", "Just saying hi."));
        Console.WriteLine(newPost);

        var posts = await PostApiClient.GetPostsAsync(3);
        
        foreach(var post in posts)
        {
            Console.WriteLine(post.Title);
            Console.WriteLine(post.Body);
        }
    }
}

public sealed record Post(int UserId, int Id, string Title, string Body);
public sealed record CreatePost(int UserId, string Title, string Body);

public sealed class PostApiClient(HttpClient httpClient)
{
    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IReadOnlyList<Post>> GetPostsAsync(
        int userId, CancellationToken cancellationToken = default)

    {
        using var message = new HttpRequestMessage(HttpMethod.Get, $"/posts?userId={userId}");
        using var response = await httpClient.SendAsync(message, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<List<Post>>(cancellationToken)
            ?? throw new Exception("Could not deserialize the response.");

        return result;
    }

    public async Task<Post> CreatePostAsync(
        CreatePost post, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "posts");
        request.Content = JsonContent.Create(post);

        request.Headers.Accept.ParseAdd("application/json");

        using var response = await  httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Post>(cancellationToken)
         ?? throw new Exception("Could not deserialize the response.");

        return result;
    }
}
