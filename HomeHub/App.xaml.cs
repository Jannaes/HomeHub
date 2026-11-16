using Microsoft.Extensions.DependencyInjection;

namespace HomeHub
{
    public partial class App : Application
    {
        private readonly IServiceProvider _services;

        public App(IServiceProvider services)
        {
            // Ladataan ensin App.xaml:n värit ja tyylit.
            InitializeComponent();

            // Tallennetaan palveluntarjoaja myöhempää käyttöä varten.
            _services = services;
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            // Luodaan AppShell vasta resurssien lataamisen jälkeen.
            var appShell = _services.GetRequiredService<AppShell>();

            return new Window(appShell);
        }
    }
}
