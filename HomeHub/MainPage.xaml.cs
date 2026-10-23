using HomeHub.Services;
using HomeHub.Models;
using System.Threading.Tasks;
using HomeHub.ViewModels;

namespace HomeHub
{
    public partial class MainPage : ContentPage
    {
        private readonly MaintenanceViewModel _viewModel;

        private readonly DatabaseService _db;


        // Konstruktorissa otetaan vastaan DatabaseService-olio ja MaintenanceViewModel-olio, jotka alustetaan _db- ja _viewModel-kenttiin. BindingContext asetetaan _viewModel:iin, jotta XAML-sidonnat toimivat.
        public MainPage(DatabaseService db, MaintenanceViewModel viewModel)
        {
            InitializeComponent();

            _db = db;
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
                await DisplayAlert(
                    "Virhe",
                    $"Tietojen haku epäonnistui: {ex.Message}",
                    "OK");
            }
        }


        // NAPPI, JOLLA SIIRRYTÄÄN UUDEN HUOLLON LISÄÄMISSIVULLE:
        private async void addItemBtn_Clicked(object sender, EventArgs e)
        {
            var addingPage = new AddingPage(this); // luodaan uusi AddingPage-olio, joka on uusi sivu, jolle siirrytään
            await Navigation.PushModalAsync(addingPage);// siirrytään AddingPage-sivulle modaalisena (eli se avautuu nykyisen sivun päälle)
        }

        public async Task AddItem(MaintenanceItem item)
        {
            await _db.AddMaintenanceItemAsync(item);
            await _viewModel.LoadMaintenanceItemsAsync();
        }



        // HUOLON YKSITYISKOHTIEN NÄYTTÄMINEN KLIKATTAESSA HUOLTOA (KORTTIA):
        private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e) 
        {
            var frame = sender as Frame;
            var item = frame.BindingContext as MaintenanceItem;

            if (item == null)
                return;

            var detailsPage = new DetailsPage(item);
            await Navigation.PushModalAsync(detailsPage);
        }


        // NAPPI, JOLLA POISTETAAN OLEMASSA OLEVA HUOLTO:
        private async void deleteItemBtn_Clicked(object sender, EventArgs e) 
        {
            var button = sender as Button;
            if (button == null)
                return;

            var itemToDelete = button.BindingContext as MaintenanceItem;
            if (itemToDelete == null)
                return;

            await _db.DeleteMaintenanceItemAsync(itemToDelete);
            await _viewModel.LoadMaintenanceItemsAsync();
        }
    }

}
