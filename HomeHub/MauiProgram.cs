using Microsoft.Extensions.Logging;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using HomeHub.Services;
using HomeHub.ViewModels;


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

            // Palvelut
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<DialogService>();

            // ViewModelit
            builder.Services.AddTransient<MaintenanceViewModel>();
            builder.Services.AddTransient<RenovationViewModel>();

            // Sivut
            builder.Services.AddTransient<MainPage1>();

            builder.Services.AddTransient<MaintenancePage>();
            builder.Services.AddTransient<AddingPage>();
            builder.Services.AddTransient<DetailsPage>();

            builder.Services.AddTransient<RenovationPage>();
            builder.Services.AddTransient<AddingRenovationPage>();

            builder.Services.AddSingleton<AppShell>();

            // Jos myöhemmin tulee lisää sivuja:
            // builder.Services.AddTransient<BudgetPage>(); (esimerkiksi)



#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
