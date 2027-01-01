using Interfaces;

ILearningModule[] modules =
[
    new Modules.Tcp.Exercise()
];

foreach (var module in modules)
{
    Console.WriteLine($"--- {module.Name} ---");
    module.Run();
}
