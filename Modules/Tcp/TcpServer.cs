using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Modules.Tcp;

public sealed class TcpServer
{
    public async Task RunAsync()
    {
        var ipEndpoint = new IPEndPoint(IPAddress.Loopback, 5000);
        TcpListener listener = new(ipEndpoint);

        try
        {
            listener.Start();

            using TcpClient handler = await listener.AcceptTcpClientAsync();
            await using NetworkStream stream = handler.GetStream();

            var message = "Connected to the TCP server.";
            var messageBytes = Encoding.UTF8.GetBytes(message);
            await stream.WriteAsync(messageBytes);
        }
        finally
        {
            listener.Stop();
        }
    }
}
