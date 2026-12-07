using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client - Photos";

    public void Run()
    {
        Console.WriteLine("Implement and demonstrate the photo API client.");
    }
}

public sealed record Photo(int AlbumId, int Id, string Title, string Url, string ThumbnailUrl);
public sealed record CreatePhoto(int AlbumId, string Title, string Url, string ThumbnailUrl);

public sealed class PhotoApiClient
{
    public PhotoApiClient(HttpClient httpClient)
    {
        // TODO
    }

    public Task<IReadOnlyList<Photo>> GetPhotosAsync(
        int albumId, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();

    public Task<Photo> CreatePhotoAsync(
        CreatePhoto photo, CancellationToken cancellationToken = default)
        => throw new NotImplementedException();
}
