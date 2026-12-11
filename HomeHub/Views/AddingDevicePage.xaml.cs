using HomeHub.Services;
using HomeHub.Models;

namespace HomeHub;

public partial class AddingDevicePage : ContentPage
{
    private readonly DatabaseService _db;

    // Alustus
    public AddingDevicePage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }


    // TƒMƒ KUTSUTAAN, KUN KƒYTTƒJƒ PAINAA "TALLENNA" -NAPPIA
    private async void Save_Clicked(object sender, EventArgs e)
    {
        // Laitteen nimi on pakollinen
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlertAsync(
                "Tieto puuttuu",
                "Anna laitteen nimi.",
                "OK");
            // Lopetetaan tallennus, jos nimi puuttuu
            return;
        }

        // Luodaan uusi laite (olio) lomakkeen tiedoista
        DeviceItem newDevice = new DeviceItem
        {
            Name = NameEntry.Text.Trim(),
            Brand = BrandEntry.Text?.Trim() ?? "", // Jos merkint‰ on tyhj‰, asetetaan tyhj‰ merkkijono 
            Model = ModelEntry.Text?.Trim() ?? "", 
            PurchaseDate = PurchaseDatePicker.Date ?? DateTime.Today, // Jos ostop‰iv‰ on tyhj‰, asetetaan nykyinen p‰iv‰m‰‰r‰
            WarrantyEndDate = WarrantyEndDatePicker.Date ?? DateTime.Today, 
            WarrantyIntervalMonths = GetWarrantyMonths(), // Haetaan valittu takuuajan kuukausim‰‰r‰
            Notes = NotesEditor.Text?.Trim() ?? "",
            ShowReminder = ShowReminderCheckBox.IsChecked // Tallennetaan k‰ytt‰j‰n muistutusvalinta
        };

        try
        {
            // Tallennetaan laite SQLite-tietokantaan
            await _db.AddDeviceItemAsync(newDevice);

            // Androidissa ajastetaan ilmoitus, jos muistutus on k‰ytˆss‰
#if ANDROID
            // Ajastetaan ilmoitus vain, jos muistutus on valittu
            if (newDevice.ShowReminder)
            {
                int notificationId =
                    HomeHub.Platforms.Android.NotificationHelper.GetNotificationId(
                        "Device", newDevice.Id);

                // Ilmoitus 14 p‰iv‰‰ ennen takuun p‰‰ttymist‰ klo 9.00
                DateTime notificationDate =
                    newDevice.WarrantyEndDate.Date.AddDays(-14).AddHours(9);

                // Ajastetaan vain tulevaisuudessa oleva ilmoitus
                if (notificationDate > DateTime.Now)
                {
                    HomeHub.Platforms.Android.NotificationHelper.ScheduleNotification(
                        notificationId,
                        "HomeHub ñ takuumuistutus",
                        $"{newDevice.Name}: takuu p‰‰ttyy {newDevice.WarrantyEndDate:dd.MM.yyyy}.",
                        notificationDate);
                }
            }
#endif

            // Palataan laitelistaan
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Laitteen tallennus ep‰onnistui: {ex.Message}",
                "OK");
        }
    }

    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        // Palataan tallentamatta
        await Shell.Current.GoToAsync("..");
    }


    // Metodi, joka palauttaa valitun takuuajan kuukausina
    private int GetWarrantyMonths()
    {
        return WarrantyIntervalPicker.SelectedIndex switch
        {
            0 => 6,
            1 => 12,
            2 => 24,
            3 => 36,
            4 => 60,
            5 => 120,
            _ => 0
        };
    }

    private bool _isCalculatingWarranty; 

    // Metodi, joka laskee takuun p‰‰ttymisp‰iv‰n ostop‰iv‰n ja valitun takuuajan perusteella
    private void WarrantyIntervalChanged(object sender, EventArgs e)
    {
        int months = GetWarrantyMonths();

        // Jos takuuajan valinta on tyhj‰, ei tehd‰ mit‰‰n
        if (months == 0)
            return;

        _isCalculatingWarranty = true;

        try
        {
            // Lasketaan takuun p‰‰ttymisp‰iv‰ ostop‰iv‰n perusteella
            WarrantyEndDatePicker.Date = (PurchaseDatePicker.Date ?? DateTime.Today).AddMonths(months); // Jos ostop‰iv‰ on tyhj‰, k‰ytet‰‰n nykyist‰ p‰iv‰m‰‰r‰‰
        }
        finally
        {
            _isCalculatingWarranty = false;
        }
    }

    // Metodi, joka nollaa takuuajan valinnan, jos k‰ytt‰j‰ muuttaa takuun p‰‰ttymisp‰iv‰‰ manuaalisesti
    private void WarrantyEndDateChanged(object sender, DateChangedEventArgs e)
    {
        if (_isCalculatingWarranty)
            return;

        WarrantyIntervalPicker.SelectedIndex = -1; 
    }

    // Metodi, joka laskee takuun p‰‰ttymisp‰iv‰n ostop‰iv‰n perusteella, kun k‰ytt‰j‰ muuttaa ostop‰iv‰‰
    private void PurchaseDateChanged(object sender, DateChangedEventArgs e)
    {
        WarrantyIntervalChanged(sender, EventArgs.Empty);
    }
}