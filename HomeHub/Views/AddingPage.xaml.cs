
using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

public partial class AddingPage : ContentPage
{
    private readonly DatabaseService _db;

    // Alustus
    public AddingPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ PAINAA "LISÄÄ HUOLTO" -NAPPIA
    private async void AddBtn_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Kohde.Text))
        {
            await DisplayAlertAsync("Tieto puuttuu", "Lisää kohde", "Ok");
            return;
        }

        int months = GetMaintenanceIntervalMonths();


        MaintenanceItem newItem = new MaintenanceItem
        {
            Title = Kohde.Text.Trim(),
            LastMaintenance = Edellinen.Date ?? DateTime.Today,
            NextMaintenance = Seuraava.Date ?? DateTime.Today,
            Notes = Muistiinpano.Text ?? "",
            MaintenanceIntervalMonths = months,
            ShowReminder = ShowReminderCheckBox.IsChecked
        };

        try
        {
            await _db.AddMaintenanceItemAsync(newItem); //Tallennus

            // Näytetään ilmoitus, jos käyttäjä on valinnut muistutuksen
#if ANDROID
            if (newItem.ShowReminder)
            {
                int notificationId =
                    HomeHub.Platforms.Android.NotificationHelper.GetNotificationId(
                        "Maintenance", newItem.Id);

                DateTime notificationDate =
                    newItem.NextMaintenance.Date.AddDays(-14).AddHours(9);

                if (notificationDate > DateTime.Now)
                {
                    HomeHub.Platforms.Android.NotificationHelper.ScheduleNotification(
                        notificationId,
                        "HomeHub – huoltomuistutus",
                        $"{newItem.Title}: seuraava huolto {newItem.NextMaintenance:dd.MM.yyyy}.",
                        notificationDate);
                }
            }
#endif

            // Palataan huoltolistaan
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Huollon tallennus epäonnistui: {ex.Message}",
                "OK");
        }
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ PAINAA "PERUUTA" -NAPPIA
    private async void BackBtn_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private int GetMaintenanceIntervalMonths()
    {
        return IntervalPicker.SelectedIndex switch
        {
            0 => 3,
            1 => 6,
            2 => 12,
            3 => 24,
            4 => 36,
            5 => 48,
            _ => 0
        };
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ MUUTTAA HUOLTOVÄLIÄ
    private void IntervalChanged(object sender, EventArgs e)
    {
        if (Edellinen == null)
            return;

        int months = GetMaintenanceIntervalMonths();

        if (months == 0)
            return;

        Seuraava.Date = (Edellinen.Date ?? DateTime.Today).AddMonths(months);
    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ MUUTTAA VIIMEISINTÄ HUOLTOPVM:Ä
    private void EdellinenChanged(object sender, DateChangedEventArgs e)
    {
        IntervalChanged(sender, EventArgs.Empty);
    }
}
