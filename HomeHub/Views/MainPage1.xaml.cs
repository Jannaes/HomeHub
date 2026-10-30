namespace HomeHub;

public partial class MainPage1 : ContentPage
{

    public MainPage1()
    {
        InitializeComponent();

    }


    // Siirryt‰‰n huoltoihin
    private async void OpenMaintenance_Tapped(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(MaintenancePage));
    }

    // Siirryt‰‰n remontteihin
    private async void OpenRenovations_Tapped(
    object sender,
    TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RenovationPage));
    }

    // Siirryt‰‰n laitteisiin
    private async void OpenDevices_Tapped(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DevicePage));
    }

    // Siirryt‰‰n asiakirjoihin
    private async void OpenDocuments_Tapped(
        object sender,
        TappedEventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DocumentPage));
    }
}