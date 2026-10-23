using Microsoft.Extensions.DependencyInjection;

namespace HomeHub;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        FlyoutBehavior = FlyoutBehavior.Disabled;

        // Etusivu on sovelluksen ainoa pääsivu
        Items.Add(new ShellContent
        {
            Title = "Kodin kansio",
            Route = "MainPage",
            Content = services.GetRequiredService<MainPage1>()
        });

        // Muut sivut avataan etusivun korteista
        Routing.RegisterRoute(
            nameof(MaintenancePage),
            typeof(MaintenancePage));

        Routing.RegisterRoute(
            nameof(RenovationPage),
            typeof(RenovationPage));
    }
}
