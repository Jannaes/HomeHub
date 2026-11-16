using CommunityToolkit.Mvvm.ComponentModel;
using HomeHub.Services;
using HomeHub.Models;
using HomeHub.ViewModels;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;

namespace HomeHub.ViewModels
{
    public partial class MaintenanceViewModel : ObservableObject
    {
        private readonly DatabaseService _db;
        private readonly DialogService _dialogService;

        // luokka, joka sisältää ObservableCollection-ominaisuuden MaintenanceItems, joka on tyhjä aluksi
        public ObservableCollection<MaintenanceItem> MaintenanceItems { get; }
            = new();

        // Ominaisuus, joka pitää kirjaa valitusta huoltokohteesta
        [ObservableProperty]
        private MaintenanceItem? selectedMaintenance;


        // Konstruktorissa otetaan vastaan DatabaseService-olio ja DialogService-olio ja alustetaan kentät
        public MaintenanceViewModel(DatabaseService db, DialogService dialogService)
        {
            _db = db;
            _dialogService = dialogService;
        }


        // Metodi, joka lataa huoltokohteet tietokannasta ja lisää ne MaintenanceItems-kokoelmaan
        public async Task LoadMaintenanceItemsAsync()
        {
            var items = await _db.GetMaintenanceItemsAsync();

            MaintenanceItems.Clear();

            foreach (var item in items.OrderBy(item => item.NextMaintenance.Date))
            {
                MaintenanceItems.Add(item);
            }
        }

        //POISTA-toiminto

        // Ominaisuus, joka kertoo, onnistuiko huoltokohteen poistaminen tietokannasta
        public bool DeleteSucceeded { get; private set; }

        // RelayCommand-metodi, joka poistaa huoltokohteen tietokannasta ja MaintenanceItems-kokoelmasta
        [RelayCommand]
        private async Task DeleteMaintenanceAsync(MaintenanceItem? item)
        {
            // Alustetaan DeleteSucceeded-ominaisuus falseksi ennen poistoa
            DeleteSucceeded = false;

            if (item == null)
                return;

            bool confirmed =
                await _dialogService.ConfirmDeleteAsync(item.Title);
            
            if (!confirmed)
                return;

            try
            {
                // Katkaistaan huoltoon liitettyjen asiakirjojen yhteys
                await _db.UnlinkDocumentsFromItemAsync("Maintenance", item.Id);

                // Poistetaan huoltokohde tietokannasta
                await _db.DeleteMaintenanceItemAsync(item);

                // Androidissa peruutetaan mahdollinen ajastettu ilmoitus
#if ANDROID
                // Peruutetaan huoltokohteen ajastettu puhelinilmoitus
                int notificationId =
                    HomeHub.Platforms.Android.NotificationHelper.GetNotificationId(
                        "Maintenance", item.Id);

                HomeHub.Platforms.Android.NotificationHelper.CancelNotification(
                    notificationId);
#endif

                // Poistetaan huoltokohde MaintenanceItems-kokoelmasta/käyttöliittymän listalta
                MaintenanceItems.Remove(item);

                // Jos nykyinen sivu on DetailsPage, palataan huoltolistaan
                if (Shell.Current.CurrentPage is DetailsPage)
                {
                    await Shell.Current.GoToAsync("..");
                }

                // Asetetaan DeleteSucceeded-ominaisuus trueksi, jos poisto onnistui
                DeleteSucceeded = true;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync(
                    "Virhe", 
                    $"Huollon poistaminen epäonnistui: {ex.Message}", 
                    "OK");
            }
        }
    }
}