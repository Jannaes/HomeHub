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
            //Title = "Kodin kansio",
            Route = "MainPage",
            Content = services.GetRequiredService<MainPage1>()
        });


        // Muut sivut avataan etusivun korteista

        // Reitit sivuille, jotta voidaan navigoida niihin Shellin kautta:

        //HUOLLOT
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


        //REMONTIT
        Routing.RegisterRoute(
            nameof(RenovationPage),
            typeof(RenovationPage));

        //Remontin lisääminen
        Routing.RegisterRoute(
            nameof(AddingRenovationPage),
            typeof(AddingRenovationPage));

        //Remontin tiedot (id)
        Routing.RegisterRoute(
            nameof(RenovationDetailsPage),
            typeof(RenovationDetailsPage));

        //LAITTEET
        Routing.RegisterRoute(
            nameof(DevicePage),
            typeof(DevicePage));

        Routing.RegisterRoute(
            nameof(AddingDevicePage),
            typeof(AddingDevicePage));

        Routing.RegisterRoute(
            nameof(DeviceDetailsPage),
            typeof(DeviceDetailsPage));

    }
}
