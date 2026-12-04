using HomeHub.Models;
using HomeHub.ViewModels;

namespace HomeHub
{
    public partial class MaintenancePage : ContentPage
    {
        
        private readonly MaintenanceViewModel _viewModel;


        // Konstruktorissa otetaan vastaan MaintenanceViewModel-olio ja alustetaan BindingContext
        public MaintenancePage(MaintenanceViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            BindingContext = _viewModel;
        }


        // TÄMÄ METODI KUTSUTAAN, KUN SIVU AVAUTUU
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                await _viewModel.LoadMaintenanceItemsAsync(); // ViewModel hakee huoltokohteet tietokannasta
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Virhe",
                    $"Tietojen haku epäonnistui: {ex.Message}",
                    "OK");
            }
        }


        // NAPPI, JOLLA SIIRRYTÄÄN UUDEN HUOLLON LISÄÄMISSIVULLE:
        private async void addItemBtn_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AddingPage)); // Navigoi AddingPage-sivulle, jossa käyttäjä voi lisätä uuden huoltokohteen
        }



        // HUOLON YKSITYISKOHTIEN NÄYTTÄMINEN KLIKATTAESSA HUOLTOA (KORTTIA):
        private async void TapGestureRecognizer_Tapped(
            object sender,
            TappedEventArgs e)
        {
            if (sender is not Border border)
                return;

            if (border.BindingContext is not MaintenanceItem item)
                return;

            await Shell.Current.GoToAsync(
                $"{nameof(DetailsPage)}?itemId={item.Id}");
        }
    }
}
