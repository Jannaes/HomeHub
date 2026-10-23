using Microsoft.Maui.Controls;
using System;


namespace HomeMaintenanceApp

{
    public partial class AppShell : Shell
    {
        public AppShell(IServiceProvider services)
        {
            InitializeComponent();

            // Luodaan MainPage DI:n kautta
            var mainPage = services.GetRequiredService(typeof(MainPage)) as MainPage;


            Items.Add(new ShellContent
            {
                Title = "Kodin huollot",
                Content = mainPage,
                Route = "MainPage"
            });

            // Myöhemmin voi lisätä lisää välilehtiä:
            // Items.Add(new ShellContent { Title = "Budjetti", Content = budgetPage }); (esimerkiksi)
        }
    }
}
