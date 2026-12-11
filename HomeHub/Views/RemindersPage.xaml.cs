using HomeHub.Services;
using HomeHub.Models;

namespace HomeHub;

public partial class RemindersPage : ContentPage
{
    private readonly DatabaseService _db;

    public RemindersPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            // Haetaan huoltojen muistutukset
            var maintenanceReminders = await _db.GetMaintenanceRemindersAsync();

            // Haetaan remonttien muistutukset
            var renovationReminders = await _db.GetRenovationRemindersAsync();

            //Haetaan laitteiden muistutukset
            var deviceReminders = await _db.GetDeviceRemindersAsync();


            // Muodostetaan yhteinen muistutuslista, ReminderItem
            var reminders = new List<ReminderItem>();

            // Lisätään huoltojen muistutukset
            foreach (var item in maintenanceReminders)
            {
                reminders.Add(new ReminderItem
                {
                    ItemId = item.Id,
                    ItemType = "Maintenance",
                    Title = item.Title,
                    ReminderDate = item.NextMaintenance,
                    TypeText = "Huolto"
                });
            }

            // Lisätään remonttien muistutukset
            foreach (var item in renovationReminders)
            {
                if (item.ReminderDate.HasValue)
                {
                    reminders.Add(new ReminderItem
                    {
                        ItemId = item.Id,
                        ItemType = "Renovation",
                        Title = item.Title,
                        ReminderDate = item.ReminderDate.Value,
                        TypeText = "Remontti"
                    });
                }
            }

            // Lisätään laitteiden muistutukset
            foreach (var item in deviceReminders)
            {
                    reminders.Add(new ReminderItem
                    {
                        ItemId = item.Id,
                        ItemType = "Device",
                        Title = item.Name,
                        ReminderDate = item.WarrantyEndDate,
                        TypeText = "Laite"
                    });
            }

            // Järjestetään muistutukset ensin myöhässä olevien mukaan ja sitten päivämäärän mukaan
            RemindersCollectionView.ItemsSource = reminders.OrderByDescending(item => item.IsOverdue)
                .ThenBy(item => item.ReminderDate).ToList();

        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Muistutusten lataaminen epäonnistui: {ex.Message}",
                "OK");
        }
    }


    // Avataan muistutukseen liittyvän kohteen tiedot
    private async void Reminder_Tapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not ReminderItem item)
            return;

        try
        {
            // Navigoidaan oikealle tietosivulle muistutuksen tyypin mukaan
            if (item.ItemType == "Maintenance")
            {
                await Shell.Current.GoToAsync(
                    $"{nameof(DetailsPage)}?itemId={item.ItemId}");
            }
            else if (item.ItemType == "Renovation")
            {
                await Shell.Current.GoToAsync(
                    $"{nameof(RenovationDetailsPage)}?itemId={item.ItemId}");
            }
            else if (item.ItemType == "Device")
            {
                await Shell.Current.GoToAsync(
                    $"{nameof(DeviceDetailsPage)}?itemId={item.ItemId}");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Muistutuksen tietosivun avaaminen epäonnistui: {ex.Message}",
                "OK");
        }
    }
}