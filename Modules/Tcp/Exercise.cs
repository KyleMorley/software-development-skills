using Interfaces;

namespace Modules.Tcp;

public sealed class Exercise : ILearningModule
{
    public string Name => "TCP client/server communication";

    public void Run() => RunAsync().GetAwaiter().GetResult();

    public async Task RunAsync()
    {
        Console.Write("Run as server or client? ");
        var role = Console.ReadLine()?.Trim().ToLowerInvariant();

        switch (role)
        {
            case "server":
                await new TcpServer().RunAsync();
                break;
            case "client":
                await new TcpConnectionClient().RunAsync();
                break;
            default:
                Console.WriteLine("Enter server or client.");
                break;
        }
    }
}
