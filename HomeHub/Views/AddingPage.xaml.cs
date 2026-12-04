using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

public partial class AddingPage : ContentPage
{
    // Tietokantapalvelu
    private readonly DatabaseService _db;

    // Est‰‰ tapahtumien k‰sittelyn sivun alustamisen aikana
    private bool _isInitializing = true;

    // Est‰‰ huoltov‰lin tyhjentymisen automaattisen laskennan aikana
    private bool _isCalculating;

    // Alustus
    public AddingPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
        _isInitializing = false;
    }

    // TƒMƒ KUTSUTAAN, KUN KƒYTTƒJƒ PAINAA "LISƒƒ HUOLTO" -NAPPIA
    private async void AddBtn_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Kohde.Text))
        {
            await DisplayAlertAsync(
                "Tieto puuttuu",
                "Lis‰‰ kohde",
                "OK");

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
            // Tallennetaan huolto tietokantaan
            await _db.AddMaintenanceItemAsync(newItem);

            // Ajastetaan ilmoitus, jos k‰ytt‰j‰ on valinnut muistutuksen
#if ANDROID
            if (newItem.ShowReminder)
            {
                int notificationId =
                    HomeHub.Platforms.Android.NotificationHelper.GetNotificationId(
                        "Maintenance", newItem.Id);

                // Ilmoitus 14 p‰iv‰‰ ennen seuraavaa huoltoa klo 9.00
                DateTime notificationDate =
                    newItem.NextMaintenance.Date.AddDays(-14).AddHours(9);

                // Ajastetaan vain tulevaisuudessa oleva ilmoitus
                if (notificationDate > DateTime.Now)
                {
                    HomeHub.Platforms.Android.NotificationHelper.ScheduleNotification(
                        notificationId,
                        "HomeHub ñ huoltomuistutus",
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
                $"Huollon tallennus ep‰onnistui: {ex.Message}",
                "OK");
        }
    }

    // Peruuta-painike
    private async void BackBtn_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    // Muuntaa Pickerin valinnan kuukausiksi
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

    // Kun k‰ytt‰j‰ muuttaa huoltov‰li‰
    private void IntervalChanged(object sender, EventArgs e)
    {
        if (_isInitializing || Edellinen == null)
            return;

        int months = GetMaintenanceIntervalMonths();

        if (months == 0)
            return;

        // Estet‰‰n huoltov‰lin tyhjent‰minen automaattisen laskennan aikana
        _isCalculating = true;

        try
        {
            Seuraava.Date = (Edellinen.Date ?? DateTime.Today).AddMonths(months);
        }
        finally
        {
            // Palautetaan laskennan est‰minen pois p‰‰lt‰
            _isCalculating = false;
        }
    }

    // Kun k‰ytt‰j‰ muuttaa edellist‰ huoltop‰iv‰‰, lasketaan seuraava huoltop‰iv‰ uudelleen
    private void EdellinenChanged(object sender, DateChangedEventArgs e)
    {
        IntervalChanged(sender, EventArgs.Empty);
    }

    // Jos k‰ytt‰j‰ muuttaa seuraavaa huoltop‰iv‰‰ k‰sin, tyhjennet‰‰n huoltov‰lin valinta
    private void SeuraavaChanged(object sender, DateChangedEventArgs e)
    {
        // Ei tyhjennet‰ valintaa alustamisen tai automaattisen p‰iv‰m‰‰r‰laskennan aikana
        if (_isInitializing || _isCalculating)
            return;

        IntervalPicker.SelectedIndex = -1;
    }
}
