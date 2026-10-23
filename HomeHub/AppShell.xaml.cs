using Microsoft.Extensions.DependencyInjection;

namespace HomeHub;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        FlyoutBehavior = FlyoutBehavior.Disabled;

        var tabs = new TabBar();

        tabs.Items.Add(new ShellContent
        {
            Title = "Etusivu",
            Route = "MainPage",
            Content = services.GetRequiredService<MainPage1>()
        });

        tabs.Items.Add(new ShellContent
        {
            Title = "Huollot",
            Route = "MaintenancePage",
            Content = services.GetRequiredService<MaintenancePage>()
        });

        Items.Add(tabs);
    }
}
