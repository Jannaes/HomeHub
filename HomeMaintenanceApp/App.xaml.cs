using HomeMaintenanceApp.Services;

namespace HomeMaintenanceApp

{
    public partial class App : Application
    {
        public App(AppShell appShell)
        {
            InitializeComponent();

            //MainPage = new MainPage(new DatabaseService()); = vaihtoehto AppShellille, jos halutaan suoraan MainPage auki ilman navigointia AppShellin kautta.

            MainPage = appShell; // Asetetaan MainPage AppShelliksi, joka sisältää navigointirakenteen ja välilehdet. AppShellin kautta päästään MainPageen ja mahdollisiin muihin sivuihin.
        }
    }
}
