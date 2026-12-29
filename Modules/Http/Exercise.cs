using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client - Comment search";

    public void Run()
    {
        Console.WriteLine("Implement and demonstrate the comment search API client.");
    }
}

public sealed record Comment(int PostId, int Id, string Name, string Email, string Body);
public sealed record CreateComment(int PostId, string Name, string Email, string Body);

public sealed class CommentApiClient
{
    public CommentApiClient(HttpClient httpClient)
    {
        // TODO
    }

    public Task<IReadOnlyList<Comment>> GetCommentsByEmailAsync(
        string email, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<Comment> CreateCommentAsync(
        CreateComment comment, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
