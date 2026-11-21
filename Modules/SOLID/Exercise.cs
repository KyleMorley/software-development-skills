using Interfaces;

namespace Modules.SOLID.OCP;

public class Exercise : ILearningModule
{
    public string Name => "SOLID Refactoring: Subscription Renewals";

    private readonly IEnumerable<ISubscriptionPolicy> Policies =
    [
        new BasicSubscription(),
        new PremiumSubscription()
    ];

    private CostingService? CostingService ;
    private readonly RenewalStore RenewalStore = new();
    private readonly EmailGateway EmailGateway = new();

    public void Run()
    {
        CostingService = new(Policies);

        var renewals = new[]
        {
            new Subscription("S-101", "Ava", "Basic", 20m, true),
            new Subscription("S-102", "Noah", "Premium", 40m, true),
            new Subscription("S-103", "Mia", "Basic", 20m, false)
        };

        var processor = new RenewalProcessor(CostingService, RenewalStore, EmailGateway);
        foreach (var renewal in renewals)
            Console.WriteLine(processor.Renew(renewal));
    }
}

public record Subscription(string Id, string Customer, string Plan, decimal MonthlyPrice, bool PaymentMethodValid);

public class RenewalProcessor(ICostingService costingService, IRenewalStore renewalStore, IEmailGateway emailGateway)
{
    public string Renew(Subscription subscription)
    {
        if (string.IsNullOrWhiteSpace(subscription.Customer))
            return "Rejected: missing customer";

        if (!subscription.PaymentMethodValid)
        {
            emailGateway.Send(subscription.Customer, "Your payment method was declined.");
            return $"Declined: {subscription.Id}";
        }

        var amount = costingService.CalculateSubscriptionAmount(subscription);

        renewalStore.Save(subscription.Id, amount);
        emailGateway.Send(subscription.Customer, $"Renewed {subscription.Id} for {amount:C}");
        return $"Renewed: {subscription.Id}, charged {amount:C}";
    }
}

public interface ICostingService
{
    public decimal CalculateSubscriptionAmount(Subscription subscription);
}

public class CostingService(IEnumerable<ISubscriptionPolicy> policies) : ICostingService
{
    private readonly Dictionary<string, ISubscriptionPolicy> Subscriptions = policies.ToDictionary(p => p.Policy);

    public decimal CalculateSubscriptionAmount(Subscription subscription)
    {
        if(!Subscriptions.TryGetValue(subscription.Plan, out var plan))
        {
            throw new ArgumentException("Unknown plan");
        }

        return plan.CalculateAmount(subscription);
    }
}

public interface ISubscriptionPolicy
{
    public string Policy { get; }

    public decimal CalculateAmount(Subscription subscription);
}

public class BasicSubscription : ISubscriptionPolicy
{
    public string Policy => "Basic";

    public decimal CalculateAmount(Subscription subscription)
    {
        return subscription.MonthlyPrice;
    }
}

public class PremiumSubscription : ISubscriptionPolicy
{
    public string Policy => "Premium";

    public decimal CalculateAmount(Subscription subscription)
    {
        return subscription.MonthlyPrice * 0.9m;
    }
}

public interface IRenewalStore
{
    public void Save(string subscriptionId, decimal amount);
}

public class RenewalStore : IRenewalStore
{
    public void Save(string subscriptionId, decimal amount)
    {
        Console.WriteLine($"Stored renewal {subscriptionId}: {amount:C}");
    }
}

public interface IEmailGateway
{
    public void Send(string customer, string message);
}

public class EmailGateway : IEmailGateway
{
    public void Send(string customer, string message)
    {
        Console.WriteLine($"Email to {customer}: {message}");
    }
}

public interface IValidationService
{
    public string ValidateCustomer(string customer);

    public string ValidatePaymentMethod(string paymentMethod);
}