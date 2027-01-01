using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Modules.Tcp;

public sealed class TcpServer
{
    public async Task RunAsync()
    {
        var ipEndPoint = new IPEndPoint(IPAddress.Loopback, 5000);
        TcpListener listener = new(ipEndPoint);

        try
        {
            listener.Start();

            using TcpClient handler = await listener.AcceptTcpClientAsync();
            await using NetworkStream stream = handler.GetStream();

            var message = "Hello from the resource.";
            var dateTimeBytes = Encoding.UTF8.GetBytes(message);
            await stream.WriteAsync(dateTimeBytes);

            Console.WriteLine($"Sent message: {message}.");
        }
        finally
        {
            listener.Stop();
        }
    }
}
