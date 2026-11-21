using Interfaces;

namespace Modules.SOLID.OCP;

public class Exercise : ILearningModule
{
    public string Name => "SOLID Refactoring: Subscription Renewals";

    public void Run()
    {
        var renewals = new[]
        {
            new Subscription("S-101", "Ava", "Basic", 20m, true),
            new Subscription("S-102", "Noah", "Premium", 40m, true),
            new Subscription("S-103", "Mia", "Basic", 20m, false)
        };

        var processor = new RenewalProcessor();
        foreach (var renewal in renewals)
            Console.WriteLine(processor.Renew(renewal));
    }
}

public record Subscription(string Id, string Customer, string Plan, decimal MonthlyPrice, bool PaymentMethodValid);

public class RenewalProcessor
{
    private readonly RenewalStore _store = new();
    private readonly EmailGateway _email = new();

    public string Renew(Subscription subscription)
    {
        if (string.IsNullOrWhiteSpace(subscription.Customer))
            return "Rejected: missing customer";

        if (!subscription.PaymentMethodValid)
        {
            _email.Send(subscription.Customer, "Your payment method was declined.");
            return $"Declined: {subscription.Id}";
        }

        decimal amount;
        if (subscription.Plan == "Basic")
            amount = subscription.MonthlyPrice;
        else if (subscription.Plan == "Premium")
            amount = subscription.MonthlyPrice * 0.9m;
        else
            throw new ArgumentException("Unknown plan");

        _store.Save(subscription.Id, amount);
        _email.Send(subscription.Customer, $"Renewed {subscription.Id} for {amount:C}");
        return $"Renewed: {subscription.Id}, charged {amount:C}";
    }
}

public class RenewalStore
{
    public void Save(string subscriptionId, decimal amount)
    {
        Console.WriteLine($"Stored renewal {subscriptionId}: {amount:C}");
    }
}

public class EmailGateway
{
    public void Send(string customer, string message)
    {
        Console.WriteLine($"Email to {customer}: {message}");
    }
}
