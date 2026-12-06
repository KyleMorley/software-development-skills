using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client - Blog posts";

    public void Run()
    {
        Console.WriteLine("Implement and demonstrate the blog post API client.");
    }
}

public sealed record Post(int UserId, int Id, string Title, string Body);
public sealed record CreatePost(int UserId, string Title, string Body);

public sealed class PostApiClient
{
    public PostApiClient(HttpClient httpClient)
    {
        // TODO
    }

    public Task<IReadOnlyList<Post>> GetPostsAsync(
        int userId, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<Post> CreatePostAsync(
        CreatePost post, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
