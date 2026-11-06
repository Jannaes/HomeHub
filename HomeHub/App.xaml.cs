namespace HomeHub

{
    public partial class App : Application
    {
        private readonly AppShell _appShell;

        public App(AppShell appShell)
        {
            InitializeComponent();

            // Tallennetaan DI:n kautta saatu AppShell.
            _appShell = appShell;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // AppShell sisältää sovelluksen navigoinnin ja välilehdet.
            return new Window(_appShell);
        }
    }
}
