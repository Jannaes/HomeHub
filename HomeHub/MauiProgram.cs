using Microsoft.Extensions.Logging;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using HomeHub.Services;
using HomeHub.ViewModels;
using HomeHub.Views;


namespace HomeHub
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // PALVELUT/SERVICES:
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<DialogService>();
            builder.Services.AddSingleton<BackupService>();

            // VIEWMODELIT:
            builder.Services.AddTransient<MaintenanceViewModel>();
            builder.Services.AddTransient<RenovationViewModel>();
            builder.Services.AddTransient<DeviceViewModel>();
            builder.Services.AddTransient<DocumentViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();

            // SIVUT/VIEWS:
            //Etusivu
            builder.Services.AddTransient<MainPage1>();

            //Huoltosivut
            builder.Services.AddTransient<MaintenancePage>();
            builder.Services.AddTransient<AddingPage>();
            builder.Services.AddTransient<DetailsPage>();

            //Remonttisivut
            builder.Services.AddTransient<RenovationPage>();
            builder.Services.AddTransient<AddingRenovationPage>();
            builder.Services.AddTransient<RenovationDetailsPage>();

            //Laitesivut
            builder.Services.AddTransient<DevicePage>();
            builder.Services.AddTransient<AddingDevicePage>();
            builder.Services.AddTransient<DeviceDetailsPage>();

            //Asiakirjasivut
            builder.Services.AddTransient<DocumentPage>();
            builder.Services.AddTransient<AddingDocumentPage>();
            builder.Services.AddTransient<DocumentDetailsPage>();

            //Kodin tiedot
            builder.Services.AddTransient<HomeDetailsPage>();

            // Muistutussivu
            builder.Services.AddTransient<RemindersPage>();

            // Asetussivu
            builder.Services.AddTransient<SettingsPage>();



            // AppShell (sisältää navigointirakenteen)
            builder.Services.AddSingleton<AppShell>();




#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
