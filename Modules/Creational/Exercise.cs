using Interfaces;

namespace Modules.Creational;

public class Exercise : ILearningModule
{
    public string Name => "Shared print queue";

    public void Run()
    {
        var invoices = new InvoiceService();
        var shipping = new ShippingService();
        var printer = new PrintStation();

        invoices.PrintInvoice("INV-101");
        shipping.PrintLabel("ORD-201");
        invoices.PrintInvoice("INV-102");

        printer.ProcessPendingJobs();
    }
}

public sealed class PrintQueue
{
    private readonly Queue<string> _jobs = new();
    private readonly object _gate = new();

    public PrintQueue()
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

public class InvoiceService
{
    private readonly PrintQueue _queue = new();

    public void PrintInvoice(string invoiceNumber)
    {
        _queue.Enqueue($"Invoice: {invoiceNumber}");
    }
}

public class ShippingService
{
    private readonly PrintQueue _queue = new();

    public void PrintLabel(string orderNumber)
    {
        _queue.Enqueue($"Shipping label: {orderNumber}");
    }
}

public class PrintStation
{
    private readonly PrintQueue _queue = new();

    public void ProcessPendingJobs()
    {
        while (_queue.TryDequeue(out var document))
        {
            Console.WriteLine($"Printed: {document}");
        }
    }
}
