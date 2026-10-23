using CommunityToolkit.Mvvm.ComponentModel;
using HomeHub.Services;
using HomeHub.Models;
using System.Collections.ObjectModel;

namespace HomeHub.ViewModels
{
    public partial class MaintenanceViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        // luokka, joka sisältää ObservableCollection-ominaisuuden MaintenanceItems, joka on tyhjä aluksi
        public ObservableCollection<MaintenanceItem> MaintenanceItems { get; }
            = new();

        // Konstruktorissa otetaan vastaan DatabaseService-olio ja alustetaan _db-kenttä
        public MaintenanceViewModel(DatabaseService db)
        {
            _db = db;
        }

        // Metodi, joka lataa huoltokohteet tietokannasta ja lisää ne MaintenanceItems-kokoelmaan
        public async Task LoadMaintenanceItemsAsync()
        {
            var items = await _db.GetMaintenanceItemsAsync();

            MaintenanceItems.Clear();

            foreach (var item in items)
            {
                MaintenanceItems.Add(item);
            }
        }
    }
}