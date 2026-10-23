using HomeMaintenanceApp.Services;
using HomeMaintenanceApp.Models;
using System.Threading.Tasks;

namespace HomeMaintenanceApp
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _db;


        //// Parametriton konstruktorin XAML:lle
        //public MainPage()
        //{
        //    InitializeComponent();
        //    _db = new DatabaseService(); // Luo palvelu täällä, jos DI ei käytössä
        //}

        public MainPage(DatabaseService db)
        {
            InitializeComponent();
            _db = db;
            
        }

        // TÄMÄ METODI KUTSUTAAN, KUN SIVU AVAUTUU
        protected override async void OnAppearing() 
        {
            base.OnAppearing();

            try
            {
                var items = await _db.GetMaintenanceItemsAsync(); // Hakee kaikki MaintenanceItem-objektit tietokannasta asynkronisesti ja tallentaa ne items-muuttujaan.
                maintenanceList.ItemsSource = items; 
            }
            catch (Exception ex)
            {
                await DisplayAlert("Virhe", $"Tietojen haku epäonnistui: {ex.Message}", "OK");
            }
        }


         // NAPPI, JOLLA SIIRRYTÄÄN UUDEN HUOLLON LISÄÄMISSIVULLE:
        private async void addItemBtn_Clicked(object sender, EventArgs e)
        {
            var addingPage = new AddingPage(this); // luodaan uusi AddingPage-olio, joka on uusi sivu, jolle siirrytään
            await Navigation.PushModalAsync(addingPage);// siirrytään AddingPage-sivulle modaalisena (eli se avautuu nykyisen sivun päälle)
        }

        public async Task AddItem(MaintenanceItem item) // Tämä metodi on julkinen, jotta AddingPage voi kutsua sitä, kun uusi huolto on luotu
        {
            await _db.AddMaintenanceItemAsync(item);
            maintenanceList.ItemsSource = await _db.GetMaintenanceItemsAsync();
        }


        //// NAPPI, JOLLA MUOKATAAN OLEMASSA OLEVAA HUOLTOA:
        //private async void updateItemBtn_Clicked(object sender, EventArgs e)
        //{
        //    var button = sender as Button;
        //    if (button == null)
        //        return;

        //    var itemToEdit = button.BindingContext as MaintenanceItem;
        //    if (itemToEdit == null)
        //        return;

        //    // Esimerkki: Päivitetään vain Title-kenttä
        //    itemToEdit.Title += " (Muokattu)";
        //    await _db.UpdateMaintenanceItemAsync(itemToEdit); 

        //    // Päivitä CollectionView
        //    var items = await _db.GetMaintenanceItemsAsync();
        //    maintenanceList.ItemsSource = items;

        //}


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
            maintenanceList.ItemsSource = await _db.GetMaintenanceItemsAsync();
        }
    }

}
