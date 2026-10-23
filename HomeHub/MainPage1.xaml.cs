namespace HomeHub;

public partial class MainPage1 : ContentPage
{
    public MainPage1()
    {
        InitializeComponent();
    }

    private async void OpenMaintenance_Clicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync("//MaintenancePage");
    }
}