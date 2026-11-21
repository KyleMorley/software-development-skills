using Modules.SOLID.OCP;

namespace Development.Tests;

public class RenewalProcessorTests
{
    private readonly IEnumerable<ISubscriptionPolicy> Policies =
    [
        new BasicSubscription(),
        new PremiumSubscription()
    ];

    private CostingService? CostingService ;
    private readonly RenewalStore RenewalStore = new();
    private readonly EmailGateway EmailGateway = new();

    [Fact]
    public void Renew_SuccessScenario_ShouldReturnExpectedString()
    {
        // Arrange
        CostingService = new(Policies);
        var sub = new Subscription("S-101", "Ava", "Basic", 20m, true);
        var service = new RenewalProcessor(CostingService, RenewalStore, EmailGateway);
        var expectedResult = "Renewed: S-101, charged $20.00";

        // Act
        var actualResult = service.Renew(sub);

        // Assert
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact]
    public void Renew_MissingCustomer_ShouldReturnRejectionString()
    {
        // Arrange
        CostingService = new(Policies);
        var sub = new Subscription("S-101", null!, "Basic", 20m, true);
        var service = new RenewalProcessor(CostingService, RenewalStore, EmailGateway);
        var expectedResult = "Rejected: missing customer";

        // Act
        var actualResult = service.Renew(sub);

        // Assert
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact]
    public void Renew_MissingPaymentMethod_ShouldReturnRejectionString()
    {
        // Arrange
        CostingService = new(Policies);
        var sub = new Subscription("S-101", "Ben", "Basic", 20m, false);
        var service = new RenewalProcessor(CostingService, RenewalStore, EmailGateway);
        var expectedResult = "Declined: S-101";

        // Act
        var actualResult = service.Renew(sub);

        // Assert
        Assert.Equal(expectedResult, actualResult);
    }
}