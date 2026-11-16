using HomeHub.ViewModels;
using HomeHub.Models;

namespace HomeHub;

public partial class RenovationPage : ContentPage
{
    private readonly RenovationViewModel _viewModel;


    // Konstruktorissa otetaan vastaan RenovationViewModel ja asetetaan BindingContext
    public RenovationPage(RenovationViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    // Ladataan remontit, kun sivu tulee n‰kyviin
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await _viewModel.LoadRenovationItemsAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Remonttien lataaminen ep‰onnistui: {ex.Message}",
                "OK");
        }
    }

    // Nappi, joka vie uuden remontin lis‰‰miseen
    private async void AddRenovation_Clicked(
    object sender,
    EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddingRenovationPage));
    }


    // Remontin valinta vie remontin yksityiskohtiin korttia klikkaamalla
    private async void Renovation_Tapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not RenovationItem item)
        {
            System.Diagnostics.Debug.WriteLine(
                "Renovation_Tapped: Remontin tietoja ei saatu.");
            return;
        }

        System.Diagnostics.Debug.WriteLine(
            $"Renovation_Tapped: Avataan remontti {item.Id}");

        try
        {
            await Shell.Current.GoToAsync(
                $"{nameof(RenovationDetailsPage)}?itemId={item.Id}");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Remontin tietosivun avaaminen ep‰onnistui: {ex.Message}",
                "OK");
        }
    }

}