using Interfaces;

namespace Modules.Creational;

public class Exercise : ILearningModule
{
    public string Name => "Background job registration";

    public void Run()
    {
        var imports = new ImportService();
        var exports = new ExportService();

        var jobs = new[]
        {
            imports.Register("customers.csv"),
            exports.Register("monthly-report.csv"),
            imports.Register("products.csv"),
            new ExportService().Register("inventory.csv")
        };

        foreach (var job in jobs)
        {
            Console.WriteLine($"Job {job.Id}: {job.Description}");
        }

        Console.WriteLine($"Unique job IDs: {jobs.Select(job => job.Id).Distinct().Count()}/{jobs.Length}");
    }
}

public sealed record BackgroundJob(long Id, string Description);

public sealed class JobNumberAllocator
{
    private long _lastIssued;

    public JobNumberAllocator()
    {
        Console.WriteLine("Job number allocator initialised");
    }

    public long Next()
    {
        return Interlocked.Increment(ref _lastIssued);
    }
}

public class ImportService
{
    private readonly JobNumberAllocator _allocator = new();

    public BackgroundJob Register(string fileName)
    {
        return new BackgroundJob(_allocator.Next(), $"Import {fileName}");
    }
}

public class ExportService
{
    private readonly JobNumberAllocator _allocator = new();

    public BackgroundJob Register(string fileName)
    {
        return new BackgroundJob(_allocator.Next(), $"Export {fileName}");
    }
}
