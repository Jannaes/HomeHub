using HomeHub.ViewModels;

namespace HomeHub;

public partial class MainPage1 : ContentPage
{
    private readonly HomeViewModel _viewModel;

    public MainPage1(HomeViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    // P‰ivitet‰‰n tilastot aina, kun etusivu tulee n‰kyviin
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await _viewModel.LoadStatisticsAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Virhe",
                $"Huoltotilastojen lataaminen ep‰onnistui: {ex.Message}",
                "OK");
        }
    }

    // Siirryt‰‰n huoltoihin
    private async void OpenMaintenance_Clicked(
        object sender,
        EventArgs e)
    {
        await Shell.Current.GoToAsync("//MaintenancePage");
    }
}