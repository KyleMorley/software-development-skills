using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Modules.Tcp;

public sealed class TcpConnectionClient
{
    public async Task RunAsync()
    {
        var ipEndPoint = new IPEndPoint(IPAddress.Loopback, 5000);

        using TcpClient client = new();
        await client.ConnectAsync(ipEndPoint);
        await using NetworkStream stream = client.GetStream();

        var buffer = new byte[1_024];
        int received = await stream.ReadAsync(buffer);

        var message = Encoding.UTF8.GetString(buffer, 0, received);
        Console.WriteLine($"Message received on client: {message}.");
    }
}
