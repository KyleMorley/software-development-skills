using Interfaces;

namespace Modules.Creational;

public class Exercise : ILearningModule
{
    public string Name => "Shared print queue";

    public void Run()
    {
        var instance = PrintQueue.Instance;
        var invoices = new InvoiceService(instance);
        var shipping = new ShippingService(instance);
        var printer = new PrintStation(instance);

        invoices.PrintInvoice("INV-101");
        shipping.PrintLabel("ORD-201");
        invoices.PrintInvoice("INV-102");

        printer.ProcessPendingJobs();
    }
}

public sealed class PrintQueue
{
    private static PrintQueue? _instance;
    private readonly Queue<string> _jobs = new();
    private readonly Lock _gate = new();
    private static readonly Lock _instancecGate = new();

    public static PrintQueue Instance
    {
        get
        {
            lock (_instancecGate)
            {
                _instance ??= new PrintQueue();
                return _instance;
            }
        }
    }

    private PrintQueue()
    {
        Console.WriteLine("Print queue initialised");
    }

    public void Enqueue(string document)
    {
        lock (_gate)
        {
            _jobs.Enqueue(document);
        }
    }

    public bool TryDequeue(out string? document)
    {
        lock (_gate)
        {
            return _jobs.TryDequeue(out document);
        }
    }
}

public class InvoiceService(PrintQueue printQueue)
{
    private readonly PrintQueue _queue = printQueue;

    public void PrintInvoice(string invoiceNumber)
    {
        _queue.Enqueue($"Invoice: {invoiceNumber}");
    }
}

public class ShippingService(PrintQueue printQueue)
{
    private readonly PrintQueue _queue = printQueue;

    public void PrintLabel(string orderNumber)
    {
        _queue.Enqueue($"Shipping label: {orderNumber}");
    }
}

public class PrintStation(PrintQueue printQueue)
{
    private readonly PrintQueue _queue = printQueue;

    public void ProcessPendingJobs()
    {
        while (_queue.TryDequeue(out var document))
        {
            Console.WriteLine($"Printed: {document}");
        }
    }
}
