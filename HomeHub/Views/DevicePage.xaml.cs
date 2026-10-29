using HomeHub.ViewModels;
using HomeHub.Models;

namespace HomeHub;

public partial class DevicePage : ContentPage
{
    private readonly DeviceViewModel _viewModel;


    // Konstruktorissa otetaan vastaan DeviceViewModel ja asetetaan BindingContext
    public DevicePage(DeviceViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    // Ladataan remontit, kun sivu tulee n‰kyviin
    protected override async void OnAppearing()
    {
        base.OnAppearing();

            await _viewModel.LoadDevicesAsync();

    }

    // Nappi, joka vie uuden laitteen lis‰‰miseen
    private async void AddDevice_Clicked(
    object sender,
    EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddingDevicePage));
    }


    // Laitteen valinta vie laitteen yksityiskohtiin korttia klikkaamalla
    private async void Device_Tapped(
    object sender,
    TappedEventArgs e)
    {
        if (sender is not Border border)
            return;

        if (border.BindingContext is not DeviceItem item)
            return;

        await Shell.Current.GoToAsync(
            $"{nameof(DeviceDetailsPage)}?itemId={item.Id}");
    }
}