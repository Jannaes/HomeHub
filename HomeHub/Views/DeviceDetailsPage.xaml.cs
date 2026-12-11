
using HomeHub.Models;
using HomeHub.Services;

namespace HomeHub;

// Navigoinnin yhteydess‰ Shell asettaa ItemId:n, jotta tiedet‰‰n, mink‰ laitteen tietoja n‰ytet‰‰n
[QueryProperty(nameof(ItemId), "itemId")]
public partial class DeviceDetailsPage : ContentPage
{
    private readonly DatabaseService _db; // DatabaseService-olio, jota k‰ytet‰‰n tietojen hakemiseen ja tallentamiseen
    private DeviceItem? _item; // Laitteen tiedot, jotka n‰ytet‰‰n sivulla

    // Shell asettaa t‰m‰n navigoinnin yhteydess‰
    public string ItemId { get; set; } = "";

    // Konstruktori ottaa vastaan DatabaseService-olion, jota k‰ytet‰‰n tietojen hakemiseen ja tallentamiseen
    public DeviceDetailsPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    // Ladataan laitteen tiedot sivun avautuessa
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Tarkistetaan, ett‰ ItemId on kelvollinen kokonaisluku
        if (!int.TryParse(ItemId, out int id))
        {
            await DisplayAlertAsync(
                "Virhe",
                "Laitteen tunniste puuttuu.",
                "OK");

            await Shell.Current.GoToAsync("..");
            return;
        }

        try
        {
            // Haetaan laitteen tiedot tietokannasta id:n perusteella
            _item = await _db.GetDeviceItemAsync(id);

            if (_item == null)
            {
                await DisplayAlertAsync(
                    "Virhe",
                    "Laitetta ei lˆytynyt.",
                    "OK");

                await Shell.Current.GoToAsync("..");
                return;
            }

            // Ladataan laitteeseen liittyv‰t asiakirjat
            var documents = await _db.GetDocumentsForItemAsync("Device",_item.Id);

            // Asetetaan asiakirjat CollectionView:iin
            DocumentsCollectionView.ItemsSource = documents;

            bool hasDocuments = documents.Count > 0;

            // N‰ytet‰‰n tai piilotetaan asiakirjojen lista ja "Ei asiakirjoja" -teksti
            NoDocumentsLabel.IsVisible = !hasDocuments;
            DocumentsCollectionView.IsVisible = hasDocuments;


            _isLoading = true; // Estet‰‰n tapahtumien ketjuttuminen (esim. p‰iv‰m‰‰rien tai picker-valinnan muuttuminen, kun asetetaan kenttien arvot

            try
            {
                NameEntry.Text = _item.Name;
                BrandEntry.Text = _item.Brand;
                ModelEntry.Text = _item.Model;

                PurchaseDatePicker.Date = _item.PurchaseDate;
                WarrantyEndDatePicker.Date = _item.WarrantyEndDate;

                WarrantyIntervalPicker.SelectedIndex =
                    _item.WarrantyIntervalMonths switch
                    {
                        6 => 0,
                        12 => 1,
                        24 => 2,
                        36 => 3,
                        60 => 4,
                        120 => 5,
                        _ => -1
                    };

                NotesEditor.Text = _item.Notes;
                ShowReminderCheckBox.IsChecked = _item.ShowReminder;
            }
            finally
            {
                _isLoading = false;
            }

        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Laitteen lataaminen ep‰onnistui: {ex.Message}",
                "OK");
        }
    }

    // Tallennetaan muutokset
    private async void Save_Clicked(object sender, EventArgs e)
    {
        if (_item == null)
            return;

        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlertAsync(
                "Tieto puuttuu",
                "Anna laitteen nimi.",
                "OK");
            return;
        }

        // P‰ivitet‰‰n olemassa olevan laitteen tiedot k‰ytt‰j‰n syˆtt‰mill‰ arvoilla
        _item.Name = NameEntry.Text.Trim();
        _item.Brand = BrandEntry.Text?.Trim() ?? "";
        _item.Model = ModelEntry.Text?.Trim() ?? "";
        _item.PurchaseDate = PurchaseDatePicker.Date ?? DateTime.Today;
        _item.WarrantyEndDate = WarrantyEndDatePicker.Date ?? DateTime.Today;
        _item.WarrantyIntervalMonths = GetWarrantyMonths();
        _item.Notes = NotesEditor.Text?.Trim() ?? "";
        _item.ShowReminder = ShowReminderCheckBox.IsChecked;


        try
        {
            await _db.UpdateDeviceItemAsync(_item);

            // Androidissa ajastetaan mahdollinen ilmoitus
#if ANDROID
            int notificationId =
                HomeHub.Platforms.Android.NotificationHelper.GetNotificationId(
                    "Device", _item.Id);

            // Peruutetaan mahdollinen aikaisempi ilmoitus
            HomeHub.Platforms.Android.NotificationHelper.CancelNotification(
                notificationId);

            // Ajastetaan ilmoitus, jos muistutus on k‰ytˆss‰
            if (_item.ShowReminder)
            {
                // 14 p‰iv‰‰ ennen takuun p‰‰ttymist‰ klo 9.00
                DateTime notificationDate =
                    _item.WarrantyEndDate.Date.AddDays(-14).AddHours(9);


                if (notificationDate > DateTime.Now)
                {
                    HomeHub.Platforms.Android.NotificationHelper.ScheduleNotification(
                        notificationId,
                        "HomeHub ñ takuumuistutus",
                        $"{_item.Name}: takuu p‰‰ttyy {_item.WarrantyEndDate:dd.MM.yyyy}.",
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

    // Palataan tallentamatta
    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }


    // Poistetaan laite vahvistuksen j‰lkeen
    private async void Delete_Clicked(object sender, EventArgs e)
    {
        if (_item == null)
            return;

        bool confirm = await DisplayAlertAsync(
            "Poista laite",
            $"Haluatko varmasti poistaa laitteen '{_item.Name}'?",
            "Poista",
            "Peruuta");

        if (!confirm)
            return;

        try
        {
            // Poistetaan laitteeseen liittyvien asiakirjojen yhteys
            await _db.UnlinkDocumentsFromItemAsync("Device", _item.Id);

            // Poistetaan laite tietokannasta
            await _db.DeleteDeviceItemAsync(_item);

            // Androidissa peruutetaan mahdollinen ajastettu ilmoitus
#if ANDROID
            int notificationId =
                HomeHub.Platforms.Android.NotificationHelper.GetNotificationId(
                    "Device", _item.Id);

            HomeHub.Platforms.Android.NotificationHelper.CancelNotification(
                notificationId);
#endif

            // Palataan laitelistaan
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Laitteen poistaminen ep‰onnistui: {ex.Message}",
                "OK");
        }
    }

    // Muuttujat, jotka est‰v‰t tapahtumien ketjuttumisen
    private bool _isLoading; // Est‰‰ tarpeettomat laskennat lomakkeen tietojen lataamisen aikana
    private bool _isCalculatingWarranty; // Est‰‰ automaattisen p‰iv‰m‰‰r‰laskennan tulkitsemisen k‰ytt‰j‰n tekem‰ksi muutokseksi


    // Apumetodi, joka palauttaa valitun takuuajan kuukausina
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

    // P‰ivitet‰‰n takuun p‰‰ttymisp‰iv‰, kun takuuajan valinta muuttuu
    private void WarrantyIntervalChanged(object sender, EventArgs e)
    {
        if (_isLoading)
            return;

        int months = GetWarrantyMonths();

        if (months == 0)
            return;

        _isCalculatingWarranty = true;

        try
        {
            WarrantyEndDatePicker.Date = (PurchaseDatePicker.Date ?? DateTime.Today).AddMonths(months);
        }
        finally
        {
            _isCalculatingWarranty = false;
        }
    }

    // Jos k‰ytt‰j‰ muuttaa takuun p‰‰ttymisp‰iv‰‰, tyhjennet‰‰n takuuajan valinta
    private void WarrantyEndDateChanged(object sender, DateChangedEventArgs e)
    {
        if (_isLoading || _isCalculatingWarranty)
            return;

        WarrantyIntervalPicker.SelectedIndex = -1;
    }

    // Jos k‰ytt‰j‰ muuttaa ostop‰iv‰‰, p‰ivitet‰‰n takuun p‰‰ttymisp‰iv‰
    private void PurchaseDateChanged(object sender, DateChangedEventArgs e)
    {
        if (_isLoading)
            return;

        WarrantyIntervalChanged(sender, EventArgs.Empty);
    }

    // Kun k‰ytt‰j‰ klikkaa asiakirjaa, avataan sen tietosivu
    private async void Document_Tapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not DocumentItem document)
            return;

        try
        {
            await Shell.Current.GoToAsync(
                $"{nameof(DocumentDetailsPage)}?itemId={document.Id}");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Virhe",
                $"Asiakirjan tietosivun avaaminen ep‰onnistui: {ex.Message}",
                "OK");
        }
    }

    // Kun k‰ytt‰j‰ klikkaa "Lis‰‰ asiakirja" -painiketta, avataan asiakirjan lis‰yssivu
    private async void AddDocument_Clicked(object sender, EventArgs e)
    {
        if (_item == null)
            return;

        await Shell.Current.GoToAsync(
            $"{nameof(AddingDocumentPage)}?relatedType=Device&relatedId={_item.Id}");
    }
}
