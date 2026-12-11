using HomeHub.ViewModels;
using HomeHub.Models;

namespace HomeHub;

public partial class DevicePage : ContentPage
{
    private readonly DeviceViewModel _viewModel;


    // Konstruktorissa otetaan vastaan DeviceViewModel ja asetetaan BindingContext
    public DevicePage(DeviceViewModel viewModel)
    {
        // Alustetaan komponentit (XAML)
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    // Ladataan laitteet, kun sivu tulee n‰kyviin
    protected override async void OnAppearing()
    {
        base.OnAppearing();

            await _viewModel.LoadDevicesAsync();
    }

    // Nappi, joka vie uuden laitteen lis‰‰miseen
    private async void AddDevice_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddingDevicePage));
    }


    // Laitteen valinta vie laitteen yksityiskohtiin korttia klikkaamalla
    private async void Device_Tapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not DeviceItem device)
        {
            System.Diagnostics.Debug.WriteLine(
                "Device_Tapped: Laitteen tietoja ei saatu.");
            return;
        }

        System.Diagnostics.Debug.WriteLine(
            $"Device_Tapped: Avataan laite {device.Id}");

        try
        {
            // Navigoidaan laitteen tietosivulle, v‰litet‰‰n laitteen Id
            await Shell.Current.GoToAsync(
                $"{nameof(DeviceDetailsPage)}?itemId={device.Id}");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Laitteen tietosivun avaaminen ep‰onnistui: {ex.Message}",
                "OK");
        }
    }
}