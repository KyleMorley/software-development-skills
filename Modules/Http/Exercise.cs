using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client - Albums";

    public void Run()
    {
        Console.WriteLine("Implement and demonstrate the album API client.");
    }
}

public sealed record Album(int UserId, int Id, string Title);
public sealed record CreateAlbum(int UserId, string Title);

public sealed class AlbumApiClient
{
    public AlbumApiClient(HttpClient httpClient)
    {
        // TODO
    }

    public Task<IReadOnlyList<Album>> GetAlbumsAsync(
        int userId, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<Album> CreateAlbumAsync(
        CreateAlbum album, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
