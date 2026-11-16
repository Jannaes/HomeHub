using System.Globalization;
using HomeHub.Models;
using HomeHub.Services;
using Microsoft.Maui;
using Microsoft.Maui.Platform;

namespace HomeHub;

public partial class AddingRenovationPage : ContentPage
{
    private readonly DatabaseService _db;

    public AddingRenovationPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    private async void SaveRenovation_Clicked(
        object sender,
        EventArgs e)
    {
        // Tarkistetaan, että remontilla on nimi
        string title = TitleEntry.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlertAsync (
                "Puuttuva tieto",
                "Anna remontille nimi.",
                "OK");
            return;
        }


        // Muutetaan kustannus tekstistä numeroksi
        decimal cost = 0;

        string costText = CostEntry.Text?.Trim() ?? "";

        if (!string.IsNullOrEmpty(costText) &&
            !decimal.TryParse(
                costText,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out cost))
        {
            await DisplayAlertAsync(
                "Virheellinen kustannus",
                "Anna kustannus numerona, esimerkiksi 1500,50.",
                "OK");
            return;
        }

        // Luodaan remonttiolio
        var renovation = new RenovationItem
        {
            Title = title,
            Description = DescriptionEditor.Text?.Trim() ?? "",
            CompletionDate = CompletionDatePicker.Date ?? DateTime.Today,
            Cost = cost,

            // Tallennetaan käyttäjän muistutusvalinta
            ShowReminder = ShowReminderCheckBox.IsChecked,

            // Muistutuspäivä tallennetaan vain, jos muistutus on valittu käyttöön
            ReminderDate = ShowReminderCheckBox.IsChecked
            ? ReminderDatePicker.Date
            : null
        };

        try
        {
            // Tallennetaan SQLite-tietokantaan
            await _db.AddRenovationItemAsync(renovation);

            // Androidissa ajastetaan ilmoitus, jos muistutus on käytössä
#if ANDROID
            if (renovation.ShowReminder && renovation.ReminderDate.HasValue)
            {
                int notificationId =
                    HomeHub.Platforms.Android.NotificationHelper.GetNotificationId("Renovation", renovation.Id);

                // Ilmoitus valittuna muistutuspäivänä klo 9.00
                DateTime notificationDate =
                    renovation.ReminderDate.Value.Date.AddHours(9);

                // Ajastetaan vain tulevaisuudessa oleva ilmoitus
                if (notificationDate > DateTime.Now)
                {
                    HomeHub.Platforms.Android.NotificationHelper.ScheduleNotification(
                        notificationId,
                        "HomeHub – remonttimuistutus",
                        $"{renovation.Title}: remontin muistutuspäivä {renovation.ReminderDate.Value:dd.MM.yyyy}.",
                        notificationDate);
                }
            }
#endif

            // Palataan remonttilistaan
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Remontin tallennus epäonnistui: {ex.Message}",
                "OK");
        }

    }

    // TÄMÄ KUTSUTAAN, KUN KÄYTTÄJÄ PAINAA "PERUUTA" -NAPPIA
    private async void BackBtn_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
