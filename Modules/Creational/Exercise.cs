using Interfaces;

namespace Modules.Creational;

public class Exercise : ILearningModule
{
    public string Name => "Background job registration";

    public void Run()
    {
        var allocator = JobNumberAllocator.Instance;
        var imports = new ImportService(allocator);
        var exports = new ExportService(allocator);

        var jobs = new[]
        {
            imports.Register("customers.csv"),
            exports.Register("monthly-report.csv"),
            imports.Register("products.csv"),
            new ExportService(allocator).Register("inventory.csv")
        };

        foreach (var job in jobs)
        {
            Console.WriteLine($"Job {job.Id}: {job.Description}");
        }

        Console.WriteLine($"Unique job IDs: {jobs.Select(job => job.Id).Distinct().Count()}/{jobs.Length}");
    }
}

public sealed record BackgroundJob(long Id, string Description);

public interface IJobNumberAllocator
{
    public long Next();
}

public sealed class JobNumberAllocator : IJobNumberAllocator
{
    private static JobNumberAllocator? _instance;
    private readonly static Lock _gate = new();
    private long _lastIssued;

    public static JobNumberAllocator Instance
    {
        get
        {
            lock(_gate)
            {
                _instance ??= new JobNumberAllocator();
                return _instance;
            }
        }
    }

    public JobNumberAllocator()
    {
        Console.WriteLine("Job number allocator initialised");
    }

    public long Next()
    {
        return Interlocked.Increment(ref _lastIssued);
    }
}

public class ImportService(IJobNumberAllocator allocator)
{
    private readonly IJobNumberAllocator _allocator = allocator;

    public BackgroundJob Register(string fileName)
    {
        return new BackgroundJob(_allocator.Next(), $"Import {fileName}");
    }
}

public class ExportService(IJobNumberAllocator allocator)
{
    private readonly IJobNumberAllocator _allocator = allocator;

    public BackgroundJob Register(string fileName)
    {
        return new BackgroundJob(_allocator.Next(), $"Export {fileName}");
    }
}
