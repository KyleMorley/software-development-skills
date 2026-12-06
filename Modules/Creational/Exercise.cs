using System.ComponentModel.DataAnnotations;
using Interfaces;

namespace Modules.Creational;

public class Exercise : ILearningModule
{
    public string Name => "Application feature settings";

    public void Run()
    {
        var settings = FeatureSettings.Instance;
        var admin = new AdminService(settings);
        var checkout = new CheckoutService(settings);

        Console.WriteLine($"Before update: {checkout.GetCheckoutMode()}");

        admin.EnableExpressCheckout();

        Console.WriteLine($"After update: {checkout.GetCheckoutMode()}");
        Console.WriteLine($"New consumer: {new CheckoutService(settings).GetCheckoutMode()}");

        admin.DisableExpressCheckout();

        Console.WriteLine($"After disabling: {checkout.GetCheckoutMode()}");
    }
}

public interface IFeatureSettings
{
    public bool IsExpressCheckoutEnabled();
    public void SetExpressCheckout(bool enabled);

}

public sealed class FeatureSettings : IFeatureSettings
{
    private readonly Lock _gate = new();
    private readonly static Lock _entryGate = new();

    private static FeatureSettings? _instance;

    public static FeatureSettings Instance
    {
        get
        {
            lock(_entryGate)
            {
                _instance ??= new FeatureSettings();
                return _instance;
            }
        }
    }

    private bool _expressCheckoutEnabled;

    private FeatureSettings()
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

public class AdminService(IFeatureSettings featureSettings)
{
    private readonly IFeatureSettings _settings = featureSettings;

    public void EnableExpressCheckout()
    {
        _settings.SetExpressCheckout(true);
    }

    public void DisableExpressCheckout()
    {
        _settings.SetExpressCheckout(false);
    }
}

public class CheckoutService(IFeatureSettings featureSettings)
{
    private readonly IFeatureSettings _settings = featureSettings;

    public string GetCheckoutMode()
    {
        return _settings.IsExpressCheckoutEnabled() ? "Express" : "Standard";
    }
}
