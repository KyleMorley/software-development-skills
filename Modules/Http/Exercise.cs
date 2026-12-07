using System.Text.Json;
using Interfaces;

namespace Modules.Http;

public sealed class Exercise : ILearningModule
{
    public string Name => "Custom HTTP client - Albums";

    private readonly static HttpClient _client = new()
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com")
    };

    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    public static async Task RunAsync()
    {
        var albumClient = new AlbumApiClient(_client);
        var albums = await albumClient.GetAlbumsAsync(1);
        foreach(var album in albums)
        {
            Console.WriteLine($"Album: {album.Title}");
            Console.WriteLine();
        }

        var newAlbum = await albumClient.CreateAlbumAsync(new(1, "Hello World!"));
        Console.WriteLine(newAlbum.Title);
    }
}

public sealed record Album(int UserId, int Id, string Title);
public sealed record CreateAlbum(int UserId, string Title);

public sealed class AlbumApiClient(HttpClient httpClient)
{
    private readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IReadOnlyList<Album>> GetAlbumsAsync(
        int userId, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"albums?userId={userId}");
        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        using var content = await response.Content.ReadAsStreamAsync(cancellationToken);

        var albums = JsonSerializer.Deserialize<IReadOnlyList<Album>>(content, _options)
            ?? throw new Exception("Could not deserialize the api response.");

        return albums;
    }

    public async Task<Album> CreateAlbumAsync(
        CreateAlbum album, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(album, _options);
        using var request = new HttpRequestMessage(HttpMethod.Post, "albums")
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        };

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        
        using var content = await response.Content.ReadAsStreamAsync(cancellationToken);

        var result = JsonSerializer.Deserialize<Album>(content, _options)
            ?? throw new Exception("Could not deserialize the api response.");

        return result;
    }
}
