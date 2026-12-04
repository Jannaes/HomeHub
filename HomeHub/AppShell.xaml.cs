using Microsoft.Extensions.DependencyInjection;
using HomeHub.Views;

namespace HomeHub;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        // Poistetaan sivupalkki, jotta sovellus avautuu suoraan etusivulle
        //FlyoutBehavior = FlyoutBehavior.Disabled;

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

        // Laitteen lisääminen
        Routing.RegisterRoute(
            nameof(AddingDevicePage),
            typeof(AddingDevicePage));

        // Laitteen tiedot (id)
        Routing.RegisterRoute(
            nameof(DeviceDetailsPage),
            typeof(DeviceDetailsPage));

        //ASIAKIRJAT
        Routing.RegisterRoute(
            nameof(DocumentPage),
            typeof(DocumentPage));

        // Asiakirjan lisääminen
        Routing.RegisterRoute(
            nameof(AddingDocumentPage),
            typeof(AddingDocumentPage));

        // Asiakirjan tiedot (id)
        Routing.RegisterRoute(
            nameof(DocumentDetailsPage),
            typeof(DocumentDetailsPage));

        // KODIN TIEDOT
        Routing.RegisterRoute(
            nameof(HomeDetailsPage),
            typeof(HomeDetailsPage));

        // MUISTUTUKSET
        Routing.RegisterRoute(
            nameof(RemindersPage),
            typeof(RemindersPage));

        // ASETUKSET
        Routing.RegisterRoute(
            nameof(SettingsPage),
            typeof(SettingsPage));

    }
}
