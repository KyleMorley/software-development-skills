using Interfaces;

ILearningModule[] modules =
[
    new Modules.Http.Exercise()
];

foreach (var module in modules)
{
    Console.WriteLine($"--- {module.Name} ---");
    module.Run();
}
