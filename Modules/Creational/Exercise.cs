using Interfaces;

namespace Modules.Creational;

public class Exercise : ILearningModule
{
    public string Name => "Application feature settings";

    public void Run()
    {
        var admin = new AdminService();
        var checkout = new CheckoutService();

        Console.WriteLine($"Before update: {checkout.GetCheckoutMode()}");

        admin.EnableExpressCheckout();

        Console.WriteLine($"After update: {checkout.GetCheckoutMode()}");
        Console.WriteLine($"New consumer: {new CheckoutService().GetCheckoutMode()}");

        admin.DisableExpressCheckout();

        Console.WriteLine($"After disabling: {checkout.GetCheckoutMode()}");
    }
}

public sealed class FeatureSettings
{
    private readonly object _gate = new();
    private bool _expressCheckoutEnabled;

    public FeatureSettings()
    {
        Console.WriteLine("Feature settings initialised");
    }

    public bool IsExpressCheckoutEnabled()
    {
        lock (_gate)
        {
            return _expressCheckoutEnabled;
        }
    }

    public void SetExpressCheckout(bool enabled)
    {
        lock (_gate)
        {
            _expressCheckoutEnabled = enabled;
        }
    }
}

public class AdminService
{
    private readonly FeatureSettings _settings = new();

    public void EnableExpressCheckout()
    {
        _settings.SetExpressCheckout(true);
    }

    public void DisableExpressCheckout()
    {
        _settings.SetExpressCheckout(false);
    }
}

public class CheckoutService
{
    private readonly FeatureSettings _settings = new();

    public string GetCheckoutMode()
    {
        return _settings.IsExpressCheckoutEnabled() ? "Express" : "Standard";
    }
}
