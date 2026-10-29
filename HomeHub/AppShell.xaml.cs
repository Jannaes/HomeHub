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

        // Rekisteröidään reitit sivuille, jotta voidaan navigoida niihin Shellin kautta

        //Huollot
        Routing.RegisterRoute(
            nameof(MaintenancePage),
            typeof(MaintenancePage));

        // Huollon lisääminen
        Routing.RegisterRoute(
            nameof(AddingPage),
            typeof(AddingPage));

        // Huollon tiedot (id)
        Routing.RegisterRoute(
            nameof(DetailsPage),
            typeof(DetailsPage));

        //Remontit
        Routing.RegisterRoute(
            nameof(RenovationPage),
            typeof(RenovationPage));

        //Remontin lisääminen
        Routing.RegisterRoute(
            nameof(RenovationPage),
            typeof(RenovationPage));
    }
}
